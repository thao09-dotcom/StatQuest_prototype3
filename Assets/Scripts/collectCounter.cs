using UnityEngine;
using UnityEngine.UI;

public class collectCounter : MonoBehaviour
{
    public PlayerMovement player;   
    private Text counterText;   

    void Start()
    {
        counterText = GetComponent<Text>();  
    }

    void Update()
    {
        if (player != null)
        {
            counterText.text = $"Speed: {player.speedCount} | Jump: {player.jumpCount}";
        }
    }
}
