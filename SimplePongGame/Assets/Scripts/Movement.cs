using System;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [Header("Input")]   // Different inputs for each player
    [SerializeField] KeyCode _upKey;
    [SerializeField] KeyCode _downKey;

    [Header("Speed")]
    [SerializeField] float _speed = 5f;

    Rigidbody _rb;
    Vector3 _moveVector; // Vector needed to apply force for movement

    void Start()
    {
        _rb = GetComponent<Rigidbody>(); // Gets rigid body component
    }

    void Update()
    {
        if (Input.GetKey(_upKey)) // Moving up
        {
            _moveVector = transform.forward * 1;
        }
        else if (Input.GetKey(_downKey)) // Moving down
        {
            _moveVector = transform.forward * -1;
        }
        else // Removes any force on player
        {
            _moveVector = Vector3.zero;
        }
    }

    private void FixedUpdate()
    {
        _rb.AddForce(_moveVector * _speed); // Adds force to player to move
    }
}
