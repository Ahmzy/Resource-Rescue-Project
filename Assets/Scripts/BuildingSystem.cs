using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BuildingSystem : MonoBehaviour
{
    public Tilemap groundTilemap;
    public Tilemap buildTilemap;
    public List<GameObject> prefabs = new List<GameObject>();
    public GameObject currentPrefab;
    
    [Header("UI")]
    public Text coinsText;
    public int maxCoinsPerYear = 100;
    public int currentCoins;

    [Header("Stage Backgrounds")]
    public List<GameObject> stageTilemaps; 

    private GameObject previewObject;
    public Dictionary<GameObject, GameObject> placedBuildings = new Dictionary<GameObject, GameObject>();

    void Start() 
    { 
        ResetDailyBudget(); 
        UpdateStageBackground();
    }

    void Update()
    {
        if (coinsText != null) coinsText.text = currentCoins.ToString();
        if (currentPrefab == null) return;

        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = 0;
        Vector3Int cell = groundTilemap.WorldToCell(worldPos);
        
        if (currentCoins < currentPrefab.GetComponent<BuildableObject>().buildData.levels[0].coinCost)
        {
            if (previewObject != null) previewObject.SetActive(false);
            return; 
        }

        ShowPreview(cell, IsAreaClear(cell));

        if (Mouse.current.leftButton.wasPressedThisFrame && IsAreaClear(cell))
        {
            PlaceBuilding(cell, currentPrefab);
        }

        if (Mouse.current.rightButton.wasPressedThisFrame) CancelPlacement();
    }

    public void SelectPrefab(int index) 
    { 
        if (index < 0 || index >= prefabs.Count) return;
        GameObject selectedPrefab = prefabs[index];

        if (placedBuildings.ContainsKey(selectedPrefab))
        {
            GameObject instance = placedBuildings[selectedPrefab];
            BuildableObject bObj = instance.GetComponent<BuildableObject>();
            
            // CHECK FOR MAX LEVEL
            if (bObj.currentLevel >= bObj.buildData.levels.Length - 1)
            {
                Debug.Log(selectedPrefab.name + " is already at Max Level.");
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
        else StartCoroutine(ShakeBudgetUI());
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
            totalLevels += (building.GetComponent<BuildableObject>().currentLevel + 1);

        int stageIndex = totalLevels / 6;
        stageIndex = Mathf.Clamp(stageIndex, 0, stageTilemaps.Count - 1);

        for (int i = 0; i < stageTilemaps.Count; i++)
            stageTilemaps[i].SetActive(i == stageIndex);
    }

    void ApplyStats(BuildLevel level)
    {
        ResourceManager.AddWaterGlobal(Mathf.RoundToInt(level.waterChange));
        ResourceManager.AddFoodGlobal(Mathf.RoundToInt(level.foodChange));
        ResourceManager.AddHealthGlobal(Mathf.RoundToInt(level.healthChange));
    }

    public void ResetDailyBudget() { currentCoins = maxCoinsPerYear; CancelPlacement(); }
    public void CancelPlacement() { if (previewObject != null) Destroy(previewObject); currentPrefab = null; }
    
    private System.Collections.IEnumerator ShakeBudgetUI()
    {
        Vector3 originalPos = coinsText.transform.localPosition;
        for (int i = 0; i < 5; i++) {
            coinsText.transform.localPosition = originalPos + (Vector3)Random.insideUnitCircle * 5f;
            yield return new WaitForSeconds(0.05f);
        }
        coinsText.transform.localPosition = originalPos;
    }

    void ShowPreview(Vector3Int origin, bool valid) {
        if (previewObject == null) previewObject = Instantiate(currentPrefab);
        previewObject.SetActive(true);
        previewObject.transform.position = GetSnapPosition(origin);
        foreach (var sr in previewObject.GetComponentsInChildren<SpriteRenderer>()) 
            sr.color = valid ? new Color(0.5f, 1f, 0.5f, 0.6f) : new Color(1f, 0.2f, 0.2f, 0.6f);
    }

    Vector3 GetSnapPosition(Vector3Int cell) {
        Vector3 cellCenter = groundTilemap.GetCellCenterWorld(cell);
        return cellCenter + new Vector3(groundTilemap.cellSize.x / 2f, groundTilemap.cellSize.y / 2f, 0);
    }

    bool IsAreaClear(Vector3Int origin) {
        foreach (var cell in GetCells(origin)) if (buildTilemap.HasTile(cell) || !groundTilemap.HasTile(cell)) return false;
        return true;
    }

    void MarkAreaOccupied(Vector3Int origin) {
        foreach (var cell in GetCells(origin)) {
            Tile blocker = ScriptableObject.CreateInstance<Tile>();
            blocker.color = Color.clear;
            buildTilemap.SetTile(cell, blocker);
        }
    }

    Vector3Int[] GetCells(Vector3Int origin) {
        return new Vector3Int[] { origin, origin + Vector3Int.right, origin + Vector3Int.up, origin + Vector3Int.right + Vector3Int.up };
    }
}