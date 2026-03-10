using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Animator MainMenuAnim;
    [SerializeField] private TextMeshProUGUI Wallet;
    [SerializeField] private TextMeshProUGUI Confirm;

    public static MainMenu Instance;
    public bool confirm;
    public bool confirm2;

    private void Awake()
    {
        if(Instance != null) Destroy(this.gameObject);
        else Instance = this;
    }

    private void Start()
    {
        confirm = false;
        confirm2 = false;
        Confirm.text = "bye bye save";
    }

    public void GotoShop()
    {
        MainMenuAnim.SetBool("Shop", true);
        UpdateCoin();
    }

    public void UpdateCoin()
    {
        string coin = "Coins: " + PlayerStats.Instance.Coins;
        Wallet.text = coin;
    }

    public void Back()
    {
        MainMenuAnim.SetBool("Shop", false);
        Confirm.text = "bye bye save";
        confirm = false;
        confirm2 = false;
    }

    public void GameStart()
    {
        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }

    public void ByeSave()
    {
        if (!confirm)
        {
            confirm = true;
            //show
            Confirm.text = "u sure ?";
            return;
        }

        if (!confirm2)
        {
            confirm2 = true;
            Confirm.text = "100% sure ???";
            return;
        }
        
        PlayerStats.Instance.ResetData();
        //PlayerStats.Instance.CheatData();
        Shop.Instance.CheckLock();
        Confirm.text = "bye bye save";
        UpdateCoin();
    }
}
