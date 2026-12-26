using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BattleManager : MonoBehaviour
{
    public enum GameMode
    {
        Menu,
        Game,
        GameOver,
        Victory
    }

    public static BattleManager Instance { get; private set; }

    [Header("Mode & Arena Bounds")]
    public GameMode mode = GameMode.Menu;
    public float arenaWidth = 10f;
    public float arenaHeight = 3f;
    public float pixelToWorldScale = 0.01f;

    [Header("Combatants & UI Roots")]
    public FriskController frisk;
    public CharaController chara;
    public GameObject menuRoot;
    public GameObject gameplayRoot;
    public GameObject gameOverRoot;
    public GameObject victoryRoot;
    public TMP_Text statusText;

    [Header("Game Over & Victory Details")]
    public TMP_Text gameOverTitleText;
    public TMP_Text gameOverDetailText;
    public TMP_Text gameOverPromptText;
    public TMP_Text victoryTitleText;
    public TMP_Text victoryDetailText;
    public TMP_Text victoryPromptText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ApplyModeVisibility();
    }

    public void StartBattle()
    {
        ResetBattle();
    }

    public void GoToMenu()
    {
        mode = GameMode.Menu;
        ApplyModeVisibility();
    }

    public void ResetBattle()
    {
        if (frisk != null) frisk.ResetState();
        if (chara != null) chara.ResetEnemyState();

        mode = GameMode.Game;
        ApplyModeVisibility();
        UpdateStatusText();
    }

    // Undertale-style AT vs DF damage calculation (minimum 1 damage on hit)
    public static int CalculateDamage(int attackerAt, int defenderDf, float attackMultiplier = 1f, int flatBonus = 0)
    {
        int effectiveAt = Mathf.RoundToInt(attackerAt * attackMultiplier) + flatBonus;
        return Mathf.Max(1, effectiveAt - defenderDf);
    }

    private void Update()
    {
        if (mode == GameMode.Menu)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Z))
            {
                ResetBattle();
            }
            return;
        }

        if (mode == GameMode.GameOver || mode == GameMode.Victory)
        {
            if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return))
            {
                ResetBattle();
            }
            else if (Input.GetKeyDown(KeyCode.M))
            {
                GoToMenu();
            }
            return;
        }

        UpdateStatusText();
    }

    private void FixedUpdate()
    {
        if (mode != GameMode.Game) return;

        int friskHp = frisk != null ? frisk.CurrentHp : 0;
        int charaHp = chara != null ? chara.CurrentHp : 0;

        if (friskHp <= 0)
        {
            EnterGameOver();
        }
        else if (charaHp <= 0)
        {
            EnterVictory();
        }
    }

    public void EnterGameOver()
    {
        if (mode == GameMode.GameOver) return;

        mode = GameMode.GameOver;
        PopulateGameOverScreen();
        ApplyModeVisibility();
    }

    public void EnterVictory()
    {
        if (mode == GameMode.Victory) return;

        mode = GameMode.Victory;
        PopulateVictoryScreen();
        ApplyModeVisibility();
    }

    private void PopulateGameOverScreen()
    {
        if (gameOverTitleText != null)
        {
            gameOverTitleText.text = "GAME OVER";
        }

        if (gameOverDetailText != null)
        {
            string charaStatus = chara != null
                ? "Chara HP left: " + chara.CurrentHp + "/" + chara.MaxHp
                : "Stay determined...";
            gameOverDetailText.text = "You cannot give up just yet. " + charaStatus;
        }

        if (gameOverPromptText != null)
        {
            gameOverPromptText.text = "[R / ENTER] Retry    |    [M] Main Menu";
        }
    }

    private void PopulateVictoryScreen()
    {
        if (victoryTitleText != null)
        {
            victoryTitleText.text = "VICTORY!";
        }

        if (victoryDetailText != null)
        {
            victoryDetailText.text =
                "*You won!\n" +
                "*You won 0 EXP and 0 Gold.\n" +
                "*Chara is now under your control. (coming soon)";
        }

        if (victoryPromptText != null)
        {
            victoryPromptText.text = "[R / ENTER] Play Again    |    [M] Main Menu";
        }
    }

    public Vector3 PixelToWorld(float px, float py)
    {
        float wx = (px - 500f) * pixelToWorldScale;
        float wy = (150f - py) * pixelToWorldScale;
        return new Vector3(wx, wy, 0f);
    }

    private void ApplyModeVisibility()
    {
        if (menuRoot != null) menuRoot.SetActive(mode == GameMode.Menu);
        if (gameplayRoot != null) gameplayRoot.SetActive(mode == GameMode.Game);
        if (gameOverRoot != null) gameOverRoot.SetActive(mode == GameMode.GameOver);
        if (victoryRoot != null) victoryRoot.SetActive(mode == GameMode.Victory);
    }

    private void UpdateStatusText()
    {
        if (statusText == null || frisk == null || chara == null) return;

        string teaPart = frisk.SeaTeaTimer > 0
            ? " | SEA TEA " + (frisk.SeaTeaTimer / 30f).ToString("F1") + "s"
            : "";
        string charaPart = chara.CurrentHp > 0
            ? " | CHARA " + chara.CurrentHp + "/" + chara.MaxHp
            : "";

        statusText.text = "HP " + frisk.CurrentHp + "/" + frisk.MaxHp + teaPart + charaPart;
    }
}