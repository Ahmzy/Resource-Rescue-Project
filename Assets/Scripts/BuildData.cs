using UnityEngine;

[System.Serializable]
public class BuildLevel
{
    public Sprite sprite;

    public float waterChange;
    public float foodChange;
    public float healthChange;
}

[System.Serializable]
public class BuildData
{
    public string buildID;

    public BuildLevel[] levels;
}