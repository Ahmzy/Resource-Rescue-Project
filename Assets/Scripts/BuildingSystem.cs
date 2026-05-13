using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BuildingSystem : MonoBehaviour
{
    [Header("Tilemaps")]
    public Tilemap groundTilemap;
    public Tilemap buildTilemap;

    [Header("Prefabs")]
    public List<GameObject> prefabs = new List<GameObject>();
    public GameObject currentPrefab;

    [Header("UI Buttons")]
    public List<Button> buildButtons;

    [Header("Preview Colors")]
    public Color validColor = new Color(1f, 1f, 1f, 0.5f);
    public Color invalidColor = new Color(1f, 0.3f, 0.3f, 0.5f);

    private GameObject previewObject;

    // PREFAB -> PLACED INSTANCE
    private Dictionary<GameObject, GameObject> placedBuildings =
        new Dictionary<GameObject, GameObject>();

    void Update()
    {
        if (currentPrefab == null)
            return;

        Vector3 mousePos = Mouse.current.position.ReadValue();

        Vector3 worldPos =
            Camera.main.ScreenToWorldPoint(mousePos);

        worldPos.z = 0;

        Vector3Int origin = GetOrigin(worldPos);

        bool valid = CanPlace(origin);

        ShowPreview(origin, valid);

        if (Mouse.current.leftButton.wasPressedThisFrame && valid)
        {
            Place(origin);
        }
    }

    // ---------------- PLACE ----------------

    void Place(Vector3Int origin)
    {
        if (currentPrefab == null)
            return;

        if (!CanPlace(origin))
            return;

        if (placedBuildings.ContainsKey(currentPrefab))
        {
            Debug.Log("Already placed.");
            return;
        }

        Vector3 spawnPos = GetWorldPosition(origin);

        GameObject placed =
            Instantiate(currentPrefab, spawnPos, Quaternion.identity);

        placedBuildings[currentPrefab] = placed;

        // ---------------- APPLY LEVEL 0 RESOURCES ----------------

        BuildableObject buildable =
            placed.GetComponent<BuildableObject>();

        if (buildable != null &&
            buildable.buildData.levels.Length > 0)
        {
            BuildLevel level =
                buildable.buildData.levels[0];

            ResourceManager.AddWaterGlobal(level.waterChange);
            ResourceManager.AddFoodGlobal(level.foodChange);
            ResourceManager.AddHealthGlobal(level.healthChange);
        }

        MarkOccupied(origin);

        // ---------------- AUTO DESELECT ----------------

        currentPrefab = null;

        if (previewObject != null)
        {
            Destroy(previewObject);
            previewObject = null;
        }
    }

    // ---------------- UI SELECTION ----------------

    public void SelectPrefab(int index)
    {
        if (index < 0 || index >= prefabs.Count)
            return;

        GameObject prefab = prefabs[index];

        // ALREADY PLACED -> UPGRADE
        if (placedBuildings.ContainsKey(prefab))
        {
            UpgradeBuilding(prefab);
            return;
        }

        currentPrefab = prefab;

        if (previewObject != null)
        {
            Destroy(previewObject);
            previewObject = null;
        }
    }

    // ---------------- UPGRADE ----------------

    void UpgradeBuilding(GameObject prefab)
    {
        GameObject placed = placedBuildings[prefab];

        BuildableObject buildable =
            placed.GetComponent<BuildableObject>();

        if (buildable == null)
            return;

        int nextLevel =
            buildable.currentLevel + 1;

        if (nextLevel >= buildable.buildData.levels.Length)
        {
            Debug.Log("Max level reached.");
            return;
        }

        BuildLevel next =
            buildable.buildData.levels[nextLevel];

        // ---------------- RESOURCE CHECK ----------------

        if (!ResourceManager.CanAfford(
            next.waterChange,
            next.foodChange,
            next.healthChange))
        {
            Debug.Log("Not enough resources.");
            return;
        }

        buildable.currentLevel = nextLevel;

        // ---------------- APPLY RESOURCES ----------------

        ResourceManager.AddWaterGlobal(next.waterChange);
        ResourceManager.AddFoodGlobal(next.foodChange);
        ResourceManager.AddHealthGlobal(next.healthChange);

        // ---------------- UPDATE SPRITE ----------------

        if (buildable.spriteRenderer != null)
        {
            buildable.spriteRenderer.sprite = next.sprite;
        }

        Debug.Log(prefab.name + " upgraded to level " + nextLevel);
    }

    // ---------------- VALIDATION ----------------

    bool CanPlace(Vector3Int origin)
    {
        foreach (Vector3Int cell in GetCells(origin))
        {
            if (!groundTilemap.HasTile(cell))
                return false;

            if (buildTilemap.HasTile(cell))
                return false;
        }

        return true;
    }

    // ---------------- OCCUPY ----------------

    void MarkOccupied(Vector3Int origin)
    {
        foreach (Vector3Int cell in GetCells(origin))
        {
            Tile blocker =
                ScriptableObject.CreateInstance<Tile>();

            blocker.color =
                new Color(0, 0, 0, 0);

            buildTilemap.SetTile(cell, blocker);
        }
    }

    // ---------------- PREVIEW ----------------

    void ShowPreview(Vector3Int origin, bool valid)
    {
        Vector3 pos = GetWorldPosition(origin);

        if (previewObject == null)
        {
            previewObject = Instantiate(currentPrefab);

            previewObject.name = "Preview";
        }

        previewObject.transform.position = pos;

        foreach (var sr in previewObject.GetComponentsInChildren<SpriteRenderer>())
        {
            sr.color =
                valid ? validColor : invalidColor;
        }
    }

    // ---------------- GRID ----------------

    Vector3Int GetOrigin(Vector3 worldPos)
    {
        return groundTilemap.WorldToCell(worldPos);
    }

    Vector3Int[] GetCells(Vector3Int origin)
    {
        return new Vector3Int[]
        {
            origin,
            origin + Vector3Int.right,
            origin + Vector3Int.up,
            origin + Vector3Int.right + Vector3Int.up
        };
    }

    Vector3 GetWorldPosition(Vector3Int origin)
    {
        Vector3 a =
            groundTilemap.GetCellCenterWorld(origin);

        Vector3 b =
            groundTilemap.GetCellCenterWorld(
                origin + new Vector3Int(1, 1, 0));

        return (a + b) * 0.5f;
    }
}