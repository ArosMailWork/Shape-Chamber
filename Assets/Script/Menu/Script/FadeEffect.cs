using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
public class FadeEffect : MonoBehaviour
{
    public CanvasGroup _canvasGroup;
    public float _lerpTime;
    private float _currentAlpha;
    private float _targetAlpha;
    public float _currentLerpTime;

    public bool locked = true;
    public bool inGame = false;
    private void Awake()
    {
        _currentAlpha = _canvasGroup.alpha;
        _targetAlpha = _currentAlpha;
        _lerpTime = 0f;
        _currentLerpTime = 0f;
    }

    private void Start()
    {
        if (locked) _canvasGroup.alpha = 1;
        else _canvasGroup.alpha = 0;
    }

    private void Update()
    {
        if (_currentLerpTime < _lerpTime)
        {
            _currentLerpTime += Time.deltaTime;
            float t = _currentLerpTime / _lerpTime;
            _canvasGroup.alpha = Mathf.Lerp(_currentAlpha, _targetAlpha, t);
        }
        
        _canvasGroup.blocksRaycasts = (_canvasGroup.alpha == 0);
    }

    private void OnEnable()
    {
        CanvasOff();
    }

    public async UniTaskVoid CanvasOff()
    {
        AlphaLerp(0, 0.5f);
        await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
        if(!inGame) _canvasGroup.gameObject.SetActive(false);
    }

    public void AlphaLerp(float targetValue, float lerpTime)
    {
        _currentAlpha = _canvasGroup.alpha;
        _targetAlpha = targetValue;
        _lerpTime = lerpTime;
        _currentLerpTime = 0f;
    }
}