using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// ============================================================
//  COIN ECONOMY
//  • coinsPerYear  = 30  (set in Inspector)
//  • Coins CARRY OVER between years — never wiped
//  • Starting coins = 0 (first grant arrives on Year 1 end)
//    so players must decide BEFORE advancing the year
//  • Level 1 buildings cost 25 — affordable in year 1
//  • Level 2 upgrades cost 50 — need to save (skip 1 year)
//  • Level 3 upgrades cost 80 — need to save (skip 2 years)
//
//  RECOMMENDED BuildData VALUES:
//  -------------------------------------------------------
//  WATER BUILDING
//    Level 1 "Well"        waterChange +15   cost 25
//    Level 2 "Reservoir"   waterChange +10   cost 50   (total +25)
//    Level 3 "Aqueduct"    waterChange +10   cost 80   (total +35)
//
//  FOOD BUILDING
//    Level 1 "Farm"        foodChange  +18   cost 25
//    Level 2 "Greenhouse"  foodChange  +10   cost 50
//    Level 3 "Granary"     foodChange  +10   cost 80
//
//  HEALTH BUILDING
//    Level 1 "Clinic"      healthChange +12  cost 25
//    Level 2 "Hospital"    healthChange +10  cost 50
//    Level 3 "MedCentre"   healthChange +12  cost 80
//
//  NOTE: waterChange/foodChange/healthChange are PERMANENT
//  boosts to the resource score added once on build/upgrade.
//  Decay is applied each year by DaySystem, so the NET
//  effect of a level-1 water building is:
//    +15 on build, then the annual -8 decay is the only drain.
//    Meaning water stays 7 points higher each year than it
//    would without the building.
// ============================================================

public class BuildingSystem : MonoBehaviour
{
    public Tilemap groundTilemap;
    public Tilemap buildTilemap;
    public List<GameObject> prefabs = new List<GameObject>();
    public GameObject currentPrefab;

    [Header("Coin Economy")]
    public Text coinsText;
    public int coinsPerYear = 30;   // granted each year-end, carry over
    public int currentCoins = 0;    // starts at 0; first grant on year-end

    [Header("Stage Backgrounds")]
    public List<GameObject> stageTilemaps;

    private GameObject previewObject;
    public Dictionary<GameObject, GameObject> placedBuildings = new Dictionary<GameObject, GameObject>();

    void Start()
    {
        GrantYearlyCoins();     // give starting coins, matching original ResetDailyBudget behaviour
        UpdateStageBackground();
    }

    void Update()
    {
        UpdateCoinsUI();

        if (currentPrefab == null) return;

        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = 0;
        Vector3Int cell = groundTilemap.WorldToCell(worldPos);

        int cost = currentPrefab.GetComponent<BuildableObject>().buildData.levels[0].coinCost;
        if (currentCoins < cost)
        {
            if (previewObject != null) previewObject.SetActive(false);
            return;
        }

        ShowPreview(cell, IsAreaClear(cell));

        if (Mouse.current.leftButton.wasPressedThisFrame && IsAreaClear(cell))
            PlaceBuilding(cell, currentPrefab);

        if (Mouse.current.rightButton.wasPressedThisFrame)
            CancelPlacement();
    }

    // --------------------------------------------------------
    //  Called by DaySystem at year-end — adds coins, no wipe
    // --------------------------------------------------------
    public void GrantYearlyCoins()
    {
        currentCoins += coinsPerYear;
        UpdateCoinsUI();
    }

    void UpdateCoinsUI()
    {
        if (coinsText != null) coinsText.text = currentCoins.ToString();
    }

    // --------------------------------------------------------
    //  Prefab selection / upgrade
    // --------------------------------------------------------
    public void SelectPrefab(int index)
    {
        if (index < 0 || index >= prefabs.Count) return;
        GameObject selectedPrefab = prefabs[index];

        if (placedBuildings.ContainsKey(selectedPrefab))
        {
            GameObject instance = placedBuildings[selectedPrefab];
            BuildableObject bObj = instance.GetComponent<BuildableObject>();

            if (bObj.currentLevel >= bObj.buildData.levels.Length - 1)
            {
                Debug.Log(selectedPrefab.name + " is already at max level.");
                return;
            }

            UpgradeBuilding(instance);
            return;
        }

        currentPrefab = selectedPrefab;
    }

