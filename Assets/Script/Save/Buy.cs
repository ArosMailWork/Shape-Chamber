using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Buy : MonoBehaviour
{
    [SerializeField] private Animator _BuyAnimator;
    [SerializeField] private Feature _feature;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private GameObject oki;
    [SerializeField] private int cost;
    [SerializeField] private bool Toggle;
    [SerializeField] private bool ChangeMode = false;
    [SerializeField] private bool Buying = false;
    [SerializeField, CanBeNull] private List<Buy> otherModes;
    [SerializeField, CanBeNull] private List<Feature> MustUnlock;

    public void Awake()
    {
        priceText.text = cost + "$";
    }

    public void BuyItem()
    {
        if(Buying) return;

        bool allowBuy = true;
        if (MustUnlock.Count > 0)
        {
            foreach (var feature in MustUnlock)
            {
                if(!PlayerStats.Instance.CheckHaveFeature(feature)) allowBuy = false;
            }    
        }

        if (cost <= PlayerStats.Instance.Coins && !Buying && allowBuy)
        {
            //unlock
            Buying = true;
            PlayerStats.Instance.UnlockFeature(_feature);
            PlayerStats.Instance.ModifyCoins(cost, true);
            MainMenu.Instance.UpdateCoin();
            _BuyAnimator.SetTrigger("Unlock");
        }
        else
        {
            //nope, play ignore anim
            _BuyAnimator.SetTrigger("Locked");
        }
    }
    public void OnValidate()
    {
        if (priceText != null) priceText.text = cost + "$";
    }

    public void ToggleMode()
    {
        Debug.Log("Change Mode");
        
        this.Toggle = !this.Toggle;
        if (Toggle)
            PlayerStats.Instance.ToggleFeature(_feature, Toggle);
        else
            PlayerStats.Instance.ToggleFeature(Feature.SpaceMode, true);
        
        
        oki.SetActive(Toggle);

        foreach (var mode in otherModes)
        {
            mode.SetModeFalse();
        }
    }

    public void SetModeFalse()
    {
        Toggle = false;
        oki.SetActive(Toggle);
    }

    public void ToggleSkill()
    {
        Debug.Log("Toggle Skill: " + _feature);
        
        if (ChangeMode)
        {
            ToggleMode();
            return;
        }
        
        this.Toggle = !this.Toggle;
        PlayerStats.Instance.ToggleFeature(_feature, Toggle);
        oki.SetActive(Toggle);
        if(Toggle) Shop.Instance.PlayToggleSound();
    }
    
    public void ShopSetToggle(bool SetToggle)
    {
        Toggle = SetToggle;
        
        if (ChangeMode)
        {
            Gamemode currentMode = PlayerStats.Instance.selectedGamemode;
            switch (currentMode)
            {
                case Gamemode.Flappy:
                    if (_feature == Feature.FlappyMode && PlayerStats.Instance.unlockFlappyMode)
                    {
                        this.oki.SetActive(true);
                        foreach (var mode in otherModes)
                        {
                            mode.SetModeFalse();
                        }
                    }
                    break;
                case Gamemode.Platform:
                    if (_feature == Feature.HardMode && PlayerStats.Instance.unlockHardMode)
                    {
                        this.oki.SetActive(true);
                        foreach (var mode in otherModes)
                        {
                            mode.SetModeFalse();
                        }
                    }
                        break;
                case Gamemode.Pogo:
                    if (_feature == Feature.PogoMode && PlayerStats.Instance.unlockPogoMode)
                    {
                        this.oki.SetActive(true);
                        foreach (var mode in otherModes)
                        {
                            mode.SetModeFalse();
                        }
                    }
                    break;
                default:
                    break;
            }
            return;
        }
        
        PlayerStats.Instance.ToggleFeature(_feature, Toggle);
        this.oki.SetActive(Toggle);
    }
    
    public void TestClick()
    {
        Debug.Log("test");
    }
}
