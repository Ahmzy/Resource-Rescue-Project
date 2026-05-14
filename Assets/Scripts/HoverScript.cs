using UnityEngine;
using UnityEngine.UI;

public class HoverScript : MonoBehaviour
{
    public static HoverScript Instance;

    [Header("Panel")]
    public GameObject panel;

    [Header("Texts")]
    public Text titleText;
    public Text descriptionText;
    public Text costText;
    public Text waterText;
    public Text foodText;
    public Text healthText;

    void Awake()
    {
        Instance = this;

        panel.SetActive(false);
    }

    public void Show(BuildLevel level)
    {
        panel.SetActive(true);

        titleText.text = level.levelName;
        descriptionText.text = level.description;

        costText.text = level.coinCost.ToString();

        waterText.text = level.waterChange.ToString();
        foodText.text = level.foodChange.ToString();
        healthText.text = level.healthChange.ToString(); 
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}