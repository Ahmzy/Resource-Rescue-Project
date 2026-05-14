using UnityEngine;
using UnityEngine.UI;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [Header("Resources")]
    public float water = 100f;
    public float food = 100f;
    public float health = 100f;
    public float population = 0f;

    [Header("UI Sliders")]
    public Slider waterSlider;
    public Slider foodSlider;
    public Slider healthSlider;

    public Text waterText;
    public Text foodText;
    public Text healthText;

    [Header("Population Text")]
    public Text populationText; 

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        SyncUI();
    }

    // ---------------- UI ----------------

void SyncUI()
{
    if (waterSlider != null) waterSlider.value = water;
    waterText.text = Mathf.RoundToInt(water).ToString();

    if (foodSlider != null) foodSlider.value = food;
    foodText.text = Mathf.RoundToInt(food).ToString();

    if (healthSlider != null) healthSlider.value = health;
    healthText.text = Mathf.RoundToInt(health).ToString();

    if (populationText != null)
        populationText.text = Mathf.RoundToInt(population).ToString();
}

    // ---------------- GLOBAL RESOURCE CHANGES ----------------

    public static void AddWaterGlobal(float amount)
    {
        if (Instance != null)
            Instance.water += amount;
    }

    public static void AddFoodGlobal(float amount)
    {
        if (Instance != null)
            Instance.food += amount;
    }

    public static void AddHealthGlobal(float amount)
    {
        if (Instance != null)
            Instance.health += amount;
    }

    // ---------------- POPULATION ----------------

    public static float GetPopulation()
    {
        if (Instance == null)
            return 0f;

        return Instance.population;
    }

    public void SetPopulation(float value)
    {
        population = value;
    }

    // ---------------- AFFORD CHECK ----------------

    public static bool CanAfford(float waterDelta, float foodDelta, float healthDelta)
    {
        if (Instance == null)
            return false;

        float newWater = Instance.water + waterDelta;
        float newFood = Instance.food + foodDelta;
        float newHealth = Instance.health + healthDelta;

        return newWater >= 0 &&
               newFood >= 0 &&
               newHealth >= 0;
    }
}