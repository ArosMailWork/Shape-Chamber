using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public enum PlayerStates
{
    Default, Invincible, HealRevert
}



public class PlayerController : MonoBehaviour
{
    #region Settings

    [FoldoutGroup("Settings")] public Gamemode currentGamemode;
    [FoldoutGroup("Settings")] public bool haveDash;
    [FoldoutGroup("Settings")] public bool haveShield;
    [FoldoutGroup("Settings")] public bool havePlatform;
    [FoldoutGroup("Settings")] public bool haveSpiderRune;

    void CheckMode()
    {
        
        currentGamemode = PlayerStats.Instance.selectedGamemode;
        if (!PlayerStats.Instance.unlockFlappyMode && currentGamemode == Gamemode.Flappy ||
            !PlayerStats.Instance.unlockHardMode && currentGamemode == Gamemode.Platform ||
            !PlayerStats.Instance.unlockPogoMode && currentGamemode == Gamemode.Pogo)
        currentGamemode = Gamemode.Space;

            haveDash = PlayerStats.Instance.unlockDash && PlayerStats.Instance.toggleDash; 
        haveShield = PlayerStats.Instance.unlockShield && PlayerStats.Instance.toggleShield;
        havePlatform = PlayerStats.Instance.unlockFornite && PlayerStats.Instance.toggleFornite;
        haveSpiderRune = PlayerStats.Instance.unlockSpiderRune && PlayerStats.Instance.toggleSpiderRune;

        if(_shieldBar != null) _shieldBar.gameObject.SetActive(haveShield);
        if(PlatformUI != null) PlatformUI.gameObject.SetActive(havePlatform);
        WeaponHolder.Instance.allowShoot = true;
        
        PogoStick.SetActive(false);
        PogoJump = false;
        switch (currentGamemode)
        {
            case Gamemode.Space:
                UnilimitedJump = false;
                GravityMode = false;
                break;
            case Gamemode.Flappy:
                GravityMode = true;
                UnilimitedJump = true;
                break;
            case Gamemode.Platform:
                GravityMode = true;
                UnilimitedJump = false;
                break;
            case Gamemode.Pogo:
                GravityMode = true;
                extragravity *= 1.5f;
                PogoJump = true;
                PlatformDistance *= -1.5f;
                PogoStick.SetActive(true);
                break;
        }

        GhostPlatform.transform.localPosition = new Vector3(0, PlatformDistance, 0);
    }
    
    #endregion
    
    #region After Settings
    
    [FoldoutGroup("Stats")] [SerializeField] private PlayerStates _states;
    [FoldoutGroup("Stats")] public bool playerAlive = true;
    [FoldoutGroup("Stats/Base")] [ReadOnly, SerializeField] int currentHP;
    [FoldoutGroup("Stats/Base")] [SerializeField] int MaxHP = 3;
    [FoldoutGroup("Stats/Movement")] [SerializeField] private AnimationCurve AccelCurve;
    [FoldoutGroup("Stats/Movement")] [ReadOnly, SerializeField] float currentSpeed;
    [FoldoutGroup("Stats/Movement")] [ReadOnly, SerializeField] float currentMaxVel;
    [FoldoutGroup("Stats/Movement")] public bool PogoJump;
    [FoldoutGroup("Stats/Movement")] public float PogoJumpForce = 60;
    [FoldoutGroup("Stats/Movement")] public float jumpForce = 20f;
    [FoldoutGroup("Stats/Movement")] public float defaultSpeed;
    [FoldoutGroup("Stats/Movement")] public float maxVel;
    
    [FoldoutGroup("Stats/Dash")] public float DashMultiply;
    [FoldoutGroup("Stats/Dash")] public float DashTime = 0.15f;
    [FoldoutGroup("Stats/Dash")] public float DashCD;
    [FoldoutGroup("Stats/Dash")] public Color DefaultColor;
    [FoldoutGroup("Stats/Dash")] public Color CooldownColor;
    
