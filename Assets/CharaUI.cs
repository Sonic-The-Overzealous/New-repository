using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharaUI : MonoBehaviour
{
    [Header("References")]
    public CharaController chara;
    public GameObject hudRoot;

    [Header("HP Bar & Text")]
    public Image hpFillImage;      
    public Slider hpSlider;        
    public TMP_Text nameAndHpText; 
    public TMP_Text phaseText;     

    [Header("Undertale Bar Colors & Feel")]
    public Color normalBarColor = new Color(0.15f, 0.85f, 0.25f, 1f);  
    public Color enragedBarColor = new Color(0.9f, 0.15f, 0.15f, 1f);  
    public float smoothSpeed = 8f;

    private float displayedRatio = 1f;

    private void Start()
    {
        if (chara == null && BattleManager.Instance != null)
        {
            chara = BattleManager.Instance.chara;
        }

        if (chara != null && chara.MaxHp > 0)
        {
            displayedRatio = (float)chara.CurrentHp / chara.MaxHp;
        }

        RefreshImmediate();
    }

    private void Update()
    {
        if (chara == null) return;

        bool shouldShow = chara.CurrentHp > 0 &&
                          (BattleManager.Instance == null || BattleManager.Instance.mode == BattleManager.GameMode.Game);

        if (hudRoot != null && hudRoot.activeSelf != shouldShow)
        {
            hudRoot.SetActive(shouldShow);
        }

        if (!shouldShow) return;

        float targetRatio = chara.MaxHp > 0
            ? Mathf.Clamp01((float)chara.CurrentHp / chara.MaxHp)
            : 0f;

        displayedRatio = Mathf.Lerp(displayedRatio, targetRatio, Time.deltaTime * smoothSpeed);
        if (Mathf.Abs(displayedRatio - targetRatio) < 0.002f)
        {
            displayedRatio = targetRatio;
        }

        ApplyVisuals(displayedRatio, targetRatio);
    }

    public void RefreshImmediate()
    {
        if (chara == null) return;

        float ratio = chara.MaxHp > 0
            ? Mathf.Clamp01((float)chara.CurrentHp / chara.MaxHp)
            : 0f;

        displayedRatio = ratio;
        ApplyVisuals(ratio, ratio);
    }

    private void ApplyVisuals(float smoothRatio, float actualRatio)
    {
        bool isEnraged = actualRatio <= 0.5f;
        Color activeColor = isEnraged ? enragedBarColor : normalBarColor;

        if (hpFillImage != null)
        {
            hpFillImage.fillAmount = smoothRatio;
            hpFillImage.color = activeColor;
        }

        if (hpSlider != null)
        {
            hpSlider.value = smoothRatio;
        }

        if (nameAndHpText != null)
        {
            nameAndHpText.text = "CHARA  " + chara.CurrentHp + "/" + chara.MaxHp;
        }

        if (phaseText != null)
        {
            phaseText.text = isEnraged ? "ENRAGED" : "";
            phaseText.color = enragedBarColor;
        }
    }
}
