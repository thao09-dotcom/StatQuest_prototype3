using UnityEngine;
using UnityEngine.SceneManagement;

public class Setting : MonoBehaviour
{
   public void changeScene()
    {
        SceneManager.LoadScene("Instructions");
    }
}
