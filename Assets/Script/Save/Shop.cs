using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    [FoldoutGroup("Obj")]
    public GameObject FlappyModeLock;
    [FoldoutGroup("Obj")]
    public GameObject HardModeLock;
    [FoldoutGroup("Obj")]
    public GameObject PogoModeLock;
    [FoldoutGroup("Obj")]
    public GameObject DashLock;
    [FoldoutGroup("Obj")]
    public GameObject ShieldLock;
    [FoldoutGroup("Obj")]
    public GameObject ForniteLock;
    [FoldoutGroup("Obj")]
    public GameObject SpiderRuneLock;

    [FoldoutGroup("Toggle")]
    public Buy Dash, Shield, Block, Spider, FlappyMode, HardMode, PogoMode;

    [FoldoutGroup("Toggle")] 
    public AudioSource audioPlayer;
    [FoldoutGroup("Toggle")] 
    public AudioClip ToggleOnClip;

    [FoldoutGroup("Current Unlock")]
    public bool unlockFlappyMode, unlockHardMode, unlockPogoMode,
                unlockDash, unlockShield, unlockFornite, unlockSpiderRune;

    [FoldoutGroup("Current Toggle")]
    public bool toggleFlappyMode, toggleHardmode, togglePogoMode,
                toggleDash, toggleShield, toggleFornite, toggleSpiderRune;

    public static Shop Instance;
    
    
    public void LoadSave()
    {
        unlockFlappyMode = PlayerStats.Instance.unlockFlappyMode;
        unlockHardMode = PlayerStats.Instance.unlockHardMode;
        unlockDash = PlayerStats.Instance.unlockDash;
        unlockShield = PlayerStats.Instance.unlockShield;
        unlockFornite = PlayerStats.Instance.unlockFornite;
        unlockSpiderRune = PlayerStats.Instance.unlockSpiderRune;
        unlockPogoMode = PlayerStats.Instance.unlockPogoMode;
        
        toggleDash = PlayerStats.Instance.toggleDash;
        toggleShield = PlayerStats.Instance.toggleShield;
        toggleFornite = PlayerStats.Instance.toggleFornite;
        toggleSpiderRune = PlayerStats.Instance.toggleSpiderRune;

        switch (PlayerStats.Instance.selectedGamemode)
        {
            case Gamemode.Flappy:
                toggleFlappyMode = true;
                toggleHardmode = false;
                togglePogoMode = false;
                break;
            case Gamemode.Platform:
                toggleHardmode = true;
                toggleFlappyMode = false;
                togglePogoMode = false;
                break;
            case Gamemode.Pogo:
                togglePogoMode = true;
                toggleHardmode = false;
                toggleFlappyMode = false;
                break;
            case Gamemode.Space:
                togglePogoMode = false;
                toggleHardmode = false;
                toggleFlappyMode = false;
                break;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        else Instance = this;
    }

    private void Start()
    {
        CheckLock();
    }

    public void PlayToggleSound()
    {
        audioPlayer.PlayOneShot(ToggleOnClip);
    }

    public void CheckLock()
    {
        LoadSave();
        UpdateLockState(FlappyModeLock, unlockFlappyMode);
        UpdateLockState(HardModeLock, unlockHardMode);
        UpdateLockState(PogoModeLock, unlockPogoMode);
        
        UpdateLockState(DashLock, unlockDash);
        UpdateLockState(ShieldLock, unlockShield);
        UpdateLockState(ForniteLock, unlockFornite);
        UpdateLockState(SpiderRuneLock, unlockSpiderRune);

        UpdateToggleState(Dash, toggleDash);
        UpdateToggleState(Shield, toggleShield);
        UpdateToggleState(Block, toggleFornite);
        UpdateToggleState(Spider, toggleSpiderRune);
        
        UpdateToggleState(HardMode, toggleFlappyMode);
        UpdateToggleState(FlappyMode, toggleHardmode);
        UpdateToggleState(PogoMode, togglePogoMode);

    }

    private void UpdateLockState(GameObject lockObject, bool unlock)
    {
        lockObject.SetActive(!unlock);
        lockObject.GetComponentInChildren<FadeEffect>()._canvasGroup.alpha = 1;
    }

    private void UpdateToggleState(Buy ToggleObj, bool toggle)
    {
        ToggleObj.ShopSetToggle(toggle);
    }
}
