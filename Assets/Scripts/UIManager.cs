using UnityEngine.UI;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    
    [SerializeField] private Text counterText;        
    [SerializeField] private Text instructionText;    

    private Coroutine messageRoutine;

    private void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

    }

    private void Start()
    {
       
        UpdateCounter(0, 0);
        ClearMessage();
    }

    
    public void UpdateCounter(int speed, int jump)
    {
        if (counterText != null)
            counterText.text = $"Speed: {speed} | Jump: {jump}";
    }

    
    public void ShowMessage(string text, float duration = 10f)
    {
        if (instructionText == null) return;

        if (messageRoutine != null)
            StopCoroutine(messageRoutine);

        instructionText.text = text;
        instructionText.gameObject.SetActive(true);
        messageRoutine = StartCoroutine(HideAfterDelay(duration));
    }

    private System.Collections.IEnumerator HideAfterDelay(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        instructionText.gameObject.SetActive(false);
        messageRoutine = null;
    }

    public void ClearMessage()
    {
        if (instructionText == null) return;

        instructionText.text = "";
        instructionText.gameObject.SetActive(false);
    }

}

