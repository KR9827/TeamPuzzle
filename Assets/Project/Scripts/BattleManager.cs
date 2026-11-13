using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 戦闘全体管理
/// </summary>
public class BattleManager : MonoBehaviour
{
    [Header("プレイヤーキャラ")]
    [SerializeField] private List<CharacterBase> playerTeam = new();

    [SerializeField]
    private Transform[] playerPositions;

    [Header("プレイヤーアイコン")]
    [SerializeField]
    private SpriteRenderer[] playerIcons;

    [Header("敵キャラ")]
    [SerializeField] private List<CharacterBase> enemyTeam = new();

    [SerializeField]
    private Transform[] enemyPositions;

    [Header("敵アイコン")]
    [SerializeField]
    private SpriteRenderer[] enemyIcons;

    [Header("ターゲット選択")]
    [SerializeField]
    private SpriteRenderer[] selectTargets;

    private int currentTargetIndex = 0;

    /// <summary>
    /// 選択中の現在のターゲットを取得
    /// </summary>
    private CharacterBase GetCurrentTargetEnemy()
    {
        if (currentTargetIndex < 0 ||
            currentTargetIndex >= enemyTeam.Count)
            return null;

        CharacterBase enemy =
            enemyTeam[currentTargetIndex];

        if (enemy == null)
            return null;

        if (!enemy.IsAlive)
            return null;

        return enemy;
    }


    /// <summary>
    /// 生存しているキャラクターからランダムにターゲットを取得
    /// </summary>
    private CharacterBase GetRandomAliveCharacter(
        List<CharacterBase> team
    )
    {
        List<CharacterBase> aliveList =
            team.FindAll(c =>
                c != null &&
                c.IsAlive);

        if (aliveList.Count == 0)
            return null;

        int index =
            Random.Range(
                0,
                aliveList.Count);

        return aliveList[index];
    }

    private bool isBattleOver = false;

