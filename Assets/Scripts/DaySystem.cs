using UnityEngine;
using UnityEngine.UI;

public class DaySystem : MonoBehaviour
{
    [Header("Calendar")]
    public int currentYear = 1;
    public Text yearText; 
    [HideInInspector] public bool isGameOver = false;

    [Header("Population Settings (Integers)")]
    public int birthRatePercent = 20;
    public int deathRatePercent = 15;
    public int minDeathRatePercent = 2;
    public int minDeathCount = 3; 

    [Header("UI Reference")]
    public DayInfoMenu infoMenu;
    public Button nextYearButton;

    void Start() { if (yearText != null) yearText.text = currentYear.ToString(); }

    public void NextDay()
    {
        if (isGameOver) return;

        ResourceManager rm = ResourceManager.Instance;
        int oldPop = Mathf.RoundToInt(ResourceManager.GetPopulation());

        int waterDrain = (oldPop * 9) / 100;
        int foodDrain = (oldPop * 11) / 100;

        rm.water = Mathf.Clamp(Mathf.RoundToInt(rm.water) - waterDrain, 0, 100);
        rm.food = Mathf.Clamp(Mathf.RoundToInt(rm.food) - foodDrain, 0, 100);

        int healthPenalty = 100 - Mathf.RoundToInt(rm.health);
        int variableDeaths = (oldPop * deathRatePercent * healthPenalty) / 10000;
        int minPercentDeaths = (oldPop * minDeathRatePercent) / 100;
        int totalDeaths = Mathf.Max(variableDeaths, minPercentDeaths) + minDeathCount;

        int birthFactor = (Mathf.RoundToInt(rm.water) + Mathf.RoundToInt(rm.food)) / 2;
        int birthCount = (oldPop * birthRatePercent * birthFactor) / 10000;

        int newPop = (oldPop + birthCount) - totalDeaths;
        if (newPop < 0) newPop = 0;
        rm.SetPopulation(newPop);

        string message = "";

        if (newPop <= 0)
        {
            isGameOver = true;
            if (nextYearButton != null) nextYearButton.interactable = false;
            message = "DEFEAT: The colony has been lost.";
        }
        else
        {
            int diff = newPop - oldPop;

            // ---------------- POPULATION CHANGE LINE ----------------

            if (diff > 0)
                message += "Population: +" + diff + " (now " + newPop + ")\n";
            else if (diff < 0)
                message += "Population: " + diff + " (now " + newPop + ")\n";
            else
                message += "Population: no change (" + newPop + ")\n";

            // ---------------- MOOD LINE ----------------

            if (diff >= 0)
            {
                message += "The people are happy.";
            }
            else
            {
                if (rm.water < 30)      message += "The population is unhappy with their water conditions.";
                else if (rm.food < 30)  message += "The population is unhappy with their food conditions.";
                else                    message += "The population is unhappy with their health conditions.";
            }
        }

        if (infoMenu != null) infoMenu.ShowReport(currentYear, message);
        currentYear++;
        if (yearText != null) yearText.text = currentYear.ToString();
        
        BuildingSystem bs = FindObjectOfType<BuildingSystem>();
        if (bs != null)
        {
            bs.ResetDailyBudget();
            bs.UpdateStageBackground();
        }
    }
}