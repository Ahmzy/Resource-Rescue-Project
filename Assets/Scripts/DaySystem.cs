using UnityEngine;
using UnityEngine.UI;

public class DaySystem : MonoBehaviour
{
    [Header("Calendar")]
    public int currentYear   = 1;
    public int maxYears      = 10;
    public int winPopulation = 50;
    public Text yearText;
    [HideInInspector] public bool isGameOver = false;

    [Header("Annual Resource Decay")]
    public int waterDecayPerYear  = 8;
    public int foodDecayPerYear   = 10;
    public int healthDecayPerYear = 5;

    [Header("Population Formula")]
    public int baseDeathsPerYear        = 4;
    public int deathPer10WaterBelow50   = 3;
    public int deathPer10FoodBelow50    = 4;
    public int deathPer10HealthBelow50  = 2;
    public int birthRatePercent         = 18;

    [Header("UI Reference")]
    public DayInfoMenu infoMenu;
    public Button nextYearButton;

    void Start()
    {
        if (yearText != null) yearText.text = currentYear.ToString();
    }

    public void NextDay()
    {
        if (isGameOver) return;

        ResourceManager rm = ResourceManager.Instance;

        // -------- 1. GRANT COINS (carry-over budget) --------
        BuildingSystem bs = FindObjectOfType<BuildingSystem>();
        if (bs != null) bs.GrantYearlyCoins();

        // -------- 2. RESOURCE DECAY --------
        rm.water  = Mathf.Clamp(rm.water  - waterDecayPerYear,  0f, 100f);
        rm.food   = Mathf.Clamp(rm.food   - foodDecayPerYear,   0f, 100f);
        rm.health = Mathf.Clamp(rm.health - healthDecayPerYear, 0f, 100f);

        // -------- 3. DROUGHT EVENT (Year 4) --------
        string eventMessage = "";
        if (currentYear == 4)
        {
            rm.water = Mathf.Clamp(rm.water - 40f, 0f, 100f);
            eventMessage = "DROUGHT!\nA long stretch of scorching heat has cracked the earth dry. " +
                           "The elders say they have never seen the sun burn so mercilessly for so many weeks. " +
                           "Water supplies across the colony have taken a serious hit.\n\n";
        }

        // -------- 4. POPULATION MATHS --------
        int oldPop = Mathf.RoundToInt(ResourceManager.GetPopulation());

        int waterShortfall  = Mathf.Max(0, 50 - Mathf.RoundToInt(rm.water));
        int foodShortfall   = Mathf.Max(0, 50 - Mathf.RoundToInt(rm.food));
        int healthShortfall = Mathf.Max(0, 50 - Mathf.RoundToInt(rm.health));

        int extraDeaths = (waterShortfall  / 10) * deathPer10WaterBelow50
                        + (foodShortfall   / 10) * deathPer10FoodBelow50
                        + (healthShortfall / 10) * deathPer10HealthBelow50;

        int totalDeaths = baseDeathsPerYear + extraDeaths;

        int birthCount = 0;
        if (rm.water >= 30f && rm.food >= 30f)
        {
            int avgWaterFood = (Mathf.RoundToInt(rm.water) + Mathf.RoundToInt(rm.food)) / 2;
            birthCount = (oldPop * birthRatePercent * avgWaterFood) / 10000;
        }

        int newPop = Mathf.Max(0, (oldPop + birthCount) - totalDeaths);
        rm.SetPopulation(newPop);

        // -------- 5. BUILD REPORT --------
        int popDiff = newPop - oldPop;
        string popLine = popDiff > 0  ? "Population Gained:" + popDiff + "  Population now:" + newPop
                       : popDiff < 0  ? "Population: "  + popDiff + "  Population now:" + newPop
                                      : "Population: no change";

        string message = "";

        // -------- 6. WIN / LOSE / CONTINUE --------
        if (newPop <= 0)
        {
            isGameOver = true;
            if (nextYearButton != null) nextYearButton.interactable = false;
            message = eventMessage + "DEFEAT\nThe population has been lost. Press Continue to restart.\n\n" + popLine;
        }
        else if (currentYear >= maxYears)
        {
            isGameOver = true;
            if (nextYearButton != null) nextYearButton.interactable = false;

            if (newPop >= winPopulation)
                message = eventMessage + "VICTORY!\nThe population survived " + maxYears + " years!\n\n"
                        + popLine + "\n\nThe population thrives with " + newPop + " citizens!";
            else
                message = eventMessage + "DEFEAT\nThe population survived but did not prosper.\n\n"
                        + popLine + "\n\nYou needed " + winPopulation
                        + " citizens but ended with only " + newPop + ".";
        }
        else
        {
            message = eventMessage + popLine + "\n\n";

            if (popDiff >= 0)
            {
                message += "The people are content.";
            }
            else
            {
                if (rm.water < 50f && rm.water <= rm.food && rm.water <= rm.health)
                    message += "The people are struggling. Something about thirst or something.";
                else if (rm.food < 50f && rm.food <= rm.water && rm.food <= rm.health)
                    message += "The people are struggling. I think they mentioned food?";
                else if (rm.health < 50f)
                    message += "The people are struggling. Diseases everywhere!";
                else
                    message += "The population is declining.";
            }

            if (newPop < 10)
                message += "\n\nWarning: population is critically low!";

            int yearsLeft = maxYears - currentYear;
            message += "\n\n" + yearsLeft + " year" + (yearsLeft == 1 ? "" : "s") + " remaining.";
        }

        if (infoMenu != null) infoMenu.ShowReport(currentYear, message);

        currentYear++;
        if (yearText != null) yearText.text = currentYear.ToString();

        if (bs != null) bs.UpdateStageBackground();
    }
}