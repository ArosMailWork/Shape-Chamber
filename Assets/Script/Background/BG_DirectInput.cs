using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BG_DirectInput : MonoBehaviour
{
    public Vector2 PlayerInput;
    public Material mat;
    public float transitionScale = 0.05f;
    
    private PlayerController _playerController;
    private Vector2 _previousInput;

    private void Start()
    {
        _playerController = PlayerController.Instance;
    }

    private void Update()
    {
        PlayerInput = _playerController.InputVec;
        // Smoothly lerp the input vector over time
        Vector2 smoothInput = Vector2.Lerp(_previousInput, PlayerInput, Time.deltaTime * transitionScale);
        // Set the "_Direction" property of the material to the smoothed input vector
        mat.SetVector("_Direction", smoothInput);
        // Update the previous input vector for the next frame
        _previousInput = smoothInput;
    }
}
