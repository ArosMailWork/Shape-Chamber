using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SurviveTimer : MonoBehaviour
{
    public bool toggle = true;
    public TextMeshProUGUI timerText;
    private float startTime;

    void Start()
    {
        toggle = true;
        startTime = Time.time;
    }

    void Update()
    {
        if(!toggle) return;
        
        float t = Time.time - startTime;
        string minutes = ((int)t / 60).ToString();
        string seconds = (t % 60).ToString("00");
        string milliseconds = ((int)((t * 1000) % 1000)).ToString("000").Substring(0, 2); // Take only the first 2 digits
        timerText.text = string.Format("{0}:{1}:{2}", minutes, seconds, milliseconds);
    }

    public void StopTime()
    {
        toggle = false;
    }
}