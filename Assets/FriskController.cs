using UnityEngine;

public class FriskController : Player
{
    [Header("Frisk Directional Sprites")]
    [SerializeField] private Sprite friskFront;
    [SerializeField] private Sprite friskFrontWalk1;
    [SerializeField] private Sprite friskFrontWalk2;
    [SerializeField] private Sprite friskBack;
    [SerializeField] private Sprite friskBackWalk1;
    [SerializeField] private Sprite friskBackWalk2;
    [SerializeField] private Sprite friskLeft;
    [SerializeField] private Sprite friskLeftWalk;
    [SerializeField] private Sprite friskRight;
    [SerializeField] private Sprite friskRightWalk;
    [SerializeField] private Sprite soulSprite;

    [Header("Attack & Buff Visuals")]
    [SerializeField] private SpriteRenderer slashRenderer;
    [SerializeField] private SpriteRenderer rangedSlashRenderer;
    [SerializeField] private Sprite slashLeftSprite;
    [SerializeField] private Sprite slashRightSprite;
    [SerializeField] private Sprite rangedSlashLeftSprite;
    [SerializeField] private Sprite rangedSlashRightSprite;

    [Header("LV 20 Stats (Real Knife + The Locket)")]
    [SerializeField] private int lv = 20;
    [SerializeField] private int baseAt = 38;
    [SerializeField] private int weaponAt = 99;
    [SerializeField] private int baseDf = 4;
    [SerializeField] private int armorDf = 99;
    [SerializeField] private int maxHp = 99;

    [Header("Frisk Move Settings")]
    [SerializeField] private float friskBaseSpeed = 3f;
    [SerializeField] private float soulSpeed = 5f;
    private float seaTeaSpeedBonus = 2.5f;
    private int seaTeaHeal = 10;
    private float seaTeaDuration = 6f;
    [SerializeField] private float seaTeaCooldownMax = 30f;

    [SerializeField] private float iframeDuration = 0.67f;
    [SerializeField] private float soulCooldownMax = 2f;

    [SerializeField] private float slashAtMultiplier = 0.85f;
    [SerializeField] private float slashDuration = 0.2f;
    [SerializeField] private float slashCooldownMax = 0.67f;

    [SerializeField] private float rangedAtMultiplier = 0.78f;
    [SerializeField] private float rangedSpeed = 8f;
    [SerializeField] private float rangedCooldownMax = 1.5f;

    [Header("Walk Pace")]
    [SerializeField] private float walkStepInterval = 0.12f;
    [Header("Slash Positioning")]
    [SerializeField] private float slashDistance = 0.8f;

    [Header("Arena Borders")]
    [SerializeField] private Vector2 fallbackArenaCenter = Vector2.zero;
    [SerializeField] private float fallbackArenaWidth = 8f;
    [SerializeField] private float fallbackArenaHeight = 6f;
    [SerializeField] private float playerPadding = 0.35f;
    private string lastHorizontalFacing = "right";

    public int TotalAt => baseAt + weaponAt;
    public int TotalDf => baseDf + armorDf;
    public int CurrentHp { get; private set; }
    public int MaxHp => maxHp;

    private int hp;
    private float walkAnimTimer;
    private int walkFrameIndex;
    private bool iframe;

    private float soulTimer;
    private float soulCooldown;
    private float seaTeaTimer;
    private float seaTeaCooldown;

    private float slashTimer;
    private float slashCooldown;
    private bool slashHitApplied;

    private bool rangedActive;
    private Vector2 rangedVelocity;
    private float rangedCooldown;
    private bool rangedHitApplied;
    public SpriteRenderer friskRenderer => Sprite;
    public float SeaTeaTimer => seaTeaTimer;
    public int Lv => lv;

    public float SlashCooldownNormalized => slashCooldownMax > 0f ? Mathf.Clamp01(slashCooldown / slashCooldownMax) : 0f;
    public float RangedCooldownNormalized => rangedCooldownMax > 0f ? Mathf.Clamp01(rangedCooldown / rangedCooldownMax) : 0f;
    public float SoulCooldownNormalized => soulCooldownMax > 0f ? Mathf.Clamp01(soulCooldown / soulCooldownMax) : 0f;
    public float SeaTeaCooldownNormalized => seaTeaCooldownMax > 0f ? Mathf.Clamp01(seaTeaCooldown / seaTeaCooldownMax) : 0f;

