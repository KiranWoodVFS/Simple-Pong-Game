using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseGame : MonoBehaviour
{
    string _ballTag = "Ball";
    
    private void OnTriggerEnter(Collider other)
    {
        // Checks if ball collided with trigger
        if ( other.CompareTag(_ballTag) )
        {
            LostGame();
        }
    }

    // Resets level
    private void LostGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
