using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaController : Enemy
{
    [Header("Chara Sprites")]
    [SerializeField] private Sprite charaFront;
    [SerializeField] private Sprite charaFrontWalk1;
    [SerializeField] private Sprite charaFrontWalk2;
    [SerializeField] private Sprite charaBack;
    [SerializeField] private Sprite charaBackWalk1;
    [SerializeField] private Sprite charaBackWalk2;
    [SerializeField] private Sprite charaLeft;
    [SerializeField] private Sprite charaLeftWalk;
    [SerializeField] private Sprite charaRight;
    [SerializeField] private Sprite charaRightWalk;
    [SerializeField] private Sprite charaLungeLeft;
    [SerializeField] private Sprite charaLungeRight;
    [SerializeField] private Sprite charaLungeUp;
    [SerializeField] private Sprite charaLungeDown;

    [Header("Chara Diving Lunge")]
    [SerializeField] private float lungeMinDistance = 2.0f;
    [SerializeField] private float lungeMaxDistance = 7.5f;
    [SerializeField] private float lungeSpeed = 8.5f;
    [SerializeField] private float lungeDuration = 0.25f;
    [SerializeField] private float lungeArcHeight = 0.4f;
    [SerializeField] private float lungeTiltAngle = 20f;
    [SerializeField] private float lungeCooldownMin = 2.0f;
    [SerializeField] private float lungeCooldownMax = 3.2f;
    [SerializeField] private float lungeDamageMultiplier = 1.15f;

    [Header("Chara Enrage & Attacks")]
    [SerializeField] private bool forgivingMode = false;
    [SerializeField] private SpriteRenderer charaSlashRenderer;
    [SerializeField] private Sprite charaSlashLeftSprite;
    [SerializeField] private Sprite charaSlashRightSprite;
    [SerializeField] private float slashOffset = 0.55f;
    [SerializeField] private float slashDuration = 0.2f;
    [SerializeField] private float slashTriggerDistance = 3.2f;
    [SerializeField] private float slashCooldownMin = 0.8f;
    [SerializeField] private float slashCooldownMax = 1.35f;

    [SerializeField] private SpriteRenderer charaRangedRenderer;
    [SerializeField] private Sprite rangedSlashLeftSprite;
    [SerializeField] private Sprite rangedSlashRightSprite;
    [SerializeField] private float rangedSpeed = 9.5f;
    [SerializeField] private float rangedMinDistance = 2.8f;
    [SerializeField] private float rangedCooldownMin = 1.5f;
    [SerializeField] private float rangedCooldownMax = 2.35f;

    private bool isLunging;
    private float lungeTimer;
    private float lungeCooldown;
    private Vector2 lungeVelocity;
    private bool lungeHitApplied;
    private float lastVisualArcY;

    private float slashTimer;
    private float slashCooldown;
    private bool slashHitApplied;

    private bool rangedActive;
    private float rangedCooldown;
    private bool rangedHitApplied;
    private Vector2 rangedVelocity;
    private Vector3 initialScale;

    protected override void Awake()
    {
        initialScale = transform.localScale;
        base.Awake();
        if (enemyRenderer == null)
        {
            enemyRenderer = GetComponent<SpriteRenderer>();
        }
        CurrentHp = maxHp;
    }

    public override void ResetEnemyState()
    {
        RemoveVisualArc();
        base.ResetEnemyState();

        isLunging = false;
        lungeTimer = 0f;
        lungeCooldown = Random.Range(lungeCooldownMin, lungeCooldownMax);
        lungeVelocity = Vector2.zero;
        lungeHitApplied = false;

        slashTimer = 0f;
        slashCooldown = 0.9f;
        slashHitApplied = false;

        rangedActive = false;
        rangedCooldown = 1.8f;
        rangedHitApplied = false;
        rangedVelocity = Vector2.zero;

        if (charaSlashRenderer != null) charaSlashRenderer.enabled = false;
        if (charaRangedRenderer != null) charaRangedRenderer.enabled = false;
        transform.rotation = Quaternion.identity;
        transform.localScale = initialScale;
        ApplyIdleVisual();
    }

    protected override float GetSpeedMultiplier()
    {
        bool enraged = CurrentHp <= maxHp / 2;
        if (!enraged) return 1f;
        return forgivingMode ? 1.15f : 1.35f;
    }

    protected override float GetCooldownMultiplier()
    {
        bool enraged = CurrentHp <= maxHp / 2;
        if (!enraged) return 1f;
        return forgivingMode ? 0.9f : 0.75f;
    }

    protected override void Update()
    {
        if (CurrentHp <= 0)
        {
            RemoveVisualArc();
            isLunging = false;
            lungeTimer = 0f;
            slashTimer = 0f;
            rangedActive = false;
            if (charaSlashRenderer != null) charaSlashRenderer.enabled = false;
            if (charaRangedRenderer != null) charaRangedRenderer.enabled = false;
        }

        base.Update();
        UpdateRangedProjectile();
    }

    protected override void UpdateFacing(Vector2 delta, float dist)
    {
        if (isLunging) return;
        base.UpdateFacing(delta, dist);
    }

    protected override void UpdateMovement(Vector2 delta, float dist, float speedMult)
    {
        RemoveVisualArc();

        if (isLunging)
        {
            float progress = 1f - Mathf.Clamp01(lungeTimer / Mathf.Max(0.01f, lungeDuration));
            lungeTimer -= Time.deltaTime;
            isMoving = false;
            walkAnimTimer = 0f;

            MoveAndClamp(lungeVelocity * Time.deltaTime);

            float arcOffset = Mathf.Sin(progress * Mathf.PI) * lungeArcHeight;
            Vector3 pos = transform.position;
            pos.y += arcOffset;
            transform.position = pos;
            lastVisualArcY = arcOffset;

            float tiltDir = facing == "left" ? 1f : (facing == "right" ? -1f : 0f);
            transform.rotation = Quaternion.Euler(0f, 0f, tiltDir * lungeTiltAngle * Mathf.Sin(progress * Mathf.PI));

            ApplyLungeVisual();
            CheckLungeHit();

            if (lungeTimer <= 0f)
            {
                isLunging = false;
                RemoveVisualArc();
                transform.rotation = Quaternion.identity;
                ApplyIdleVisual();
            }
            return;
        }

        base.UpdateMovement(delta, dist, speedMult);

        if (lungeCooldown > 0f)
        {
            lungeCooldown -= Time.deltaTime;
        }
        else if (dist >= lungeMinDistance && dist <= lungeMaxDistance && dist > 0.001f)
        {
            Vector2 dir = delta / dist;
            isLunging = true;
            lungeTimer = lungeDuration;
            lungeVelocity = dir * (lungeSpeed * speedMult);
            lungeHitApplied = false;
            lungeCooldown = Random.Range(lungeCooldownMin, lungeCooldownMax) * GetCooldownMultiplier();
        }
    }

    private void CheckLungeHit()
    {
        if (lungeHitApplied || enemyRenderer == null) return;

        FriskController frisk = BattleManager.Instance != null
            ? BattleManager.Instance.frisk
            : FindFirstObjectByType<FriskController>();

        if (frisk != null && frisk.friskRenderer != null && enemyRenderer.bounds.Intersects(frisk.friskRenderer.bounds))
        {
            int dmg = BattleManager.CalculateDamage(TotalAt, frisk.TotalDf, lungeDamageMultiplier);
            frisk.TakeDamage(dmg);
            lungeHitApplied = true;
        }
    }

    private void RemoveVisualArc()
    {
        if (Mathf.Abs(lastVisualArcY) > 0.0001f)
        {
            Vector3 pos = transform.position;
            pos.y -= lastVisualArcY;
            transform.position = pos;
            lastVisualArcY = 0f;
        }
    }

    protected override void UpdateCombat(Transform target, Vector2 delta, float dist, float cdMult)
    {
        UpdateMeleeSlash(delta.x, dist, cdMult);
        UpdateRangedAttack(delta, dist, cdMult);
    }

    private void UpdateMeleeSlash(float dx, float dist, float cdMult)
    {
        if (charaSlashRenderer != null)
        {
            float side = dx < 0f ? -slashOffset : slashOffset;
            charaSlashRenderer.transform.position = transform.position + new Vector3(side, 0f, 0f);
            charaSlashRenderer.transform.rotation = Quaternion.identity;
            charaSlashRenderer.flipX = false;
            charaSlashRenderer.sprite = dx < 0f
                ? (charaSlashLeftSprite != null ? charaSlashLeftSprite : charaSlashRenderer.sprite)
                : (charaSlashRightSprite != null ? charaSlashRightSprite : charaSlashRenderer.sprite);
            charaSlashRenderer.enabled = slashTimer > 0f;
        }

        if (slashTimer > 0f)
        {
            slashTimer -= Time.deltaTime;
            FriskController frisk = BattleManager.Instance != null
                ? BattleManager.Instance.frisk
                : FindFirstObjectByType<FriskController>();

            if (!slashHitApplied && charaSlashRenderer != null && frisk != null && frisk.friskRenderer != null &&
                charaSlashRenderer.bounds.Intersects(frisk.friskRenderer.bounds))
            {
                int dmg = BattleManager.CalculateDamage(TotalAt, frisk.TotalDf, 1f);
                frisk.TakeDamage(dmg);
                slashHitApplied = true;
            }
        }
        else
        {
            if (slashCooldown > 0f)
            {
                slashCooldown -= Time.deltaTime;
            }
            else if (dist < slashTriggerDistance)
            {
                slashTimer = slashDuration;
                slashHitApplied = false;
                slashCooldown = Random.Range(slashCooldownMin, slashCooldownMax) * cdMult;
            }
        }
    }

    private void UpdateRangedAttack(Vector2 delta, float dist, float cdMult)
    {
        if (rangedCooldown > 0f)
        {
            rangedCooldown -= Time.deltaTime;
            return;
        }

        if (rangedActive || charaRangedRenderer == null || dist < rangedMinDistance || dist <= 0.001f)
        {
            return;
        }

        bool enraged = CurrentHp <= maxHp / 2;
        float enragedBoost = enraged ? (forgivingMode ? 1.05f : 1.2f) : 1f;

        rangedActive = true;
        rangedHitApplied = false;
        charaRangedRenderer.transform.position = transform.position;
        charaRangedRenderer.transform.rotation = Quaternion.identity;
        charaRangedRenderer.flipX = false;
        charaRangedRenderer.sprite = delta.x < 0f
            ? (rangedSlashLeftSprite != null ? rangedSlashLeftSprite : charaRangedRenderer.sprite)
            : (rangedSlashRightSprite != null ? rangedSlashRightSprite : charaRangedRenderer.sprite);

        rangedVelocity = (delta / dist) * (rangedSpeed * enragedBoost);
        charaRangedRenderer.enabled = true;
        rangedCooldown = Random.Range(rangedCooldownMin, rangedCooldownMax) * cdMult;
    }

    private void UpdateRangedProjectile()
    {
        if (!rangedActive || charaRangedRenderer == null) return;

        charaRangedRenderer.transform.position += (Vector3)(rangedVelocity * Time.deltaTime);

        FriskController frisk = BattleManager.Instance != null
            ? BattleManager.Instance.frisk
            : FindFirstObjectByType<FriskController>();

        if (!rangedHitApplied && frisk != null && frisk.friskRenderer != null &&
            charaRangedRenderer.bounds.Intersects(frisk.friskRenderer.bounds))
        {
            int dmg = BattleManager.CalculateDamage(TotalAt, frisk.TotalDf, 0.85f);
            frisk.TakeDamage(dmg);
            rangedHitApplied = true;
            rangedActive = false;
            charaRangedRenderer.enabled = false;
            return;
        }

        GetArenaBounds(out Vector2 center, out float halfW, out float halfH);
        Vector3 p = charaRangedRenderer.transform.position;
        if (Mathf.Abs(p.x - center.x) >= halfW || Mathf.Abs(p.y - center.y) >= halfH)
        {
            rangedActive = false;
            charaRangedRenderer.enabled = false;
        }
    }

    protected override void ApplyWalkVisual()
    {
        if (enemyRenderer == null) return;

        if (facing == "down")
        {
            enemyRenderer.sprite = walkFrameIndex == 0 && charaFrontWalk1 != null
                ? charaFrontWalk1
                : (walkFrameIndex == 1 && charaFrontWalk2 != null ? charaFrontWalk2 : charaFront);
        }
        else if (facing == "up")
        {
            enemyRenderer.sprite = walkFrameIndex == 0 && charaBackWalk1 != null
                ? charaBackWalk1
                : (walkFrameIndex == 1 && charaBackWalk2 != null ? charaBackWalk2 : charaBack);
        }
        else if (facing == "left")
        {
            enemyRenderer.sprite = walkFrameIndex == 0 && charaLeftWalk != null ? charaLeftWalk : charaLeft;
        }
        else if (facing == "right")
        {
            enemyRenderer.sprite = walkFrameIndex == 0 && charaRightWalk != null ? charaRightWalk : charaRight;
        }
    }

    protected override void ApplyIdleVisual()
    {
        if (enemyRenderer == null) return;

        if (facing == "down" && charaFront != null) enemyRenderer.sprite = charaFront;
        else if (facing == "up" && charaBack != null) enemyRenderer.sprite = charaBack;
        else if (facing == "left" && charaLeft != null) enemyRenderer.sprite = charaLeft;
        else if (facing == "right" && charaRight != null) enemyRenderer.sprite = charaRight;
    }

    private void ApplyLungeVisual()
    {
        if (enemyRenderer == null) return;

        if (facing == "left" && charaLungeLeft != null) enemyRenderer.sprite = charaLungeLeft;
        else if (facing == "right" && charaLungeRight != null) enemyRenderer.sprite = charaLungeRight;
        else if (facing == "up" && charaLungeUp != null) enemyRenderer.sprite = charaLungeUp;
        else if (facing == "down" && charaLungeDown != null) enemyRenderer.sprite = charaLungeDown;
        else ApplyIdleVisual();
    }
}