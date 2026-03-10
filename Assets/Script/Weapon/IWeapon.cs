using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWeapon
{
    void Initialize() {}

    void Fire(Vector2 shootDir){}
}
