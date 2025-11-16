using UnityEngine;
using TMPro;

public class StatInfoUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyText;
    public TextMeshProUGUI exampleText;

    // No need to SetActive in Start, just clear text if you want
    private void Start()
    {
        if (titleText != null) titleText.text = "";
        if (bodyText != null) bodyText.text = "";
        if (exampleText != null) exampleText.text = "";
    }

    // Called by the Mean button
    public void ShowMeanPanel()
    {
        gameObject.SetActive(true);  // turn panel ON
        ShowMean();
    }

    // Called by the Median button
    public void ShowMedianPanel()
    {
        gameObject.SetActive(true);  // turn panel ON
        ShowMedian();
    }

    // Called by the Mode button
    public void ShowModePanel()
    {
        gameObject.SetActive(true);  // turn panel ON
        ShowMode();
    }

    public void ShowMean()
    {
        if (titleText != null)
            titleText.text = "Mean = Average";

        if (bodyText != null)
            bodyText.text = "Add all the values and divide by how many there are. Every number affects the mean.";

        if (exampleText != null)
            exampleText.text = "Example: (2 + 4 + 10) / 3 = 16 / 3 ≈ 5.3";
    }

    public void ShowMedian()
    {
        if (titleText != null)
            titleText.text = "Median = Middle";

        if (bodyText != null)
            bodyText.text = "Sort the numbers. The median is the value in the middle. Extreme values on the ends don’t matter.";

        if (exampleText != null)
            exampleText.text = "Example: 1, 3, 6, 8, 9 → median is 6.";
    }

    public void ShowMode()
    {
        if (titleText != null)
            titleText.text = "Mode = Most";

        if (bodyText != null)
            bodyText.text = "The mode is the value that appears most often. It shows the most common result.";

        if (exampleText != null)
            exampleText.text = "Example: 1,3,2,5,1 → mode is 1 (it repeats the most).";
    }

    // Close button calls this
    public void HidePanel()
    {
        gameObject.SetActive(false);
    }
}
