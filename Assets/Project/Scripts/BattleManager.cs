using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

/**
将来的にここで管理したいもの
・キャラのリスト管理
・攻撃の制御
・ターゲット選択
・勝敗判定
・パズルとの接続
などなど...
*/

public class BattleManager : MonoBehaviour
{
    [Header("プレイヤーキャラ")]
    [SerializeField] private List<CharacterBase> playerTeam = new List<CharacterBase>();
    [SerializeField] private Transform[] playerPositions; // PlPos1〜PlPos3

    [Header("敵キャラ")]
    [SerializeField] private List<CharacterBase> enemyTeam = new List<CharacterBase>();
    [SerializeField] private Transform[] enemyPositions; // EnPos1〜EnPos3

    private bool isBattleOver = false;

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("[BattleManager] GameManager が存在しません");
            return;
        }

        SetupPlayerTeam();
        SetupEnemyTeam();
    }

    // ============================
    // プレイヤーキャラのセットアップ
    // ============================
    private void SetupPlayerTeam()
    {
        CharacterData[] selected = GameManager.Instance.SelectedCharacters;

        for (int i = 0; i < playerTeam.Count; i++)
        {
            CharacterBase player = playerTeam[i];
            if (player == null) continue;

            // 位置を PlPos に移動
            if (i < playerPositions.Length && playerPositions[i] != null)
                player.transform.position = playerPositions[i].position;

            // SelectSceneと連動
            if (selected != null && selected.Length > i && selected[i] != null)
            {
                player.Initialize(selected[i]);
            }
            else
            {
                // ButtleSceneから始めた場合
                if (player.Data != null)
                {
                    player.Initialize(player.Data);
                }
                else
                {
                    Debug.LogWarning($"[BattleManager] Player {i} にデフォルトDataがありません");
                }
            }
        }
    }

    // ============================
    // 敵キャラのセットアップ
    // ============================
    private void SetupEnemyTeam()
    {
        for (int i = 0; i < enemyTeam.Count; i++)
        {
            CharacterBase enemy = enemyTeam[i];
            if (enemy == null) continue;

            // 位置を EnPos に移動
            if (i < enemyPositions.Length && enemyPositions[i] != null)
                enemy.transform.position = enemyPositions[i].position;

            // 敵は Scene に置いてある Data をそのまま使う
            if (enemy.Data != null)
            {
                enemy.Initialize(enemy.Data);
            }
            else
            {
                Debug.LogWarning($"[BattleManager] Enemy {i} に Data がありません");
            }
        }
    }

    private void Update()
    {
        if (isBattleOver) return;

        UpdateEnemyAttackTimer();
    }

    // ============================
    // 敵の攻撃タイマー処理
    // ============================
    private void UpdateEnemyAttackTimer()
    {
        foreach (var enemy in enemyTeam)
        {
            if (enemy == null || !enemy.IsAlive) continue;

            enemy.UpdateAttackTimer(Time.deltaTime);

            if (enemy.IsReadyToAttack())
            {
                CharacterBase target = GetFirstAliveCharacter(playerTeam);
                if (target == null) return;

                enemy.AttackTarget(target, 0);
                enemy.ResetAttackTimer();

                CheckBattleResult();
            }
        }
    }

    // ============================
    // パズル成立時の味方攻撃
    // ============================
    public void OnDropCleared(int clearedType, int currentCombo)
    {
        if (isBattleOver) return;

        CharacterBase targetEnemy = GetFirstAliveCharacter(enemyTeam);
        if (targetEnemy == null) return;

        List<CharacterBase> attackers = playerTeam.FindAll(c =>
            c != null &&
            c.IsAlive &&
            (c.MainElementType == clearedType || c.SubElementType == clearedType)
        );

        if (attackers.Count == 0) return;

        float comboMultiplier = CalculateComboMultiplier(currentCombo);

        foreach (var player in attackers)
        {
            int bonus = Mathf.RoundToInt(player.Attack * (comboMultiplier - 1f));
            int totalDamage = player.Attack + bonus;

            targetEnemy.TakeDamage(totalDamage);

            if (!targetEnemy.IsAlive)
                break;
        }

        CheckBattleResult();
    }

    // コンボ倍率を計算
    private float CalculateComboMultiplier(int combo)
    {
        if (combo <= 1) return 1.0f;
        if (combo == 2) return 1.2f;
        if (combo == 3) return 1.3f;
        if (combo == 4) return 1.4f;
        if (combo == 5) return 1.5f;
        if (combo >= 10) return 2.0f;

        return 1.5f + (combo - 5) * 0.1f;
    }

    // 勝敗を判定する
    private void CheckBattleResult()
    {
        if (isBattleOver) return;

        if (IsAllDead(enemyTeam))
        {
            EndBattle(true);
        }
        else if (IsAllDead(playerTeam))
        {
            EndBattle(false);
        }
    }

    // 戦闘終了処理
    private void EndBattle(bool isWin)
    {
        isBattleOver = true;
        GameManager.Instance.IsWin = isWin;
        GameManager.Instance.ChangeScene("ResultScene");
    }

    //  生存してるキャラを探す
    private CharacterBase GetFirstAliveCharacter(List<CharacterBase> team)
    {
        return team.Find(c => c != null && c.IsAlive);
    }

    // チームのキャラが全滅してるか確認する
    private bool IsAllDead(List<CharacterBase> team)
    {
        return team.FindAll(c => c != null && c.IsAlive).Count == 0;
    }
}
