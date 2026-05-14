using UnityEngine;
using UnityEngine.EventSystems;

public class BuildButtonHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public BuildingSystem buildingSystem;

    public int prefabIndex;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (prefabIndex < 0 ||
            prefabIndex >= buildingSystem.prefabs.Count)
            return;

        GameObject prefab =
            buildingSystem.prefabs[prefabIndex];

        BuildableObject prefabBuildable =
            prefab.GetComponent<BuildableObject>();

        if (prefabBuildable == null)
            return;

        BuildLevel[] levels =
            prefabBuildable.buildData.levels;

        if (levels.Length == 0)
            return;

        int levelToShow = 0;

        // ---------------- IF BUILDING EXISTS ----------------

        if (buildingSystem.placedBuildings.ContainsKey(prefab))
        {
            GameObject placed =
                buildingSystem.placedBuildings[prefab];

            BuildableObject placedBuildable =
                placed.GetComponent<BuildableObject>();

            // ---------------- MAX LEVEL CHECK ----------------

            if (placedBuildable.currentLevel >= levels.Length - 1)
            {
                // Already at max level — do not show tooltip
                return;
            }

            // SHOW NEXT UPGRADE
            levelToShow =
                placedBuildable.currentLevel + 1;
        }

        // ---------------- CLAMP ----------------

        levelToShow =
            Mathf.Clamp(levelToShow, 0, levels.Length - 1);

        // ---------------- SHOW UI ----------------

        HoverScript.Instance.Show(levels[levelToShow]);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HoverScript.Instance.Hide();
    }
}