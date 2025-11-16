using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void changeScene()
    {
        SceneManager.LoadScene("mainMenu");
    }
}
