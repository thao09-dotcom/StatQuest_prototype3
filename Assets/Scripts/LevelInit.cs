using UnityEngine;

public class LevelInit : MonoBehaviour
{
    private void Start()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ClearMessage();
        }
    }
}