    public float SlashCooldownRemaining => Mathf.Max(0f, slashCooldown);
    public float RangedCooldownRemaining => Mathf.Max(0f, rangedCooldown);
    public float SoulCooldownRemaining => Mathf.Max(0f, soulCooldown);
    public float SeaTeaCooldownRemaining => Mathf.Max(0f, seaTeaCooldown);
    private Sprite defaultSprite;
    [Header("Legendary Hero Item")]
    public int legendaryHeroUses = 2;
    public int legendaryHeroHeal = 40;
    private int legendaryHeroAtBonus = 4;
    public int activeAttackBonus = 0; // Reset to 0 in ResetState()
    public FriskItemMode itemMode;

    public void Heal(int amount)
    {
        if (amount <= 0 || CurrentHp <= 0) return;
        hp = Mathf.Min(maxHp, hp + amount);
        CurrentHp = hp;
    }
    private void Awake()
    {
        if (itemMode == null) itemMode = GetComponent<FriskItemMode>();
    }
    public bool UseLegendaryHero()
    {
        if (legendaryHeroUses <= 0 || CurrentHp <= 0) return false;

        legendaryHeroUses--;
        CurrentHp = Mathf.Min(MaxHp, CurrentHp + legendaryHeroHeal);
        activeAttackBonus += legendaryHeroAtBonus;
        return true;
    }

    protected override void Start()
    {
        if (Sprite != null)
            defaultSprite = Sprite.sprite;

        base.Start();
        hp = maxHp;
        CurrentHp = hp;
        MoveSpeed = friskBaseSpeed;

        if (slashRenderer != null)
        {
            slashRenderer.sprite = slashRightSprite;
            slashRenderer.enabled = false;
        }
        if (rangedSlashRenderer != null)
        {
            rangedSlashRenderer.enabled = false;
        }
    }

    public void ResetState()
    {
        hp = maxHp;
        CurrentHp = hp;
        iframe = false;

        soulTimer = 0f;
        soulCooldown = 0f;
        seaTeaTimer = 0f;
        seaTeaCooldown = 0f;
        activeAttackBonus = 0;
        slashTimer = 0f;
        slashCooldown = 0f;
        slashHitApplied = false;

        rangedActive = false;
        rangedVelocity = Vector2.zero;
        rangedCooldown = 0f;
        rangedHitApplied = false;

        MoveSpeed = friskBaseSpeed;
        Facing = "right";
        walkAnimTimer = 0f;
        walkFrameIndex = 0;

        if (slashRenderer != null) slashRenderer.enabled = false;
        if (rangedSlashRenderer != null) rangedSlashRenderer.enabled = false;
        if (Sprite != null && friskRight != null) Sprite.sprite = friskRight;
        if (itemMode != null) itemMode.ResetForBattle();

    }
    private void GetArenaBounds(out Vector2 center, out float halfW, out float halfH)
    {
        if (BattleManager.Instance != null)
        {
            center = BattleManager.Instance.transform.position;
            halfW = BattleManager.Instance.arenaWidth * 0.5f;
            halfH = BattleManager.Instance.arenaHeight * 0.5f;
        }
        else
        {
            center = fallbackArenaCenter;
            halfW = fallbackArenaWidth * 0.5f;
            halfH = fallbackArenaHeight * 0.5f;
        }
    }

    private void ClampFriskToArena()
    {
        GetArenaBounds(out Vector2 center, out float halfW, out float halfH);

        float minX = center.x - Mathf.Max(0f, halfW - playerPadding);
        float maxX = center.x + Mathf.Max(0f, halfW - playerPadding);
        float minY = center.y - Mathf.Max(0f, halfH - playerPadding);
        float maxY = center.y + Mathf.Max(0f, halfH - playerPadding);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }

    protected override void Update()
    {
        TickCooldowns();
        HandleMoveInputs();

        base.Update();
        ClampFriskToArena();
        if (itemMode != null && itemMode.isItemSelectMode) return;

        UpdateSpeedAndState();
        UpdateVisuals();
        UpdateAttacks();
    }

