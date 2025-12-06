using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseGame : MonoBehaviour
{
    string _ballTag = "Ball";
    public int TitleSceneIndex = 0;
    
    private void OnTriggerEnter(Collider other)
    {
        // Checks if ball collided with trigger
        if ( other.CompareTag(_ballTag) )
        {
            LostGame();
        }
    }

    // Leaves back to starting screen
    private void LostGame()
    {
        SceneManager.LoadScene(TitleSceneIndex);
    }
}
