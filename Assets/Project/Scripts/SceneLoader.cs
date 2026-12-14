using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void OpenGame()
    {
        SceneManager.LoadScene("GameScene");
    }

   public void OpenMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