    private void TickCooldowns()
    {
        float dt = Time.deltaTime;
        if (slashTimer > 0f) slashTimer -= dt;
        if (slashCooldown > 0f) slashCooldown -= dt;
        if (rangedCooldown > 0f) rangedCooldown -= dt;
        if (soulCooldown > 0f) soulCooldown -= dt;
        if (seaTeaCooldown > 0f) seaTeaCooldown -= dt;
        if (seaTeaTimer > 0f) seaTeaTimer -= dt;
        if (soulTimer > 0f)
        {
            soulTimer -= dt;
            if (soulTimer < 0f) soulTimer = 0f;
        }
    }

    private void HandleMoveInputs()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow)) Facing = "down";
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) Facing = "left";
        else if (Input.GetKeyDown(KeyCode.RightArrow)) Facing = "right";
        else if (Input.GetKeyDown(KeyCode.UpArrow)) Facing = "up";

        // X: Soul mode + invulnerability frames
        if (Input.GetKeyDown(KeyCode.X) && soulCooldown <= 0f)
        {
            soulTimer = iframeDuration;
            soulCooldown = soulCooldownMax;
            iframe = true;
        }

        // Z: Melee slash
        if (Input.GetKeyDown(KeyCode.Z) && slashCooldown <= 0f && soulTimer <= 0f)
        {
            slashTimer = slashDuration;
            slashCooldown = slashCooldownMax;
            slashHitApplied = false;
        }

        // C: Ranged slash
        if (Input.GetKeyDown(KeyCode.C) && rangedCooldown <= 0f && !rangedActive && soulTimer <= 0f && rangedSlashRenderer != null)
        {
            rangedActive = true;
            rangedCooldown = rangedCooldownMax;
            rangedHitApplied = false;
            rangedSlashRenderer.transform.position = transform.position;
            rangedSlashRenderer.enabled = true;

            if (Facing == "left")
            {
                rangedSlashRenderer.sprite = rangedSlashLeftSprite;
                rangedVelocity = Vector2.left * rangedSpeed;
            }
            else if (Facing == "right")
            {
                rangedSlashRenderer.sprite = rangedSlashRightSprite;
                rangedVelocity = Vector2.right * rangedSpeed;
            }
            else if (Facing == "up")
            {
                rangedSlashRenderer.sprite = rangedSlashRightSprite;
                rangedVelocity = Vector2.up * rangedSpeed;
            }
            else
            {
                rangedSlashRenderer.sprite = rangedSlashRightSprite;
                rangedVelocity = Vector2.down * rangedSpeed;
            }
        }
    }

    private void UpdateSpeedAndState()
    {
        float teaBonus = seaTeaTimer > 0f ? seaTeaSpeedBonus : 0f;

        if (soulTimer > 0f)
        {
            iframe = true;
            MoveSpeed = soulSpeed + teaBonus;
        }
        else
        {
            iframe = false;
            MoveSpeed = friskBaseSpeed + teaBonus;
        }
    }

    private void UpdateVisuals()
    {
        if (Sprite == null) return;

        // 1. Soul state overrides walk/idle sprites while active
        if (soulTimer > 0f)
        {
            walkAnimTimer = 0f;
            walkFrameIndex = 0;
            if (soulSprite != null)
            {
                Sprite.sprite = soulSprite;
            }
            return;
        }

        // 2. Moving: advance walk frames on a real-time interval
        if (IsMoving)
        {
            walkAnimTimer += Time.deltaTime;
            if (walkAnimTimer >= walkStepInterval)
            {
                walkAnimTimer = 0f;
                walkFrameIndex = (walkFrameIndex + 1) % 2;
            }

            ApplyWalkSprite();
        }
        // 3. Idle: reset walk cycle and show facing sprite
        else
        {
            walkAnimTimer = 0f;
            walkFrameIndex = 0;
            ApplyIdleSprite();
        }
    }

    private void ApplyWalkSprite()
    {
        if (Facing == "down")
        {
            if (walkFrameIndex == 0 && friskFrontWalk1 != null) Sprite.sprite = friskFrontWalk1;
            else if (walkFrameIndex == 1 && friskFrontWalk2 != null) Sprite.sprite = friskFrontWalk2;
            else if (friskFront != null) Sprite.sprite = friskFront;
        }
        else if (Facing == "up")
        {
            if (walkFrameIndex == 0 && friskBackWalk1 != null) Sprite.sprite = friskBackWalk1;
            else if (walkFrameIndex == 1 && friskBackWalk2 != null) Sprite.sprite = friskBackWalk2;
            else if (friskBack != null) Sprite.sprite = friskBack;
        }
        else if (Facing == "left")
        {
            if (walkFrameIndex == 0 && friskLeftWalk != null) Sprite.sprite = friskLeftWalk;
            else if (friskLeft != null) Sprite.sprite = friskLeft;
        }
        else if (Facing == "right")
        {
            if (walkFrameIndex == 0 && friskRightWalk != null) Sprite.sprite = friskRightWalk;
            else if (friskRight != null) Sprite.sprite = friskRight;
        }
    }

    private void ApplyIdleSprite()
    {
        if (Facing == "down" && friskFront != null) Sprite.sprite = friskFront;
        else if (Facing == "up" && friskBack != null) Sprite.sprite = friskBack;
        else if (Facing == "left" && friskLeft != null) Sprite.sprite = friskLeft;
        else if (Facing == "right" && friskRight != null) Sprite.sprite = friskRight;
        else if (defaultSprite != null) Sprite.sprite = defaultSprite;
    }

    private void UpdateAttacks()
    {
        if (slashRenderer != null)
        {
            Vector3 offset = Vector3.zero;

            if (Facing == "left")
            {
                offset = new Vector3(-slashDistance, 0f, 0f);
                if (slashLeftSprite != null) slashRenderer.sprite = slashLeftSprite;
            }
            else if (Facing == "right")
            {
                offset = new Vector3(slashDistance, 0f, 0f);
                if (slashRightSprite != null) slashRenderer.sprite = slashRightSprite;
            }
            else if (Facing == "up")
            {
                offset = new Vector3(0f, slashDistance, 0f);
                if (slashRightSprite != null) slashRenderer.sprite = slashRightSprite;
            }
            else // "down"
            {
                offset = new Vector3(0f, -slashDistance, 0f);
                if (slashRightSprite != null) slashRenderer.sprite = slashRightSprite;
            }

            slashRenderer.transform.position = transform.position + offset;
            slashRenderer.transform.rotation = Quaternion.identity;
            slashRenderer.flipX = false;
            slashRenderer.enabled = slashTimer > 0f;
        }

        CharaController chara = BattleManager.Instance != null ? BattleManager.Instance.chara : null;
        if (slashTimer > 0f && !slashHitApplied && chara != null && chara.CurrentHp > 0 && Overlaps(slashRenderer, chara.Renderer))
        {
            int dmg = BattleManager.CalculateDamage(TotalAt, chara.TotalDf, slashAtMultiplier);
            chara.TakeDamage(dmg);
            slashHitApplied = true;
        }

        if (rangedActive && rangedSlashRenderer != null)
        {
            rangedSlashRenderer.transform.position += (Vector3)(rangedVelocity * Time.deltaTime);

            if (!rangedHitApplied && chara != null && chara.CurrentHp > 0 && Overlaps(rangedSlashRenderer, chara.Renderer))
            {
                int dmg = BattleManager.CalculateDamage(TotalAt, chara.TotalDf, rangedAtMultiplier);
                chara.TakeDamage(dmg);
                rangedHitApplied = true;
                rangedActive = false;
                rangedSlashRenderer.enabled = false;
            }
            else
            {
                GetArenaBounds(out Vector2 center, out float halfW, out float halfH);
                Vector3 rPos = rangedSlashRenderer.transform.position;

                if (Mathf.Abs(rPos.x - center.x) >= halfW || Mathf.Abs(rPos.y - center.y) >= halfH)
                {
                    rangedActive = false;
                    rangedSlashRenderer.enabled = false;
                }
            }
        }
    }

    public override void TakeDamage(int amount)
    {
        if (iframe) return;
        hp = Mathf.Max(0, hp - amount);
        CurrentHp = hp;
    }

    private bool Overlaps(SpriteRenderer a, SpriteRenderer b)
    {
        if (a == null || b == null || !a.enabled || !b.enabled) return false;
        return a.bounds.Intersects(b.bounds);
    }
}