    [FoldoutGroup("Stats/Shield")] public float currentShieldTime;
    [FoldoutGroup("Stats/Shield")] public float ShieldTimer = 5;
    [FoldoutGroup("Stats/Shield")] public float ShieldRegenScale = 1;
    [FoldoutGroup("Stats/Shield")] public float ShieldReduceScale = 3;
    [FoldoutGroup("Stats/Shield")] public float ShieldThreshold = 1;
    [FoldoutGroup("Stats/Shield")] public bool ShieldLock;
    
    [FoldoutGroup("Stats/Platform")] public float currentPlatformCD;
    [FoldoutGroup("Stats/Platform")] public float PlatformCD;
    [FoldoutGroup("Stats/Platform")] public float PlatformDistance = 1.4f;
    [FoldoutGroup("Stats/Platform")] public int PlatformStack;
    [FoldoutGroup("Stats/Platform")] public int maxPlatformStack = 5;
    [FoldoutGroup("Stats/Platform")] public int PlatformRecoverScale = 5;
    
    [FoldoutGroup("Physics")] public LayerMask GroundMask;
    [FoldoutGroup("Physics")] public float counterForce;
    [FoldoutGroup("Physics")] public float extragravity = 10f;
    [FoldoutGroup("Physics")] public float gravityTimeScale = 1f;
    [FoldoutGroup("Physics")] public bool isGrounded;
    [FoldoutGroup("Physics")] public bool isClimbingWall;

    [FoldoutGroup("Setup")] public bool FreezeMovement;
    [FoldoutGroup("Setup")] public bool allowDash = true;
    [FoldoutGroup("Setup")] public bool GravityMode;
    [FoldoutGroup("Setup")] public bool UnilimitedJump = true;
    [FoldoutGroup("Setup")] public bool ShieldMode;
    [FoldoutGroup("Setup")] public bool CreateBlockMode;
    [FoldoutGroup("Setup")] public bool HideSetting = true;
    [FoldoutGroup("Setup")] [SerializeField] float AngleOffset;
    [FoldoutGroup("Setup")] [SerializeField] float GroundCheckDistance = 0.4f;
    [FoldoutGroup("Setup")] [SerializeField] float SpiderGroundCheckDistance = 0.75f;
    [FoldoutGroup("Setup")] public TrailRenderer trail;
    [FoldoutGroup("Setup")] public GameObject SpawnPlatform;
    [FoldoutGroup("Setup")] [CanBeNull] public SpriteRenderer GhostPlatform;
    [FoldoutGroup("Setup")] [CanBeNull] public Animator ShieldAnimator;
    [FoldoutGroup("Setup")] [CanBeNull] public Transform BulletHolder;
    [FoldoutGroup("Setup")] [CanBeNull] public HealthBar _healthBar;
    [FoldoutGroup("Setup")] public GameObject PogoStick;
    [FoldoutGroup("Setup")] public Animator DeadPlayerAnimator;
    [FoldoutGroup("Setup")] public PolygonCollider2D  PlayerCollider;
    [FoldoutGroup("Setup/UI")] public TextMeshProUGUI CoinsUI;
    [FoldoutGroup("Setup/UI")] public PauseMenu SummaryUI;
    [FoldoutGroup("Setup/UI")] [SerializeField] private ShieldBar _shieldBar;
    [FoldoutGroup("Setup/UI")] [SerializeField] private SpriteRenderer playerSprite;
    [FoldoutGroup("Setup/UI")] [SerializeField] private TextMeshProUGUI PlatformAmountUI;
    [FoldoutGroup("Setup/UI")] [SerializeField] private Animator CoinsUIAnim;
    [FoldoutGroup("Setup/UI")] [SerializeField] private GameObject PlatformUI;
    [FoldoutGroup("Setup/UI")] [SerializeField] private ShieldBar _PlatformBar;
    [FoldoutGroup("Setup/UI")] [SerializeField] private SurviveTimer surviveTimer;
    [FoldoutGroup("Setup/UI")] [SerializeField] private GameObject InvincibleVisualize;
    [FoldoutGroup("Setup/UI")] [SerializeField] private GameObject HealthVisualize;
    [FoldoutGroup("Setup/UI")] [SerializeField] private FadeEffect BuffVisualize;
    [FoldoutGroup("Setup/SFX")] public AudioSource SoundPlayer;
    [FoldoutGroup("Setup/SFX")] public AudioClip hitClip;
    [FoldoutGroup("Setup/SFX")] public AudioClip BuffClip;

