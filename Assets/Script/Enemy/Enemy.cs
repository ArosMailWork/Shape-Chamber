using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public enum EnemyType
{
    Default, Split, Bounce, SplitBounce, Explode, 
}
public class Enemy : MonoBehaviour
{
    public EnemyType type;

    public bool AllowMove = true;
    [FoldoutGroup("Base Stats")]
    [Range(1,100)] public int HP = 1;
    [FoldoutGroup("Base Stats")]
    public float speed = 1;
    [FoldoutGroup("Base Stats")]
    public int SplitNumb;
    [FoldoutGroup("Base Stats")]
    public float buffTime = 5;
    
    [FoldoutGroup("Base Stats/Damage")]
    public float ShieldDamage = 0.5f;
    [FoldoutGroup("Base Stats/Damage")]
    public float ShieldKnockback = 3f;
    [FoldoutGroup("Coins")]
    [Range(0, 1)] public float CoinDropPercent = 0.9f;
    [FoldoutGroup("Coins")]
    public int CoinDropMin = 1;
    public int CoinDropMax = 5;
    
    [FoldoutGroup("Setup")]
    public float AngleOffset = -90;
    [FoldoutGroup("Setup")]
    [CanBeNull] public EnemySpawner SpawnerSource;
    [FoldoutGroup("Setup")]
    [CanBeNull] public HealthBar _healthBar;

    private Transform playerTarget;
    public Rigidbody2D rb;
    private int maxHP;
    
    public void FreezeEnemy()
    {
        // Freeze all enemies
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;
        AllowMove = false;
    }
    
    public void Split(Bullet bulletHit, Vector2 hitVel)
    {
        // Calculate the angle between each bullet
        float angleStep = 90 / (SplitNumb - 1);
        float angle;
        Debug.DrawRay(transform.position, hitVel.normalized * 0.3f, Color.black, 5f);
        // Loop through the number of bullets to spawn
        for (int i = 0; i < SplitNumb; i++)
        {
            Vector2 direction = Vector2.zero;
            // Calculate the angle for the current bullet
            angle = i * angleStep - 45;
            // Calculate the direction vector for the current bullet
            if (type == EnemyType.Split)
            {
                if(Physics2D.Raycast(transform.position, hitVel.normalized * 0.3f, LayerMask.GetMask("Wall")))
                    direction = Quaternion.AngleAxis(angle, -transform.forward) * -hitVel;
                else direction = Quaternion.AngleAxis(angle, transform.forward) * -hitVel;
                
                Debug.DrawRay(transform.position, hitVel, Color.white, 5f);
                Debug.DrawRay(transform.position, -direction.normalized * 3f, Color.magenta, 5f);
            }
            if (type == EnemyType.SplitBounce)
            {
                if(Physics2D.Raycast(transform.position, hitVel.normalized * 0.3f, LayerMask.GetMask("Wall")))
                    direction = Quaternion.AngleAxis(angle, -transform.forward) * -hitVel;
                else direction = Quaternion.AngleAxis(angle, transform.forward) * -hitVel;
                
                Debug.DrawRay(transform.position, hitVel, Color.white, 5f);
                Debug.DrawRay(transform.position, direction.normalized * 3f, Color.magenta, 5f);
            }
            
            // Set the velocity of the new bullet
            if (type == EnemyType.Split || type == EnemyType.SplitBounce)
            {
                // Clone the bulletHit object
                GameObject newBullet = Instantiate(bulletHit.gameObject, transform.position, Quaternion.identity);
                Bullet BScript = newBullet.GetComponent<Bullet>();
                BScript.SetStats(bulletHit);
                BScript.enabled = true;
                
                if (direction == Vector2.zero) direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1, 1));
                BScript.currentVel = direction.normalized * BScript.StartSpeed;
            }
        }
        
        bulletHit.Destruction();
    }
    public void Destruction()
    {
        //add the explosion event on ded here
        
        float coinDropPercent = Random.Range(0f, 1f);
        int Multiply = 1;
        if (coinDropPercent <= CoinDropPercent)
        {
            switch (PlayerController.Instance.currentGamemode)
            {
                case Gamemode.Flappy:
                    Multiply = 2;
                    break;
                case Gamemode.Platform:
                    Multiply = 3;
                    break;
                case Gamemode.Pogo:
                    Multiply = 5;
                    break;
            }

            int CoinDrop = Random.Range(CoinDropMin, CoinDropMax) * Multiply;
            
            Debug.Log("Coin Added: " + CoinDrop);

            PlayerController.Instance.Coins += CoinDrop;
            PlayerController.Instance.UpdateCoins();
        }

        SpawnerSource.adjustEnemyCounter(this, -1);
        Destroy(this.gameObject);
    }
    public void DealDamage(int damage)
    {
        HP -= damage;
        if (_healthBar != null)
        {
            //Debug.Log(HP);
            _healthBar.UpdateHP(HP, maxHP);
        }
        
        if(HP <= 0) Destruction();
    }
    public void Knockback(Vector2 hitVel, float Power = 1)
    {
        //Debug.Log("here");
        rb.AddForce(hitVel.normalized * Power * 100);
    }
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _healthBar = GetComponentInChildren<HealthBar>();
    }

    private void Start()
    {
        playerTarget = PlayerController.Instance.transform;
        maxHP = HP;
        if (maxHP <= 1) _healthBar.gameObject.SetActive(false);
    }

    private void FixedUpdate()
    {
        if (!AllowMove)
        {
            rb.velocity = Vector2.zero;
            return;
        }
        
        Vector2 MoveVel = (playerTarget.position - transform.position).normalized;
        
        //Look
        float angle = Mathf.Atan2(MoveVel.y, MoveVel.x) * Mathf.Rad2Deg + AngleOffset;
        rb.rotation = angle;
        
        rb.velocity = MoveVel * speed;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Shield") || other.collider.CompareTag("PogoStick"))
        {
            Vector2 currentVel = other.collider.transform.position - transform.position;
            //Debug.Log("Shield hit");
            if(other.collider.CompareTag("Shield")) PlayerController.Instance.addShieldTimer(-ShieldDamage);
            PlayerController.Instance.Knockback(currentVel, ShieldKnockback);
            Destruction();
            return;
        }
        if (other.gameObject.CompareTag("Player"))
        {
            if (type == EnemyType.Explode && PlayerController.Instance.Dashing)
            {
                //Random buff
                PlayerStates gachaBuff = RandomEnumValue.GetRandomEnumValue();
                
                SpawnerSource.BuffShow(gachaBuff);
                PlayerController.Instance.Buff(buffTime, gachaBuff);
            }
            else if(type == EnemyType.Explode)
                PlayerController.Instance.DealDamage(2);
            else
                PlayerController.Instance.DealDamage(1);
            
            Destruction();
        }
    }
    
    public class RandomEnumValue
    {
        public static PlayerStates GetRandomEnumValue()
        {
            PlayerStates[] states = (PlayerStates[])Enum.GetValues(typeof(PlayerStates));
            var value = Random.Range(1, states.Length);
            return states[value];
        }
    }
}
