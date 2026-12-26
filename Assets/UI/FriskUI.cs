using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FriskUI : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private FriskController frisk;

    [Header("HP Bar")]
    [SerializeField] private TextMeshProUGUI nameLvText;
    [SerializeField] private Image hpFillImage;
    [SerializeField] private TextMeshProUGUI hpValueText;

    [Header("Cooldowns (Filled Images + Optional Text)")]
    [SerializeField] private Image slashCooldownFill;
    [SerializeField] private TextMeshProUGUI slashCooldownText;

    [SerializeField] private Image rangedCooldownFill;
    [SerializeField] private TextMeshProUGUI rangedCooldownText;

    [SerializeField] private Image soulCooldownFill;
    [SerializeField] private TextMeshProUGUI soulCooldownText;

    [SerializeField] private Image seaTeaCooldownFill;
    [SerializeField] private TextMeshProUGUI seaTeaCooldownText;

    private void Start()
    {
        if (frisk == null)
        {
            frisk = FindFirstObjectByType<FriskController>();
        }

        if (frisk != null && nameLvText != null)
        {
            nameLvText.text = "FRISK   LV " + frisk.Lv;
        }

        InitializeKeyLabels();
    }

    private void InitializeKeyLabels()
    {
        if (slashCooldownText != null) slashCooldownText.text = "Z";
        if (soulCooldownText != null) soulCooldownText.text = "X";
        if (rangedCooldownText != null) rangedCooldownText.text = "C";
        if (seaTeaCooldownText != null) seaTeaCooldownText.text = "V";
    }

    private void LateUpdate()
    {
        if (frisk == null) return;

        UpdateHpDisplay();
        UpdateCooldownDisplay(slashCooldownFill, slashCooldownText, "Z", frisk.SlashCooldownNormalized, frisk.SlashCooldownRemaining);
        UpdateCooldownDisplay(soulCooldownFill, soulCooldownText, "X", frisk.SoulCooldownNormalized, frisk.SoulCooldownRemaining);
        UpdateCooldownDisplay(rangedCooldownFill, rangedCooldownText, "C", frisk.RangedCooldownNormalized, frisk.RangedCooldownRemaining);
        UpdateCooldownDisplay(seaTeaCooldownFill, seaTeaCooldownText, "V", frisk.SeaTeaCooldownNormalized, frisk.SeaTeaCooldownRemaining);
    }

    private void UpdateHpDisplay()
    {
        int maxHp = Mathf.Max(1, frisk.MaxHp);
        int currentHp = Mathf.Clamp(frisk.CurrentHp, 0, maxHp);

        if (hpFillImage != null)
        {
            hpFillImage.fillAmount = (float)currentHp / maxHp;
        }

        if (hpValueText != null)
        {
            hpValueText.text = currentHp + " / " + maxHp;
        }
    }

    private void UpdateCooldownDisplay(Image fill, TextMeshProUGUI label, string readyKeyLabel, float normalized, float remaining)
    {
        if (fill != null)
        {
            fill.fillAmount = Mathf.Clamp01(normalized);
        }

        if (label != null)
        {
            if (remaining > 0.05f)
            {
                label.text = remaining.ToString("0.0");
            }
            else
            {
                label.text = readyKeyLabel;
            }
        }
    }
}