    [FoldoutGroup("Debug")] [ReadOnly] public int Coins;
    [FoldoutGroup("Debug")] [ReadOnly] public Vector2 InputVec;
    [FoldoutGroup("Debug")] [SerializeField, ReadOnly] private float gravityvalue;
    [FoldoutGroup("Debug")] [SerializeField, ReadOnly] private float playerVelocity;
    [FoldoutGroup("Debug")] [SerializeField, ReadOnly] private float accelTimer;
    [FoldoutGroup("Debug")] [SerializeField, ReadOnly] private float acceleration;
    [FoldoutGroup("Debug")] [SerializeField, ReadOnly] private float dashTimer;
    [FoldoutGroup("Debug")] [ReadOnly] public bool Dashing;
    [FoldoutGroup("Debug")] [SerializeField, ReadOnly] private bool Shielding;

    private Rigidbody2D rb;
    private Vector2 MoveVector;
    static public PlayerController Instance;
    
    #endregion
    
    private void Awake()
    {
        currentHP = MaxHP;
        rb = GetComponent<Rigidbody2D>();
        PlayerCollider = GetComponent<PolygonCollider2D>();
        trail = GetComponent<TrailRenderer>();
        playerSprite = GetComponent<SpriteRenderer>();
        _healthBar = GetComponentInChildren<HealthBar>();
        if (_healthBar == null) _healthBar = GetComponentInParent<HealthBar>();
        ToggleTrail();
        ResetSpeed();
        
        if (Instance != null && Instance != this) Destroy(this); 
        else Instance = this; 
    }
    private void Start()
    {
        CheckMode();
        rb.isKinematic = false;
        GhostPlatform.enabled = false;
        PlatformStack = maxPlatformStack;
        playerSprite.color = DefaultColor;
        playerAlive = true;
        CoinsUIAnim.SetBool("Hide", true);
        Invoke(nameof(HideHealth), 3f);
    }
    private void FixedUpdate()
    {
        DashTimerUpdate();

        ShieldTimeUpdate();
        PlatformTimeUpdate();

        GroundCheck();
        PointerLook();
        Movement(InputVec);
        ExtraGravity();
    }

    #region Look and Input

