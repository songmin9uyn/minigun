using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public void OnpressPlayerAgain()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OnPressMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
    
}
