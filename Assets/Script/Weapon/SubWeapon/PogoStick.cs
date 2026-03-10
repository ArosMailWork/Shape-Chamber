using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PogoStick : MonoBehaviour
{
    private PlayerController _playerController;
    private void Awake()
    {
        _playerController = GetComponentInParent<PlayerController>();
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        Debug.Log("Bounce");
        _playerController.ApplyJump();
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("Bounce");
        _playerController.ApplyJump();
    }
}
