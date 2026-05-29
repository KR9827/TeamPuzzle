using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TextCore.Text;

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
    [Header("チーム（最大3体）")]
    [SerializeField] private List<CharacterBase> playerTeam = new List<CharacterBase>();
    [SerializeField] private List<CharacterBase> enemyTeam = new List<CharacterBase>();

    [Header("敵の攻撃設定")]
    public float attackIntervalSeconds = 5.0f;          // 敵が攻撃する周期
    private float enemyAttackTimer = 0f;

    private bool isBattleOver = false;                  // 戦闘終了してるかどうか

    private void Start()
    {
        // ゲーム開始時はタイマーをリセットする
        enemyAttackTimer = attackIntervalSeconds;

        foreach (var enemy in enemyTeam)// ★
        {
            enemy.Initialize(enemy.Data);
        }
        
        foreach (var player in playerTeam)// ★
        {
            player.Initialize(player.Data);
        }
    }

    private void Update()
    {
        if (isBattleOver) return;

        // 敵の攻撃タイマーをリアルタイムで進める
        UpdateEnemyAttackTimer();
    }

    /// <summary>
    /// 敵の攻撃タイマーを更新する
    /// </summary>
    private void UpdateEnemyAttackTimer()
    {
        enemyAttackTimer -= Time.deltaTime;

        if (enemyAttackTimer <= 0f)
        {
            // タイマーが0になったら生存してる敵が攻撃する
            ExecuteEnemyGroupAttack();

            // タイマーをリセット
            enemyAttackTimer = attackIntervalSeconds;
        }
    }

    /// <summary>
    /// 敵全体の自動攻撃処理
    /// </summary>
    private void ExecuteEnemyGroupAttack()
    {
        Debug.Log("敵の攻撃開始");

        foreach (var enemy in enemyTeam)
        {
            if (enemy == null || !enemy.IsAlive) continue;

            // ターゲット（生存している最初のプレイヤー）を選定
            CharacterBase targetPlayer = GetFirstAliveCharacter(playerTeam);
            if (targetPlayer == null)
            {
                Debug.Log("[BattleManager] プレイヤー全滅 → 敵攻撃中断");
                break;
            }

            Debug.Log($"[BattleManager] {enemy.Name} が {targetPlayer.Name} を攻撃！");
            enemy.AttackTarget(targetPlayer, 0);

            Debug.Log($"[BattleManager] → {targetPlayer.Name} の残りHP: {targetPlayer.CurrentHP}");
        }

        // 攻撃後の生存チェック
        CheckBattleResult();
    }

    /// <summary>
    /// パズルでドロップがそろって消えた瞬間に、PuzzleSystemから呼ばれる
    /// </summary>
    /// <param name="clearedType">　消えたドロップの属性　</param>
    /// <param name="currentCombo">　今のコンボ数　</param>
    public void OnDropCleared(int clearedType, int currentCombo) // ★
    {
        /*
        if (isBattleOver)
        {
            Debug.Log("[BattleManager] 戦闘終了済み → 攻撃無効");
            return;
        }

        Debug.Log($"[BattleManager] パズルから通知: 属性={clearedType}, コンボ={currentCombo}");

        // 消えたドロップの属性と一致する、生存しているプレイヤーキャラを探す
        List<CharacterBase> attackers = playerTeam.FindAll(c => c != null && c.IsAlive && (c.MainElementType | c.SubElementType) == clearedType);
        Debug.Log($"[BattleManager] 属性一致キャラ数: {attackers.Count}");

        if (attackers.Count == 0)
        {
            Debug.Log("[BattleManager] 一致キャラなし → 攻撃なし");
            return;
        }

        // ターゲットの選定（生存している最初の敵を狙う）
        CharacterBase targetEnemy = GetFirstAliveCharacter(enemyTeam);
        if (targetEnemy == null)
        {
            Debug.Log("[BattleManager] 敵全滅 → 攻撃不要");
            return;
        }
        Debug.Log($"[BattleManager] 攻撃対象: {targetEnemy.Name}");

        // コンボ倍率の計算（ここで？）
        float comboMultiplier = currentCombo / 10.0f;           // 仮
        Debug.Log($"[BattleManager] コンボ倍率: {comboMultiplier}");

        // 一致したキャラが一斉に攻撃
        foreach (var player in attackers)
        {
            int bonus = Mathf.RoundToInt(player.Attack * comboMultiplier);      // 仮
            Debug.Log($"[BattleManager] {player.Name} が攻撃！ 基本攻撃力={player.Attack}, ボーナス={bonus}");                              
            player.AttackTarget(targetEnemy, bonus);

            Debug.Log($"[BattleManager] → {targetEnemy.Name} の残りHP: {targetEnemy.CurrentHP}");
        }
        // 攻撃のたびに勝敗をチェック
        CheckBattleResult();
        */
        Debug.Log($"[BattleManager] OnDropCleared 呼び出し: type={clearedType}, combo={currentCombo}");

        if (isBattleOver)
        {
            Debug.Log("[BattleManager] 戦闘終了済み → 攻撃無効");
            return;
        }

        CharacterBase targetEnemy = GetFirstAliveCharacter(enemyTeam);
        if (targetEnemy == null)
        {
            Debug.Log("[BattleManager] 敵がいない or 全員死亡 → 攻撃なし");
            return;
        }

        int damage = 10;
        Debug.Log($"[BattleManager] {targetEnemy.Name} に {damage} ダメージを与える");

        targetEnemy.TakeDamage(damage);

        CheckBattleResult();
    }

    /// <summary>
    /// 勝敗を判定する
    /// </summary>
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

    /// <summary>
    /// 戦闘終了処理
    /// </summary>
    /// <param name="isWin"> 勝敗判定フラグ </param>
    private void EndBattle(bool isWin)
    {
        isBattleOver = true;
        GameManager.Instance.IsWin = isWin;
        GameManager.Instance.ChangeScene("ResultScene");
    }

    // ヘルパー関数
    private CharacterBase GetFirstAliveCharacter(List<CharacterBase> team)
    {
        return team.Find(c => c != null && c.IsAlive);
    }

    private bool IsAllDead(List<CharacterBase> team)
    {
        return team.FindAll(c => c != null && c.IsAlive).Count == 0;
    }
}