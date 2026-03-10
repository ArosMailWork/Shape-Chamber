using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class Pistol : MonoBehaviour, IWeapon
{
    [SerializeField] private Bullet bulletPrefab;

    [FoldoutGroup("Bullet Stats")]
    public int BounceTime = 10;
    [FoldoutGroup("Bullet Stats")]
    public float StartSize = 10;
    [FoldoutGroup("Bullet Stats")]
    public float BounceSpeedBoost = 0.2f;
    [FoldoutGroup("Bullet Stats")]
    public float StartSpeed = 1f;
    [FoldoutGroup("Bullet Stats")]
    public float SpeedScale = 1f;
    [FoldoutGroup("Bullet Stats")]
    public int Damage = 1;
    [FoldoutGroup("Bullet Stats")]
    public float Knockback = 100;

    private Transform player;
    
    private void Start()
    {
        WeaponHolder.Instance._weapon = this;
        player = PlayerController.Instance.transform;
        SetStats();
    }
    
    void SetStats()
    {
        bulletPrefab.BounceTime = BounceTime;
        bulletPrefab.StartSize = StartSize;
        bulletPrefab.BounceSpeedBoost = BounceSpeedBoost;
        bulletPrefab.StartSpeed = StartSpeed;
        bulletPrefab.SpeedScale = SpeedScale;
        bulletPrefab.Damage = Damage;
        bulletPrefab.Knockback = Knockback;
    }

    public void Fire(Vector2 ShootDir)
    {
        if (Physics2D.Raycast(transform.position, ShootDir, ShootDir.magnitude, bulletPrefab.BounceLayers))
        {
            bulletPrefab.currentVel = -ShootDir.normalized * StartSpeed;
            Instantiate(bulletPrefab, WeaponHolder.Instance.firePointBack.position, Quaternion.Euler(transform.forward));
            return;
        }
        
        bulletPrefab.currentVel = ShootDir.normalized * StartSpeed;
        Instantiate(bulletPrefab, WeaponHolder.Instance.firePoint.position, Quaternion.Euler(transform.forward), PlayerController.Instance.BulletHolder);
    }

    private void OnValidate()
    {
        SetStats();
    }
}
