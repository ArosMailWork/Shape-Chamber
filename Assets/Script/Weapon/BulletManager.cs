using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    public static BulletManager Instance;
    private void Awake()
    {
        Instance = this;
    }

    public void Freeze()
    {
        // Get all child objects of the current GameObject
        foreach (Transform child in transform)
        {
            // Check if the child has the Bullet component
            Bullet bulletComponent = child.GetComponent<Bullet>();
            if (bulletComponent != null)
            {
                // Set the Freeze boolean of the Bullet component to true
                bulletComponent.bulletRB.velocity = Vector2.zero;
            }
        }
    }
}
