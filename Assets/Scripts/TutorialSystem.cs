using UnityEngine;
using UnityEngine.UI;

public class TutorialSystem : MonoBehaviour
{
    [System.Serializable]
    public class TutorialTip
    {
        public GameObject arrow;

        [TextArea]
        public string description;
    }

    [Header("Tutorial Steps")]
    public TutorialTip[] tips;

    [Header("UI")]
    public GameObject tutorialPanel;
    public Text descriptionText;
    public Button nextButton;
    public Text nextButtonText;

    private int currentIndex = 0;

    void Start()
    {
        tutorialPanel.SetActive(true);
        ShowTip(0);
    }

    // --------------------------------------------------------
    //  Shows the tip at the given index.
    //  Hides all arrows first, then activates only the current one.
    // --------------------------------------------------------
    void ShowTip(int index)
    {
        // Hide every arrow
        foreach (TutorialTip tip in tips)
        {
            if (tip.arrow != null)
                tip.arrow.SetActive(false);
        }

        // Show the current arrow and description
        TutorialTip current = tips[index];

        if (current.arrow != null)
            current.arrow.SetActive(true);

        if (descriptionText != null)
            descriptionText.text = current.description;

        // Change button label on the last tip
        if (nextButtonText != null)
            nextButtonText.text = (index >= tips.Length - 1) ? "Got it!" : "Next";
    }

    // --------------------------------------------------------
    //  Wired to the Next button in the Inspector (Button.OnClick)
    // --------------------------------------------------------
    public void OnNextPressed()
    {
        currentIndex++;

        if (currentIndex >= tips.Length)
        {
            // All tips shown — close the panel
            tutorialPanel.SetActive(false);

            // Hide any remaining arrow just in case
            foreach (TutorialTip tip in tips)
                if (tip.arrow != null)
                    tip.arrow.SetActive(false);

            return;
        }

        ShowTip(currentIndex);
    }
}