using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI SummaryCoins;
    [SerializeField] private TextMeshProUGUI SummaryTime;
    [SerializeField] private SurviveTimer SumTimer;
    
    
    public void SetStats(int Coins)
    {
        SummaryCoins.text = "Coins gain: " + Coins;
        SummaryTime.text = "Time Survived: " + SumTimer.timerText.text;
    }
}
