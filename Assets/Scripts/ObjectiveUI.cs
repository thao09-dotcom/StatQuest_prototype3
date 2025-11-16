using UnityEngine;

public class ObjectivesUI : MonoBehaviour
{
    public GameObject objectivesPanel;

    private void Start()
    {
        if (objectivesPanel != null)
            objectivesPanel.SetActive(false);
    }

    public void ShowObjectives()
    {
        objectivesPanel.SetActive(true);
    }

    public void HideObjectives()
    {
        objectivesPanel.SetActive(false);
    }
}
