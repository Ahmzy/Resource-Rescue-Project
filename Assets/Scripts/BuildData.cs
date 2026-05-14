using UnityEngine;

[System.Serializable]
public class BuildLevel
{
    public Sprite sprite;

    [Header("UI")]
    public string levelName;

    [TextArea]
    public string description;

    [Header("Stats")]
    public float waterChange;
    public float foodChange;
    public float healthChange;

    [Header("Budget Cost")]
    public int coinCost;
}


[System.Serializable]
public class BuildData
{
    public string buildID;

    public BuildLevel[] levels;
}