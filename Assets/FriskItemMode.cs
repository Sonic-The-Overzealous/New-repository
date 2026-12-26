using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class FriskItemMode : FriskController
{
    public enum ItemKind
    {
        SeaTea,
        LegendaryHero
    }

    [System.Serializable]
    public class ItemSlot
    {
        public string label;
        public Sprite icon;
        public ItemKind kind;
        public int count;
    }

    [Header("Item & Cooldown Sprites")]
    public Sprite SeaTeaSprite;
    public Sprite LegHeroSprite;

    [Header("References & Z/X UI Slots")]
    public FriskController frisk;
    public FriskUI friskUI;
    public Image zSlotImage;
    public Image xSlotImage;
    public TMP_Text zCountText; // Optional
    public TMP_Text xCountText; // Optional

    public Color readyColor = Color.white;
    public Color cooldownOrEmptyColor = new Color(0.45f, 0.45f, 0.45f, 0.85f);
    public Color itemSelectColor = new Color(1f, 0.9f, 0.35f, 1f);

    [Header("Controls (V Toggles Item Mode -> Z & X Use Items)")]
    public KeyCode toggleItemModeKey = KeyCode.V;
    public KeyCode slot1Key = KeyCode.Z; // Sea Tea
    public KeyCode slot2Key = KeyCode.X; // Legendary Hero

    [Header("Inventory Slots")]
    public List<ItemSlot> slots = new List<ItemSlot>
    {
        new ItemSlot { label = "Sea Tea", kind = ItemKind.SeaTea, count = 2 },
        new ItemSlot { label = "Legendary Hero", kind = ItemKind.LegendaryHero, count = 1 }
    };

    public bool isItemSelectMode { get; private set; }

    [Header("Item Stats")]
    public int seaTeaHeal = 10;
    public float seaTeaDuration = 6f;
    public float seaTeaSpeedBonus = 2.5f;

    public int legendaryHeroHeal = 40;
    public int legendaryHeroAtBonus = 4;

    public float seaTeaTimer { get; private set; }
    public float speedBonus { get; private set; }
    public int attackBonus { get; private set; }

    private void Awake()
    {
        if (frisk == null) frisk = GetComponentInParent<FriskController>();
        if (frisk == null) frisk = GetComponent<FriskController>();
        if (friskUI == null) friskUI = FindObjectOfType<FriskUI>();
    }
    private void Start()
    {
        isItemSelectMode = false;
        RefreshItemIcons();
    }

    private void Update()
    {
        if (BattleManager.Instance != null && BattleManager.Instance.mode != BattleManager.GameMode.Game)
        {
            isItemSelectMode = false;
            return;
        }

        // Toggle V Item Mode
        if (Input.GetKeyDown(toggleItemModeKey))
        {
            isItemSelectMode = !isItemSelectMode;
        }

        // Count down active Sea Tea buff
        if (seaTeaTimer > 0f)
        {
            seaTeaTimer = Mathf.Max(0f, seaTeaTimer - Time.deltaTime);
            if (seaTeaTimer <= 0f)
            {
                speedBonus = 0f;
            }
        }

        // Only remap Z and X while V Item Mode is active
        if (!isItemSelectMode) return;

        if (Input.GetKeyDown(slot1Key))
        {
            UseSlot(0);
        }
        else if (Input.GetKeyDown(slot2Key))
        {
            UseSlot(1);
        }
    }

    public bool UseSlot(int index)
    {
        if (slots == null || index < 0 || index >= slots.Count) return false;

        ItemSlot slot = slots[index];
        if (slot.count <= 0) return false;

        if (ApplyItemEffect(slot.kind, frisk))
        {
            slot.count--;
            isItemSelectMode = false; // Automatically return Z & X to normal controls after using
            return true;
        }

        return false;
    }

    private bool ApplyItemEffect(ItemKind kind, FriskController frisk)
    {
        if (frisk == null) return false;

        if (kind == ItemKind.SeaTea)
        {
            seaTeaTimer = seaTeaDuration;
            speedBonus = seaTeaSpeedBonus;
            frisk.Heal(seaTeaHeal);
            return true;
        }
        else if (kind == ItemKind.LegendaryHero)
        {
            attackBonus += legendaryHeroAtBonus;
            frisk.Heal(legendaryHeroHeal);
            return true;
        }

        return false;
    }

    public string GetItemHudText()
    {
        string slot1Label = slots.Count > 0 ? slots[0].label + " x" + slots[0].count : "---";
        string slot2Label = slots.Count > 1 ? slots[1].label + " x" + slots[1].count : "---";

        if (!isItemSelectMode)
        {
            return "[V] ITEMS: " + slot1Label + " | " + slot2Label;
        }

        return "[Z] " + slot1Label + " | [X] " + slot2Label + " ([V] Cancel)";
    }

    private void RefreshItemIcons()
    {
        int seaTeaLeft = (slots != null && slots.Count > 0) ? slots[0].count : 0;
        int legHeroLeft = (slots != null && slots.Count > 1) ? slots[1].count : 0;

        // Z Item Icon (Sea Tea)
        if (zSlotImage != null)
        {
            zSlotImage.enabled = isItemSelectMode && SeaTeaSprite != null;
            if (isItemSelectMode)
            {
                zSlotImage.sprite = SeaTeaSprite;
                zSlotImage.color = seaTeaLeft > 0 ? Color.white : new Color(0.45f, 0.45f, 0.45f, 0.7f);
            }
        }

        if (zCountText != null)
        {
            zCountText.gameObject.SetActive(isItemSelectMode);
            if (isItemSelectMode) zCountText.text = "x" + seaTeaLeft;
        }

        // X Item Icon (Legendary Hero)
        if (xSlotImage != null)
        {
            xSlotImage.enabled = isItemSelectMode && LegHeroSprite != null;
            if (isItemSelectMode)
            {
                xSlotImage.sprite = LegHeroSprite;
                xSlotImage.color = legHeroLeft > 0 ? Color.white : new Color(0.45f, 0.45f, 0.45f, 0.7f);
            }
        }

        if (xCountText != null)
        {
            xCountText.gameObject.SetActive(isItemSelectMode);
            if (isItemSelectMode) xCountText.text = "x" + legHeroLeft;
        }
    }

    public void ResetForBattle()
    {
        isItemSelectMode = false;
        seaTeaTimer = 0f;
        speedBonus = 0f;
        attackBonus = 0;

        if (slots.Count > 0) slots[0].count = 2;
        if (slots.Count > 1) slots[1].count = 1;
    }
}