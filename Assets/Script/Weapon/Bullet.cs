using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public LayerMask BounceLayers;
    
    [FoldoutGroup("Bullet Stats")]
    public int BounceTime = 10;
    [FoldoutGroup("Bullet Stats")]
    public float StartSize = 10;
    [FoldoutGroup("Bullet Stats")]
    public float BounceSpeedBoost = 0.2f;
    [FoldoutGroup("Bullet Stats")]
    public float StartSpeed = 0.2f;
    [FoldoutGroup("Bullet Stats")]
    public float SpeedScale = 1f;
    [FoldoutGroup("Bullet Stats")]
    public int Damage = 1;
    [FoldoutGroup("Bullet Stats")]
    public float Knockback = 1;

    public Vector2 currentVel;

    [SerializeField, ReadOnly] float SizePerBounce;
    public Rigidbody2D bulletRB;

    private void Awake()
    {
        bulletRB = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        this.transform.localScale = new Vector3(StartSize, StartSize, StartSize);
        SizePerBounce = (StartSize * 0.8f) / (BounceTime + 1);
        
        Launch();
    }
    
    public void SetStats(Bullet inputBullet)
    {
        BounceTime = inputBullet.BounceTime;
        StartSize = inputBullet.StartSize;
        BounceSpeedBoost = inputBullet.BounceSpeedBoost;
        StartSpeed = inputBullet.StartSpeed;
        SpeedScale = inputBullet.SpeedScale;
        Damage = inputBullet.Damage;
    }

    public void SetShootDir(Vector2 LaunchDir, Vector2 startPos)
    {
        //Debug.DrawRay(startPos, LaunchDir.normalized * 5f, Color.yellow, 5f);
        currentVel = LaunchDir.normalized * StartSpeed;
    }

    void Launch()
    {
        bulletRB.velocity = currentVel;
    }

    public void FreezeBullet()
    {
        bulletRB.velocity = Vector2.zero;
    }

    public void ReduceSize()
    {
        BounceTime--;
        //Debug.Log(new Vector2(transform.localScale.x - SizePerBounce, transform.localScale.y - SizePerBounce));
        transform.localScale -= new Vector3(SizePerBounce, SizePerBounce, SizePerBounce);

        if(BounceTime <= 0) Destruction();
    }

    public void Destruction()
    {
        Destroy(this.gameObject);
        
        //play particle and event here
    }
    
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Shield") || other.collider.CompareTag("PogoStick"))
        {
            //Debug.Log("Shield hit");
            PlayerController.Instance.Knockback(currentVel, Knockback);
            Destruction();
            return;
        }
        if (other.collider.CompareTag("Player"))
        {
            PlayerController.Instance.DealDamage(Damage);
            PlayerController.Instance.Knockback(currentVel, Knockback);
            Destruction();
        }
        
        // Check if the object has the tag "Enemy"
        if (other.gameObject.CompareTag("Enemy"))
        {
            // Get the Enemy component of the object
            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            if(enemy.type == EnemyType.Split || enemy.type == EnemyType.SplitBounce) 
                enemy.Split(this, bulletRB.velocity);
            
            enemy.DealDamage(Damage);
            enemy.Knockback(currentVel, Knockback);
        }
        
        // Calculate the normal vector of the collision surface
        Vector2 normal = other.contacts[0].normal;
        // Calculate the reflection vector
        Vector2 reflectedVelocity = Vector2.Reflect(currentVel, normal);
        
        //Debug.Log("Bounce");
        //Debug.DrawRay(transform.position, reflectedVelocity * 4, Color.white, 4f);
        // Apply the reflected velocity to the bullet
        currentVel = reflectedVelocity * (1 + BounceSpeedBoost);
        Launch();
        
        ReduceSize();
    }

}
