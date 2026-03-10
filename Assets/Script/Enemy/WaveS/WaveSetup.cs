using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Wave", menuName = "GameManager/Wave", order = 1)]
public class WaveSetup : ScriptableObject
{
    public int ID;
    public float SpawnRate;
    public EnemyAmount_Type Default;
    public EnemyAmount_Type Bounce;
    public EnemyAmount_Type Split;
    public EnemyAmount_Type SplitBounce;
    public EnemyAmount_Type Explode;
}

[Serializable]
public struct EnemyAmount_Type
{
    [Range(0,50)] public int AmountMin;
    [Range(0,50)] public int AmountMax;
}
