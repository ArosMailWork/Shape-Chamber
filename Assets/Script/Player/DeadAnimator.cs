using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class DeadAnimator : MonoBehaviour
{
    public float ShakeRate;
    public float ShakeTime;
    [SerializeField] private ParticleSystem _particleSystem;
    [SerializeField] private ParticleSystem _particleSystem_Explode;
    [SerializeField] private ParticleSystem _particleSystem_Explode_Special;
    [SerializeField] private Animator loseUI;
    
    public void StartShake()
    {
        ExtraCamShake.Instance.ActivateShake();
    }
    
    public void StartRepeatingShake()
    {
        Debug.Log("Shake Repeat");
        InvokeRepeating(nameof(StartShake), 0, ShakeRate);
        Invoke(nameof(StopRepeatingShake), ShakeTime);
    }
    private void StopRepeatingShake()
    {
        Debug.Log("Shake Repeat Stop");
        CancelInvoke("StartShake");
    }

    public void SetPosParticle()
    {
        _particleSystem.transform.position = PlayerController.Instance.transform.position;
        _particleSystem_Explode.transform.position = PlayerController.Instance.transform.position;
        _particleSystem_Explode_Special.transform.position = PlayerController.Instance.transform.position;
    }

    public void DeadParticle()
    {
        SetPosParticle();
        if(_particleSystem != null) _particleSystem.Play();
    }

    public void DeadExplode(int type)
    {
        SetPosParticle();
        if(type == 0) if(_particleSystem_Explode != null) _particleSystem_Explode.Play();
        if(type == 1) if(_particleSystem_Explode_Special != null) _particleSystem_Explode_Special.Play();
        
        RemovePlayer();
    }

    public void RemovePlayer()
    {
        PlayerController.Instance.gameObject.SetActive(false);
    }

    public void ActivateLoseUI()
    {
        PlayerController.Instance.CoinsUI.text = "Coins gain: " + PlayerController.Instance.Coins;
        loseUI.SetTrigger("Pop");
    }

    [Button]
    public void PlayDeadEvent()
    {
        PlayerController.Instance.PlayDeadEvent();
    }
}