    void UpgradeBuilding(GameObject instance)
    {
        BuildableObject bObj = instance.GetComponent<BuildableObject>();
        int nextLevel = bObj.currentLevel + 1;
        int cost = bObj.buildData.levels[nextLevel].coinCost;

        if (currentCoins >= cost)
        {
            currentCoins -= cost;
            bObj.currentLevel = nextLevel;
            bObj.spriteRenderer.sprite = bObj.buildData.levels[nextLevel].sprite;
            ApplyStats(bObj.buildData.levels[nextLevel]);
            UpdateStageBackground();
            CancelPlacement();
        }
        else
        {
            StartCoroutine(ShakeCoinUI());
        }
    }

    void PlaceBuilding(Vector3Int cell, GameObject prefab)
    {
        BuildLevel level = prefab.GetComponent<BuildableObject>().buildData.levels[0];
        currentCoins -= level.coinCost;
        GameObject obj = Instantiate(prefab, GetSnapPosition(cell), Quaternion.identity);
        placedBuildings.Add(prefab, obj);
        ApplyStats(level);
        MarkAreaOccupied(cell);
        UpdateStageBackground();
        CancelPlacement();
    }

    public void UpdateStageBackground()
    {
        int totalLevels = 0;
        foreach (var building in placedBuildings.Values)
            totalLevels += building.GetComponent<BuildableObject>().currentLevel + 1;

        int stageIndex = Mathf.Clamp(totalLevels / 4, 0, stageTilemaps.Count - 1);
        for (int i = 0; i < stageTilemaps.Count; i++)
            stageTilemaps[i].SetActive(i == stageIndex);
    }

    void ApplyStats(BuildLevel level)
    {
        ResourceManager.AddWaterGlobal(level.waterChange);
        ResourceManager.AddFoodGlobal(level.foodChange);
        ResourceManager.AddHealthGlobal(level.healthChange);
    }

    // Kept for any external calls that used the old name
    public void CancelPlacement()
    {
        if (previewObject != null) Destroy(previewObject);
        currentPrefab = null;
    }

    private System.Collections.IEnumerator ShakeCoinUI()
    {
        if (coinsText == null) yield break;
        Vector3 originalPos = coinsText.transform.localPosition;
        for (int i = 0; i < 5; i++)
        {
            coinsText.transform.localPosition = originalPos + (Vector3)Random.insideUnitCircle * 5f;
            yield return new WaitForSeconds(0.05f);
        }
        coinsText.transform.localPosition = originalPos;
    }

    void ShowPreview(Vector3Int origin, bool valid)
    {
        if (previewObject == null) previewObject = Instantiate(currentPrefab);
        previewObject.SetActive(true);
        previewObject.transform.position = GetSnapPosition(origin);
        foreach (var sr in previewObject.GetComponentsInChildren<SpriteRenderer>())
            sr.color = valid ? new Color(0.5f, 1f, 0.5f, 0.6f) : new Color(1f, 0.2f, 0.2f, 0.6f);
    }

    Vector3 GetSnapPosition(Vector3Int cell)
    {
        Vector3 cellCenter = groundTilemap.GetCellCenterWorld(cell);
        return cellCenter + new Vector3(groundTilemap.cellSize.x / 2f, groundTilemap.cellSize.y / 2f, 0);
    }

    bool IsAreaClear(Vector3Int origin)
    {
        foreach (var cell in GetCells(origin))
            if (buildTilemap.HasTile(cell) || !groundTilemap.HasTile(cell)) return false;
        return true;
    }

    void MarkAreaOccupied(Vector3Int origin)
    {
        foreach (var cell in GetCells(origin))
        {
            Tile blocker = ScriptableObject.CreateInstance<Tile>();
            blocker.color = Color.clear;
            buildTilemap.SetTile(cell, blocker);
        }
    }

    Vector3Int[] GetCells(Vector3Int origin)
    {
        return new Vector3Int[]
        {
            origin, origin + Vector3Int.right,
            origin + Vector3Int.up, origin + Vector3Int.right + Vector3Int.up
        };
    }
}