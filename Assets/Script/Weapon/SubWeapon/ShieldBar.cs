using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class ShieldBar : MonoBehaviour
{
    private Slider ShieldSlider;
    [ReadOnly] public float currentValue;
    [ReadOnly] public float targetValue;
    public float currentVelocity;
    [SerializeField, ReadOnly] private bool isUpdating;

    public bool toggleShow = true;
    [SerializeField] private Image Background;
    [SerializeField] private Image Fill;
    [SerializeField] private float showHideSpeed = 0.1f;

    private Color BGColor;
    private Color FillColor;
    private bool UpdateToggle = true;

    private void Awake()
    {
        ShieldSlider = GetComponent<Slider>();
        targetValue = 1;
        isUpdating = true;

        BGColor = Background.color;
        FillColor = Fill.color;
    }
    private void Update()
    {
        if (isUpdating)
        {
            toggleShow = true;
            currentValue = Mathf.SmoothDamp(currentValue, targetValue, ref currentVelocity, 0.1f);
            ShieldSlider.value = currentValue;
            if (Mathf.Approximately(currentValue, targetValue)) isUpdating = false;
        }
    }
    
    public void UpdateShield(float updatedHP, float maxHP)
    {
        float value = updatedHP / maxHP;
        targetValue = value;
        isUpdating = true;
    }

    private void HideShieldBar()
    {
        if (Background.color == Color.clear && Fill.color == Color.clear) return;
        //Debug.Log("Hide");
            
        Background.color = Color.Lerp(Background.color, Color.clear, showHideSpeed * 5);
        Fill.color = Color.Lerp(Fill.color, Color.clear, showHideSpeed);
    }
}
