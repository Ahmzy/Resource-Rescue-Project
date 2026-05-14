using UnityEngine;
using UnityEngine.UI;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [Header("Resources (0-100)")]
    public float water    = 50f;
    public float food     = 50f;
    public float health   = 50f;
    public float population = 100f;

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
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update() { SyncUI(); }

    // ---------------- UI ----------------

    void SyncUI()
    {
        if (waterSlider  != null) waterSlider.value  = water;
        if (waterText    != null) waterText.text      = Mathf.RoundToInt(water).ToString();

        if (foodSlider   != null) foodSlider.value   = food;
        if (foodText     != null) foodText.text       = Mathf.RoundToInt(food).ToString();

        if (healthSlider != null) healthSlider.value = health;
        if (healthText   != null) healthText.text     = Mathf.RoundToInt(health).ToString();

        if (populationText != null)
            populationText.text = Mathf.RoundToInt(population).ToString();
    }

    // ---------------- GLOBAL RESOURCE CHANGES ----------------
    // Resources are clamped 0-100 at the point of change.

    public static void AddWaterGlobal(float amount)
    {
        if (Instance != null)
            Instance.water = Mathf.Clamp(Instance.water + amount, 0f, 100f);
    }

    public static void AddFoodGlobal(float amount)
    {
        if (Instance != null)
            Instance.food = Mathf.Clamp(Instance.food + amount, 0f, 100f);
    }

    public static void AddHealthGlobal(float amount)
    {
        if (Instance != null)
            Instance.health = Mathf.Clamp(Instance.health + amount, 0f, 100f);
    }

    // ---------------- POPULATION ----------------

    public static float GetPopulation()
    {
        return Instance != null ? Instance.population : 0f;
    }

    public void SetPopulation(float value)
    {
        population = Mathf.Max(0f, value);
    }

    // ---------------- AFFORD CHECK (kept for potential future use) ----------------

    public static bool CanAfford(float waterDelta, float foodDelta, float healthDelta)
    {
        if (Instance == null) return false;
        return (Instance.water + waterDelta) >= 0 &&
               (Instance.food  + foodDelta)  >= 0 &&
               (Instance.health + healthDelta) >= 0;
    }
}