    void PointerLook()
    {
        var dir = Input.mousePosition - Camera.main.WorldToScreenPoint(transform.position);
        var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + AngleOffset;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
    
    public void MoveInput(InputAction.CallbackContext ctx)
    {
        if(!playerAlive) return;
        InputVec = ctx.ReadValue<Vector2>();
        if(InputVec.y > 0) Jump();
    }
    public void DashInput(InputAction.CallbackContext ctx)
    {
        if(!playerAlive) return;
        if(ctx.performed) Dash();
    }
    public void JumpInput(InputAction.CallbackContext ctx)
    {
        if(ctx.performed) Jump();
    }
    
    public void SwapSubWeapon(InputAction.CallbackContext ctx)
    {
        if(!playerAlive) return;
        if (ctx.performed && havePlatform && haveShield) ShieldMode = !ShieldMode;
    }
    
    public void SubWeaponUse(InputAction.CallbackContext ctx)
    {
        if(!playerAlive) return;
        if (ShieldMode && haveShield)
        {
            if(ctx.performed) OpenShield();
            else if (ctx.canceled) CloseShield();
            return;
        }
        else if (CreateBlockMode && havePlatform)
        {
            if(ctx.performed) ShowPlatform();
            else if(ctx.canceled) CreatePlatform();
        }
    }


    #endregion

    #region Movement

    void GroundCheck()
    {
        if (haveSpiderRune)
        {
            isGrounded = (Physics2D.Raycast(transform.position, Vector2.down, GroundCheckDistance, GroundMask));
            isClimbingWall = (Physics2D.Raycast(transform.position, -transform.up, SpiderGroundCheckDistance, GroundMask));
            Debug.DrawRay(transform.position, Vector2.down * GroundCheckDistance, Color.red);
            Debug.DrawRay(transform.position, -transform.up * SpiderGroundCheckDistance, Color.red);
        }
        else
        {
            isGrounded = (Physics2D.Raycast(transform.position, Vector2.down, GroundCheckDistance, GroundMask));
            Debug.DrawRay(transform.position, Vector2.down * GroundCheckDistance, Color.red);
        }
        
    }

    public void ResetAccel()
    {
        accelTimer = 0;
    }
    void Movement(Vector2 input)
    {
        if (GravityMode)
        {
            PlatformMovement();
            return;
        }
        
        LimitSpeed();
        if (InputVec == Vector2.zero)
        {
            CounterMovement();
            ResetAccel();
            return;
        }
        if(FreezeMovement) return;

        // Calculate the acceleration based on the animation curve and time
        if(InputVec != Vector2.zero) accelTimer += Time.deltaTime;
        acceleration = AccelCurve.Evaluate(accelTimer);
        
        MoveVector = InputVec.normalized * (currentSpeed * acceleration);

        rb.AddForce(MoveVector);
    }

    void PlatformMovement()
    {
        LimitSpeed();
        if (InputVec == Vector2.zero)
        {
            CounterMovement();
            ResetAccel();
            return;
        }
        
        // Calculate the acceleration based on the animation curve and time
        if(InputVec != Vector2.zero) accelTimer += Time.deltaTime;
        acceleration = AccelCurve.Evaluate(accelTimer);
        
        MoveVector = InputVec.normalized * (currentSpeed * acceleration);
        MoveVector.y = 0;
        
        rb.AddForce(MoveVector);
    }

    void Jump()
    {
        if(!GravityMode || PogoJump) return;
        if (UnilimitedJump || !UnilimitedJump && (isGrounded || isClimbingWall)) ApplyJump();
    }

    public void ApplyJump()
    {
        if(!playerAlive) return;
        Vector2 JumpVector;
        if (isClimbingWall) 
        {
            Vector2 WallJumpVec = ((Vector2)transform.up + Vector2.up).normalized;
            JumpVector = WallJumpVec * jumpForce;
            if(isGrounded) JumpVector = Vector2.up * jumpForce;
        }
        if (PogoJump)
        {
            Vector2 PogoJumpVec = transform.up.normalized;
            JumpVector = PogoJumpVec * PogoJumpForce;
        }
        else JumpVector = Vector2.up * jumpForce;
        
        rb.AddForce(JumpVector, ForceMode2D.Impulse);
        if (PogoJump) Knockback(JumpVector.normalized, 10f);
    }

    void CounterMovement()
    {
        if(playerVelocity >= 0) rb.AddForce(-rb.velocity * counterForce);
    }
    
    public void Dash()
    {
        if(!haveDash) return;
        if(dashTimer > 0 || InputVec == Vector2.zero || !allowDash) return;
        dashTimer = DashCD;

        Dashing = true;
        ToggleTrail(true);
        SpeedBoost(DashMultiply);
        rb.velocity = Vector2.zero;
        //rb.AddForce(MoveVector.normalized * currentSpeed * 30f, ForceMode2D.Impulse);
        rb.velocity = InputVec.normalized * currentSpeed * 1000f;
        
        Invoke(nameof(ResetSpeed), DashTime);
    }

    void DashTimerUpdate()
    {
        if (haveDash)
        {
            if (dashTimer >= 0)
            {
                dashTimer -= Time.fixedDeltaTime;
                Mathf.Clamp(dashTimer, 0, DashCD);
            
                // Calculate t value for lerping between DefaultColor and CooldownColor
                float t = Mathf.InverseLerp(0f, DashCD, dashTimer);
                playerSprite.color = Color.Lerp(DefaultColor, CooldownColor, t);
            }
            else playerSprite.color = DefaultColor;
        }

        playerVelocity = rb.velocity.magnitude;
    }
    
    void OpenShield()
    {
        if (ShieldLock) return;

        addShieldTimer(-0.175f);
        ShieldAnimator.SetBool("Toggle", true);
        Shielding = true;
    }
    void CloseShield()
    {
        ShieldAnimator.SetBool("Toggle", false);
        Shielding = false;
    }
    void ShieldTimeUpdate()
    {
        if (_shieldBar != null) _shieldBar.UpdateShield(currentShieldTime, ShieldTimer);
        
        if (!Shielding) currentShieldTime += Time.fixedDeltaTime * ShieldRegenScale;
        else currentShieldTime -= Time.fixedDeltaTime * ShieldReduceScale;
        
        currentShieldTime = Mathf.Clamp(currentShieldTime, 0f, ShieldTimer);
        
        if (Shielding && !ShieldLock && currentShieldTime <= 0)
        {
            ShieldLock = true;
            CloseShield();
        }

        if (ShieldLock && currentShieldTime >= ShieldThreshold) ShieldLock = false;
    }
    public void addShieldTimer(float adjustShieldValue)
    {
        if (_states == PlayerStates.HealRevert) adjustShieldValue = Mathf.Abs(adjustShieldValue);
        
        currentShieldTime += adjustShieldValue;
        currentShieldTime = Mathf.Clamp(currentShieldTime, 0f, ShieldTimer);
    }

    void PlatformTimeUpdate()
    {
        if (PlatformStack >= maxPlatformStack)
        {
            currentPlatformCD = PlatformCD;
            _PlatformBar.UpdateShield(PlatformCD, PlatformCD);
            return;
        }
        else
        {
            _PlatformBar.UpdateShield(currentPlatformCD, PlatformCD);
            if (currentPlatformCD >= 0) currentPlatformCD -= Time.fixedDeltaTime * PlatformRecoverScale;
            else
            {
                currentPlatformCD = PlatformCD;
                PlatformStack++;
                if(PlatformAmountUI != null)
                PlatformAmountUI.text = PlatformStack.ToString();
            }
        }
    }
    void ShowPlatform()
    {
        if(PlatformStack <= 0) return;
        GhostPlatform.enabled = true;
    }
    void CreatePlatform()
    {
        GhostPlatform.enabled = false;
        if(PlatformStack <= 0) return;
        Instantiate(SpawnPlatform, GhostPlatform.transform.position, GhostPlatform.transform.rotation);
        PlatformStack--;
        PlatformAmountUI.text = PlatformStack.ToString();
    }

    void ExtraGravity()
    {
        //Extra Gravity
        if(!GravityMode) return;
        if (!isGrounded && !Dashing && rb.velocity.y < 0 && !PogoJump) gravityvalue += Time.fixedDeltaTime * gravityTimeScale;
        else gravityvalue = 1;

        rb.AddForce(Vector2.down * (extragravity * gravityvalue));
    }

    #endregion
    
    #region Modify Stats

    void ToggleTrail(bool toggle = false)
    {
        trail.emitting = toggle;
    }
    
    void LimitSpeed()
    {
        rb.velocity = Vector2.ClampMagnitude(rb.velocity, currentMaxVel);
    }
    public void SpeedBoost(float speed = 1)
    {
        currentSpeed = defaultSpeed * speed;
        currentMaxVel = maxVel * speed;
    }
    public async UniTaskVoid ResetSpeed()
    {
        Dashing = false;
        SpeedBoost(1);

        await UniTask.Delay(TimeSpan.FromSeconds(0.2f));
        ToggleTrail();
    }
    public void DealDamage(int damage)
    {
        if (!playerAlive) return;
        //add Screen Shake
        CamShake.Instance.AddTrauma(0.3f, false, 0);
        
        if(_states == PlayerStates.Invincible) return;
        if (_states == PlayerStates.HealRevert)
        {
            Heal(damage);
            return;
        }
        currentHP -= damage;
        
        SoundPlayer.PlayOneShot(hitClip);
        _healthBar.UpdateHP(currentHP, MaxHP);
        Invoke(nameof(HideHealth), 5f);
        
        if(currentHP <= 0) PlayerDead();
    }

    void HideHealth()
    {
        if(HideSetting) _healthBar.toggleShow = false;
    }

    public void Knockback(Vector2 hitVel, float Power = 1)
    {
        //Debug.Log("here");
        rb.AddForce(hitVel.normalized * Power * 100);
    }

    public async UniTaskVoid Buff(float time, PlayerStates buff)
    {
        _states = buff;
        BuffVisualize.AlphaLerp(1, 0.15f);
        Debug.Log("buff: " + buff.ToString() + " for " + time);

        switch (buff)
        {
            case PlayerStates.Invincible:
                InvincibleVisualize.SetActive(true);
                HealthVisualize.SetActive(false);
                break;
            case PlayerStates.HealRevert:
                HealthVisualize.SetActive(true);
                InvincibleVisualize.SetActive(false);
                break;
        }
        
        await UniTask.Delay(TimeSpan.FromSeconds(time));
        Debug.Log("no more buff, sad");
        TurnOffBuffEffect().Forget();
    }

    public async UniTaskVoid TurnOffBuffEffect()
    {
        _states = PlayerStates.Default;
        BuffVisualize.AlphaLerp(0, 0.2f);
        
        await UniTask.Delay(TimeSpan.FromSeconds(0.2f));
        InvincibleVisualize.SetActive(false);
        HealthVisualize.SetActive(false);
    }
    
    public void Heal(int recover)
    {
        currentHP += recover;
        if (currentHP > MaxHP) currentHP = MaxHP;
        
        _healthBar.UpdateHP(currentHP, MaxHP);
        Invoke(nameof(HideHealth), 3f);
    }
    public void AdjustMaxHP(int extend)
    {
        MaxHP += extend;
        if (MaxHP <= 0) MaxHP = 1;
        if (currentHP > MaxHP) currentHP = MaxHP;
    }

    void PlayerDead()
    {
        Debug.Log("Ded");
        PlayDeadEvent();
        
        PlayerStats.Instance.ModifyCoins(Coins);
        PlayerStats.Instance.SaveData();
        Coins = 0;
    }

    public async UniTaskVoid UpdateCoins()
    {
        //Player CoinsUI Anim
        CoinsUI.text = "Coins: " + Coins;
        if (CoinsUIAnim.GetBool("Hide"))
            CoinsUIAnim.SetBool("Hide", false);

        Invoke("HideCoinUI", 2f);
    }

    void HideCoinUI()
    {
        CoinsUIAnim.SetBool("Hide", true);
    }

    public void PlayNotifSFX()
    {
        SoundPlayer.PlayOneShot(BuffClip);
    }

    public void PlayDeadEvent()
    {
        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.allowSpawn = false;
            EnemySpawner.Instance.FreezeAll();
        }
        if(BulletManager.Instance != null)
            BulletManager.Instance.Freeze();
        
            
        //prepare for anim
        GravityMode = false;
        FreezeMovement = true;
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        PlayerCollider.enabled = false;
        playerAlive = false;
        surviveTimer.StopTime();
        HideHealth();
        WeaponHolder.Instance.allowShoot = false;
        DeadPlayerAnimator.SetTrigger("Dead");
        SummaryUI.SetStats(Coins);
        
        //play fly and death anim here
        
        
    }

    #endregion

}
