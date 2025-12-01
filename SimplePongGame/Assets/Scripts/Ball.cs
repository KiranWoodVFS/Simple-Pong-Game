using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Ball : MonoBehaviour
{
    [SerializeField] float _speed = 10f;
    [SerializeField] float _waitTime = 3f;  // Delay until ball starts moving
    [SerializeField] int _minStartingAngle = 15;  // Min angle for ball to move towards
    [SerializeField] int _maxStartingAngle = 75;  // Max angle for ball to move towards
    
    Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();

        StartCoroutine("StartGame");
    }

    // Starts the Game
    IEnumerator StartGame()
    {
        int randomRotation = Random.Range(_minStartingAngle, _maxStartingAngle+1); // Randomizes the angle the ball moves
        int rotationDirection = 0;

        // Randomizes which side of direction it's to go to
        while (rotationDirection == 0)
        {
            rotationDirection = Random.Range(-1, 2);
        }

        transform.rotation = Quaternion.Euler(0, randomRotation * rotationDirection, 0); // Moves to new rotation
        yield return new WaitForSeconds(_waitTime);
        _rb.AddForce(transform.right * _speed, ForceMode.Impulse);  // Adds force to move
    }
}