    // オプションのスクリプトを取得
    [SerializeField] private Option optionWindow;
    // ポーズ中かのフラグ
    private bool isPaused = false;
    // セッター関数
    public void SetIsPaused(bool flag) { isPaused = flag; }

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning(
                "[BattleManager] GameManagerが存在しません。BattleScene単体起動モード"
            );
        }

        SetupPlayerTeam();
        SetupEnemyTeam();

        UpdateTargetVisual();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        if (isBattleOver)
            return;

        UpdateEnemyAttackTimer();

        HandleTargetSelection();
    }

    #region Setup

    /// <summary>
    /// プレイヤーチーム初期化
    /// </summary>
    private void SetupPlayerTeam()
    {
        CharacterData[] selected = null;

        if (GameManager.Instance != null)
            selected = GameManager.Instance.SelectedCharacters;

        for (int i = 0; i < playerTeam.Count; i++)
        {
            CharacterBase player = playerTeam[i];

            if (player == null)
                continue;

            // 配置
            if (i < playerPositions.Length && playerPositions[i] != null)
            {
                player.transform.position = playerPositions[i].position;
            }
            else
            {
                Debug.LogWarning($"PlayerPos{i + 1} が設定されていません");
            }

            // SelectSceneから来た場合
            if (selected != null &&
                selected.Length > i &&
                selected[i] != null)
            {
                player.Initialize(selected[i]);

                if (i < playerIcons.Length && playerIcons[i] != null)
                {
                    playerIcons[i].sprite =
                        selected[i].CharacterIconSprite;
                }


                Debug.Log(
                    $"[BattleManager] 選択キャラ適用 : {selected[i].CharacterName}"
                );
            }
            // BattleScene直起動
            else
            {
                if (player.Data != null)
                {
                    player.Initialize(player.Data);

                    if (i < playerIcons.Length && playerIcons[i] != null)
                    {
                        playerIcons[i].sprite =
                            player.Data.CharacterIconSprite;
                    }

                    Debug.Log(
                        $"[BattleManager] デフォルトキャラ適用 : {player.Data.CharacterName}"
                    );
                }
                else
                {
                    Debug.LogWarning(
                        $"Player {i} に CharacterData がありません"
                    );
                }
            }
        }
    }

    /// <summary>
    /// 敵チーム初期化
    /// </summary>
    private void SetupEnemyTeam()
    {
        for (int i = 0; i < enemyTeam.Count; i++)
        {
            CharacterBase enemy = enemyTeam[i];

            if (enemy == null)
                continue;

            if (i < enemyPositions.Length && enemyPositions[i] != null)
            {
                enemy.transform.position = enemyPositions[i].position;
            }
            else
            {
                Debug.LogWarning($"EnemyPos{i + 1} が設定されていません");
            }

            if (enemy.Data != null)
            {
                enemy.Initialize(enemy.Data);

                if (i < enemyIcons.Length && enemyIcons[i] != null)
                {
                    enemyIcons[i].sprite =
                        enemy.Data.CharacterIconSprite;
                }

                Debug.Log(
                    $"[BattleManager] 敵配置 : {enemy.Data.CharacterName}"
                );
            }
            else
            {
                Debug.LogWarning(
                    $"Enemy {i} に CharacterData がありません"
                );
            }
        }
    }

    #endregion

    #region EnemyAttack

    private void UpdateEnemyAttackTimer()
    {
        foreach (CharacterBase enemy in enemyTeam)
        {
            if (enemy == null)
                continue;

            if (!enemy.IsAlive)
                continue;

            enemy.UpdateAttackTimer(Time.deltaTime);

            if (!enemy.IsReadyToAttack())
                continue;

            CharacterBase target =
                GetRandomAliveCharacter(playerTeam);


            if (target == null)
                return;

            Debug.Log(
                $"{enemy.Name} -> {target.Name} 攻撃"
            );

            enemy.AttackTarget(target, 0);

            enemy.ResetAttackTimer();

            CheckBattleResult();
        }
    }

    #endregion

    #region SelectTarget

    private void UpdateTargetVisual()
    {
        for (int i = 0; i < selectTargets.Length; i++)
        {
            if (selectTargets[i] == null)
                continue;

            bool visible =
                i == currentTargetIndex &&
                i < enemyTeam.Count &&
                enemyTeam[i] != null &&
                enemyTeam[i].IsAlive;

            Color c =
                selectTargets[i].color;

            c.a =
                visible
                ? 210f / 255f
                : 0f;

            selectTargets[i].color = c;
        }
    }

    private void HandleTargetSelection()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos =
            Camera.main.ScreenToWorldPoint(
                Mouse.current.position.ReadValue());

        RaycastHit2D hit =
            Physics2D.Raycast(
                mousePos,
                Vector2.zero);

        if (!hit.collider)
            return;

        for (int i = 0; i < selectTargets.Length; i++)
        {
            if (selectTargets[i] == null)
                continue;

            if (hit.collider.gameObject !=
                selectTargets[i].gameObject)
                continue;

            if (i >= enemyTeam.Count)
                return;

            if (enemyTeam[i] == null)
                return;

            if (!enemyTeam[i].IsAlive)
                return;

            currentTargetIndex = i;

            UpdateTargetVisual();

            Debug.Log(
                $"ターゲット変更 : {enemyTeam[i].Name}");

            break;
        }
    }

    private void SelectNextAliveEnemy()
    {
        int startIndex =
            currentTargetIndex;

        for (int offset = 1;
            offset <= enemyTeam.Count;
            offset++)
        {
            int nextIndex =
                (startIndex + offset)
                % enemyTeam.Count;

            CharacterBase target =
                enemyTeam[nextIndex];

            if (target != null &&
                target.IsAlive)
            {
                currentTargetIndex =
                    nextIndex;

                UpdateTargetVisual();

                Debug.Log(
                    $"ターゲット自動変更 : {target.Name}");

                return;
            }
        }

        Debug.Log(
            "生存敵なし");
    }

    #endregion

    #region PuzzleAttack

    /// <summary>
    /// PuzzleSystemから呼ばれる
    /// </summary>
    public void OnDropCleared(
        int clearedType,
        int currentCombo
    )
    {
        if (isBattleOver)
            return;

        float comboMultiplier =
            CalculateComboMultiplier(currentCombo);

        // ==========================================
        // ▼ 属性 5（回復ドロップ）が揃った場合の処理
        // ==========================================
        if (clearedType == 5)
        {
            Debug.Log($"[BattleManager] 回復ドロップ (5) が揃いました (コンボ: {currentCombo})");

            foreach (CharacterBase player in playerTeam)
            {
                if (player == null || !player.IsAlive)
                    continue;

                int healAmount = player.HealingPower;

                player.Heal(healAmount);

                Debug.Log($"{player.Name} が {healAmount} 回復しました。（現在HP: {player.CurrentHP}/{player.MaxHP}）");
            }

            CheckBattleResult();
            return;
        }
        // ==========================================

        // 攻撃処理
        CharacterBase targetEnemy =
            GetCurrentTargetEnemy();

        if (targetEnemy == null)
            return;

        List<CharacterBase> attackers =
            playerTeam.FindAll(c =>
                c != null &&
                c.IsAlive &&
                (
                    c.MainElementType == clearedType ||
                    c.SubElementType == clearedType
                )
            );

        if (attackers.Count == 0)
            return;

        foreach (CharacterBase player in attackers)
        {
            if (targetEnemy == null)
                break;

            int bonus =
                Mathf.RoundToInt(
                    player.Attack * (comboMultiplier - 1f)
                );

            int totalDamage =
                player.Attack + bonus;

            Debug.Log(
                $"{player.Name} が {targetEnemy.Name} に {totalDamage} ダメージ"
            );

            player.AttackTarget(targetEnemy, bonus);
        }

        CheckBattleResult();
    }

    #endregion

    #region BattleResult

    public void CheckBattleState()
    {
        CheckBattleResult();
    }

    private void CheckBattleResult()
    {
        if (isBattleOver)
            return;

        if (IsAllDead(enemyTeam))
        {
            EndBattle(true);
        }
        else if (IsAllDead(playerTeam))
        {
            EndBattle(false);
        }
    }

    private void EndBattle(bool isWin)
    {
        isBattleOver = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.IsWin = isWin;
            GameManager.Instance.ChangeScene("ResultScene");
        }
    }

    #endregion

    #region Utility

    private CharacterBase GetFirstAliveCharacter(
        List<CharacterBase> team
    )
    {
        return team.Find(c =>
            c != null &&
            c.IsAlive
        );
    }

    private bool IsAllDead(
        List<CharacterBase> team
    )
    {
        return team.FindAll(c =>
            c != null &&
            c.IsAlive
        ).Count == 0;
    }

    private float CalculateComboMultiplier(
        int combo
    )
    {
        if (combo <= 1) return 1.0f;
        if (combo == 2) return 1.2f;
        if (combo == 3) return 1.3f;
        if (combo == 4) return 1.4f;
        if (combo == 5) return 1.5f;
        if (combo >= 10) return 2.0f;

        return 1.5f + (combo - 5) * 0.1f;
    }

    #endregion

    void TogglePause()
    {
        if (optionWindow == null) return;

        // ポーズ状態を反転させる
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0.0f;
            optionWindow.Open();
        }
        else
        {
            Time.timeScale = 1.0f;
            optionWindow.Close();
        }
    }

    #region DeathEvent

    public void OnCharacterDead(
        CharacterBase deadCharacter)
    {
        if (deadCharacter == null)
            return;

        // 敵が死んだ場合
        if (enemyTeam.Contains(deadCharacter))
        {
            Debug.Log(
                $"敵死亡 : {deadCharacter.Name}");

            // 現在選択中の敵だったら
            if (currentTargetIndex < enemyTeam.Count &&
                enemyTeam[currentTargetIndex] ==
                deadCharacter)
            {
                SelectNextAliveEnemy();
            }
        }

        // プレイヤー死亡
        if (playerTeam.Contains(deadCharacter))
        {
            Debug.Log(
                $"味方死亡 : {deadCharacter.Name}");
        }
    }

    #endregion
}