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

    [Header("UI Buttons (match prefab index order)")]
    public List<Button> buildButtons;

    [Header("Preview Colors")]
    public Color validColor = new Color(1f, 1f, 1f, 0.5f);
    public Color invalidColor = new Color(1f, 0.3f, 0.3f, 0.5f);

    private GameObject previewObject;

    private HashSet<GameObject> placedPrefabs = new HashSet<GameObject>();

    void Update()
    {
        if (currentPrefab == null) return;

        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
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
        if (currentPrefab == null) return;
        if (!CanPlace(origin)) return;

        if (placedPrefabs.Contains(currentPrefab))
        {
            Debug.Log("Already placed.");
            return;
        }

        Vector3 spawnPos = GetWorldPosition(origin);

        Instantiate(currentPrefab, spawnPos, Quaternion.identity);

        placedPrefabs.Add(currentPrefab);

        MarkOccupied(origin);

        // ---------------- AUTO DESELECT ----------------
        currentPrefab = null;

        if (previewObject != null)
        {
            Destroy(previewObject);
            previewObject = null;
        }
    }

    // ---------------- SELECTION FROM UI ----------------

    public void SelectPrefab(int index)
    {
        if (index < 0 || index >= prefabs.Count) return;

        GameObject prefab = prefabs[index];

        // ❌ block selection if already placed
        if (placedPrefabs.Contains(prefab))
        {
            Debug.Log("Already placed — button disabled.");
            return;
        }

        currentPrefab = prefab;
    }

    // ---------------- OPTIONAL: CALL THIS AFTER PLACE ----------------

    void DisableButton(GameObject prefab)
    {
        int index = prefabs.IndexOf(prefab);

        if (index >= 0 && index < buildButtons.Count)
        {
            buildButtons[index].interactable = false;
        }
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

    // ---------------- OCCUPY GRID ----------------

    void MarkOccupied(Vector3Int origin)
    {
        foreach (Vector3Int cell in GetCells(origin))
        {
            Tile blocker = ScriptableObject.CreateInstance<Tile>();
            blocker.color = new Color(0, 0, 0, 0);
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
            sr.color = valid ? validColor : invalidColor;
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
        Vector3 a = groundTilemap.GetCellCenterWorld(origin);
        Vector3 b = groundTilemap.GetCellCenterWorld(origin + new Vector3Int(1, 1, 0));
        return (a + b) * 0.5f;
    }
}