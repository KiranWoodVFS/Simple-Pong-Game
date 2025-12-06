using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int GameSceneIndex = 1;

    // Starts the game
    public void StartGame()
    {
        SceneManager.LoadScene(GameSceneIndex);
    }

    // Quits the game. Won't work in Unity Editor
    public void QuitGame()
    {
        Application.Quit();
    }
}
