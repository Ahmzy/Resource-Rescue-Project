using UnityEngine;

public class BuildableObject : MonoBehaviour
{
    public BuildData buildData;

    public int currentLevel = 0;

    [HideInInspector]
    public SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("No SpriteRenderer found on " + gameObject.name);
        }
    }
}