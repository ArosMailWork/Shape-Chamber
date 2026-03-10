using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AutoBreakPlatform : MonoBehaviour
{
    private Animator platformAnimator;
    public float lifeTime;
    [SerializeField] private GameObject PlatformScale;

    private void Awake()
    {
        platformAnimator = GetComponent<Animator>();
    }

    void Start()
    {
        Invoke(nameof(SelfDestruct), lifeTime);
    }

    void SelfDestruct()
    {
        platformAnimator.SetTrigger("Shrink");
    }

    public void Remove()
    {
        Destroy(this.PlatformScale);
    }
}
