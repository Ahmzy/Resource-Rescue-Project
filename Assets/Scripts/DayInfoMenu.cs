using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class DayInfoMenu : MonoBehaviour
{
    public GameObject panel;
    public Text titleText;
    public Text descriptionText;

    public void ShowReport(int year, string message)
    {
        if (panel != null) {
            panel.SetActive(true);
            StartCoroutine(PopIn());
        }
        titleText.text = "Year " + year + " Results";
        descriptionText.text = message;
    }

    private IEnumerator PopIn()
    {
        panel.transform.localScale = Vector3.zero;
        float t = 0;
        while (t < 1) {
            t += Time.deltaTime * 4f;
            panel.transform.localScale = Vector3.one * Mathf.SmoothStep(0, 1, t);
            yield return null;
        }
    }

    public void Continue()
    {
        DaySystem ds = FindObjectOfType<DaySystem>();
        if (ds != null && ds.isGameOver)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        else
            panel.SetActive(false);
    }
}