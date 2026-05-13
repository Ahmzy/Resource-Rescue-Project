using UnityEngine;
using UnityEngine.UI;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [Header("Resources")]
    public float water = 100f;
    public float food = 100f;
    public float health = 100f;

    [Header("Population (READ-ONLY EXTERNALLY)")]
    [SerializeField] private float population = 0f;

    [Header("UI Sliders (Display Only)")]
    public Slider waterSlider;
    public Slider foodSlider;
    public Slider healthSlider;

    [Header("UI Text (Legacy UI Text)")]
    public Text populationText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        SyncUI();
    }

    // ---------------- UI SYNC ----------------

    private void SyncUI()
    {
        if (waterSlider != null) waterSlider.value = water;
        if (foodSlider != null) foodSlider.value = food;
        if (healthSlider != null) healthSlider.value = health;

        if (populationText != null)
            populationText.text = Mathf.FloorToInt(population).ToString();
    }

    // ---------------- SETTERS ----------------

    public void SetWater(float value) => water = value;
    public void SetFood(float value) => food = value;
    public void SetHealth(float value) => health = value;

    // ONLY controlled internally
    public void SetPopulation(float value) => population = value;

    // ---------------- GETTERS ----------------

    public static float GetPopulation()
    {
        return Instance ? Instance.population : 0f;
    }

    // ---------------- GLOBAL RESOURCE MODS ----------------

    public static void AddWaterGlobal(float amount)
    {
        if (Instance != null) Instance.water += amount;
    }

    public static void AddFoodGlobal(float amount)
    {
        if (Instance != null) Instance.food += amount;
    }

    public static void AddHealthGlobal(float amount)
    {
        if (Instance != null) Instance.health += amount;
    }

    // ---------------- AFFORDABILITY ----------------

    public static bool CanAfford(float waterDelta, float foodDelta, float healthDelta)
    {
        if (Instance == null) return false;

        float newWater = Instance.water + waterDelta;
        float newFood = Instance.food + foodDelta;
        float newHealth = Instance.health + healthDelta;

        return newWater >= 0f && newFood >= 0f && newHealth >= 0f;
    }
}