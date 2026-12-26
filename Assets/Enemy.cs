using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : ArenaActor
{
    [Header("Enemy Identity & Stats")]
    [SerializeField] protected string enemyName = "Enemy";
    [SerializeField] protected int lv = 1;
    [SerializeField] protected int baseAt = 10;
    [SerializeField] protected int weaponAt = 0;
    [SerializeField] protected int baseDf = 5;
    [SerializeField] protected int armorDf = 0;
    [SerializeField] protected int maxHp = 56;

    [Header("Movement")]
    [SerializeField] protected float moveSpeed = 2.4f;
    [SerializeField] protected float stopDistance = 0.5f;
    [SerializeField] protected float walkStepInterval = 0.2f;

    [Header("Visuals")]
    [SerializeField] protected SpriteRenderer enemyRenderer;

    public string EnemyName => enemyName;
    public int Lv => lv;
    public int TotalAt => baseAt + weaponAt;
    public int TotalDf => baseDf + armorDf;
    public int CurrentHp { get; protected set; }
    public int MaxHp => maxHp;
    public float HpNormalized => maxHp > 0 ? Mathf.Clamp01((float)CurrentHp / maxHp) : 0f;
    public SpriteRenderer Renderer => enemyRenderer;

    protected string facing = "left";
    protected bool isMoving;
    protected float walkAnimTimer;
    protected int walkFrameIndex;
    private Vector3 initialScale;

    protected virtual void Awake()
    {
        initialScale = transform.localScale;

        if (enemyRenderer == null)
        {
            enemyRenderer = GetComponent<SpriteRenderer>();
        }
        CurrentHp = maxHp;
    }

    protected virtual void Start()
    {
        ResetEnemyState();
    }

    public virtual void ResetEnemyState()
    {
        CurrentHp = maxHp;
        facing = "left";
        isMoving = false;
        walkAnimTimer = 0f;
        walkFrameIndex = 0;

        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;
        ApplyIdleVisual();
    }

    protected virtual void Update()
    {
        if (CurrentHp <= 0)
        {
            isMoving = false;
            transform.rotation = Quaternion.identity;
            ApplyDeadVisual();
            return;
        }

        Transform target = ResolveTargetTransform();
        if (target == null)
        {
            isMoving = false;
            ClampToArena();
            ApplyIdleVisual();
            return;
        }

        Vector2 toTarget = target.position - transform.position;
        float dist = toTarget.magnitude;
        float speedMult = GetSpeedMultiplier();
        float cdMult = GetCooldownMultiplier();

        UpdateFacing(toTarget, dist);
        UpdateMovement(toTarget, dist, speedMult);
        UpdateCombat(target, toTarget, dist, cdMult);
    }

    protected virtual Transform ResolveTargetTransform()
    {
        if (BattleManager.Instance != null && BattleManager.Instance.frisk != null)
        {
            return BattleManager.Instance.frisk.transform;
        }

        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            return player.transform;
        }

        FriskController frisk = FindFirstObjectByType<FriskController>();
        return frisk != null ? frisk.transform : null;
    }

    protected virtual float GetSpeedMultiplier() => 1f;
    protected virtual float GetCooldownMultiplier() => 1f;

    protected virtual void UpdateFacing(Vector2 delta, float dist)
    {
        if (dist > 0.001f)
        {
            if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
            {
                facing = delta.x < 0f ? "left" : "right";
            }
            else
            {
                facing = delta.y > 0f ? "up" : "down";
            }
        }
    }

    protected virtual void UpdateMovement(Vector2 delta, float dist, float speedMult)
    {
        transform.rotation = Quaternion.identity;

        if (dist > stopDistance && dist > 0.001f)
        {
            isMoving = true;
            Vector2 dir = delta / dist;
            MoveAndClamp(dir * (moveSpeed * speedMult * Time.deltaTime));

            walkAnimTimer += Time.deltaTime;
            if (walkAnimTimer >= walkStepInterval)
            {
                walkAnimTimer = 0f;
                walkFrameIndex = (walkFrameIndex + 1) % 2;
            }
            ApplyWalkVisual();
        }
        else
        {
            isMoving = false;
            walkAnimTimer = 0f;
            walkFrameIndex = 0;
            ClampToArena();
            ApplyIdleVisual();
        }
    }

    protected abstract void UpdateCombat(Transform target, Vector2 delta, float dist, float cdMult);
    protected abstract void ApplyWalkVisual();
    protected abstract void ApplyIdleVisual();

    protected virtual void ApplyDeadVisual()
    {
        ApplyIdleVisual();
    }

    public virtual void TakeDamage(int amount)
    {
        CurrentHp = Mathf.Max(0, CurrentHp - Mathf.Max(0, amount));
    }
}