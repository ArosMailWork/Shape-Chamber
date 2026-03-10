using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public enum Feature
{
    SpaceMode, FlappyMode, HardMode,
    PogoMode, Dash, Shield, Fornite, SpiderRune
}
public enum Gamemode
{
    Space, Flappy, Platform, Pogo
}
public class PlayerStats : MonoBehaviour
{
    public int Coins = 0;
    public static PlayerStats Instance;

    public bool DevInfiniteCoins;
    
    //Shop
    [FoldoutGroup("Unlocked")] 
    public bool unlockFlappyMode, unlockHardMode, unlockPogoMode,
                unlockDash, unlockShield, unlockFornite, unlockSpiderRune;

    [FoldoutGroup("Toggle Settings")] 
    public Gamemode selectedGamemode;
    [FoldoutGroup("Toggle Settings")] 
    public bool toggleDash, toggleShield, toggleFornite, toggleSpiderRune;

    private void Awake()
    {
        LoadData();
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        else Instance = this;
        
        DontDestroyOnLoad(this.gameObject);
    }
    
    private void Start()
    {
        LoadData();
    }
    public void LoadData()
    {
        Coins = PlayerPrefs.GetInt("Coins");
        unlockFlappyMode = PlayerPrefs.GetInt("unlockFlappyMode") == 1; // Convert int to bool
        unlockHardMode = PlayerPrefs.GetInt("unlockHardMode") == 1; // Convert int to bool
        unlockPogoMode = PlayerPrefs.GetInt("unlockPogoMode") == 1; // Convert int to bool
        unlockDash = PlayerPrefs.GetInt("unlockDash") == 1; // Convert int to bool
        unlockShield = PlayerPrefs.GetInt("unlockShield") == 1; // Convert int to bool
        unlockFornite = PlayerPrefs.GetInt("unlockFornite") == 1; // Convert int to bool
        unlockSpiderRune = PlayerPrefs.GetInt("unlockSpiderRune") == 1; // Convert int to bool
        
        toggleDash = PlayerPrefs.GetInt("toggleDash") == 1; // Convert int to bool
        toggleShield = PlayerPrefs.GetInt("toggleShield") == 1; // Convert int to bool
        toggleFornite = PlayerPrefs.GetInt("toggleFornite") == 1; // Convert int to bool
        toggleSpiderRune = PlayerPrefs.GetInt("toggleSpiderRune") == 1; // Convert int to bool
        
        selectedGamemode = (Gamemode)PlayerPrefs.GetInt("selectedGamemode", (int)selectedGamemode); // Convert int to bool
        
    }
    [Button]
    public void SaveData()
    {
        //Debug.Log("Saved");
        PlayerPrefs.SetInt("Coins", Coins);
        PlayerPrefs.SetInt("unlockFlappyMode", unlockFlappyMode ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("unlockHardMode", unlockHardMode ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("unlockPogoMode", unlockPogoMode ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("unlockDash", unlockDash ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("unlockShield", unlockShield ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("unlockFornite", unlockFornite ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("unlockSpiderRune", unlockSpiderRune ? 1 : 0); // Convert bool to int
        
        PlayerPrefs.SetInt("toggleDash", toggleDash ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("toggleShield", toggleShield ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("toggleFornite", toggleFornite ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("toggleSpiderRune", toggleSpiderRune ? 1 : 0); // Convert bool to int
        PlayerPrefs.SetInt("selectedGamemode", (int)selectedGamemode);

        LoadData();
    }

    public void ResetData()
    {
        Coins = 0;
        unlockFlappyMode = false;
        unlockHardMode = false;
        unlockPogoMode = false;
        unlockDash = false;
        unlockShield = false;
        unlockFornite = false;
        unlockSpiderRune = false;
        
        toggleDash = false;
        toggleShield = false;
        toggleFornite = false;
        toggleSpiderRune = false;

        selectedGamemode = Gamemode.Space;

        SaveData();
        LoadData();
    }
    
    public void CheatData()
    {
        Coins = 999999;
        unlockFlappyMode = false;
        unlockHardMode = false;
        unlockPogoMode = false;
        unlockDash = false;
        unlockShield = false;
        unlockFornite = false;
        unlockSpiderRune = false;
        
        toggleDash = false;
        toggleShield = false;
        toggleFornite = false;
        toggleSpiderRune = false;

        selectedGamemode = Gamemode.Space;

        SaveData();
        LoadData();
    }

    public void ModifyCoins(int amount, bool MinusMode = false)
    {
        if (DevInfiniteCoins && MinusMode) amount = 0;
        
        if (!MinusMode) Coins += amount;
        else Coins -= amount;
        SaveData();
    }
    
    public void UnlockFeature(Feature feature)
    {
        Debug.Log(feature);
        
        switch (feature)
        {
            case Feature.FlappyMode:
                Debug.Log("unlocked " + feature);
                unlockFlappyMode = true;
                break;
            case Feature.HardMode:
                Debug.Log("unlocked " + feature);
                unlockHardMode = true;
                break;
            case Feature.PogoMode:
                Debug.Log("unlocked " + feature);
                unlockPogoMode = true;
                break;
            case Feature.Dash:
                Debug.Log("unlocked " + feature);
                unlockDash = true;
                break;
            case Feature.Shield:
                Debug.Log("unlocked " + feature);
                unlockShield = true;
                break;
            case Feature.Fornite:
                Debug.Log("unlocked " + feature);
                unlockFornite = true;
                break;
            case Feature.SpiderRune:
                Debug.Log("unlocked " + feature);
                unlockSpiderRune = true;
                break;
            default:
                Debug.LogWarning("Feature not found: " + feature);
                break;
        }
        
        SaveData();
    }
    public void ToggleFeature(Feature feature, bool toggle = true)
    {
        switch (feature)
        {
            case Feature.SpaceMode:
                if(toggle) selectedGamemode = Gamemode.Space; 
                break;
            case Feature.FlappyMode:
                if(toggle) selectedGamemode = Gamemode.Flappy; 
                break;
            case Feature.HardMode:
                if(toggle) selectedGamemode = Gamemode.Platform; 
                break;
            case Feature.PogoMode:
                if(toggle) selectedGamemode = Gamemode.Pogo; 
                break;
            case Feature.Dash:
                toggleDash = toggle;
                break;
            case Feature.Shield:
                toggleShield = toggle;
                break;
            case Feature.Fornite:
                toggleFornite = toggle;
                break;
            case Feature.SpiderRune:
                toggleSpiderRune = toggle;
                break;
            default:
                Debug.LogWarning("Feature not found: " + feature);
                break;
        }
        SaveData();
    }

    public bool CheckHaveFeature(Feature feature)
    {
        switch (feature)
        {
            case Feature.SpaceMode:
                return true;
                break;
            case Feature.FlappyMode:
                if(unlockFlappyMode) return true;
                break;
            case Feature.HardMode:
                if(unlockHardMode) return true;
                break;
            case Feature.PogoMode:
                if(unlockPogoMode) return true;
                break;
            case Feature.Dash:
                if(unlockDash) return true;
                break;
            case Feature.Shield:
                if(unlockShield) return true;
                break;
            case Feature.Fornite:
                if(unlockFornite) return true;
                break;
            case Feature.SpiderRune:
                if (unlockSpiderRune) return true;
                break;
            default:
                return false;
                break;
        }
        return false;
    }
}
