using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponHolder : MonoBehaviour
{
    public IWeapon _weapon;
    static public WeaponHolder Instance;

    public bool allowShoot = true;
    public Transform firePoint;
    public Transform firePointBack;
    private Vector2 Dir;

    private void Awake()
    {
        Instance = this;
    }

    public void SetWeapon(IWeapon gun)
    {
        _weapon = gun;
    }

    public void Shoot(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && allowShoot) ShootBullet();
    }

    void ShootBullet()
    {
        Dir = firePoint.position - transform.position;
        _weapon.Fire(Dir);
    }
}
