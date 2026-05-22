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
            if (targetPlayer == null) break;

            Debug.Log($"{enemy.Name}がこちらを攻撃！");
            enemy.AttackTarget(targetPlayer, 0);
        }

        // 攻撃後の生存チェック
        CheckBattleResult();
    }

    /// <summary>
    /// パズルでドロップがそろって消えた瞬間に、PuzzleSystemから呼ばれる
    /// </summary>
    /// <param name="clearedType">　消えたドロップの属性　</param>
    /// <param name="currentCombo">　今のコンボ数　</param>
    public void OnDropCleared(int clearedType, int currentCombo)
    {
        if (isBattleOver) return;

        // 消えたドロップの属性と一致する、生存しているプレイヤーキャラを探す
        List<CharacterBase> attackers = playerTeam.FindAll(c => c != null && c.IsAlive && (c.MainElementType | c.SubElementType) == clearedType);

        if (attackers.Count == 0) return;

        // コンボ倍率の計算（ここで？）
        float comboMultiplier = currentCombo / 10.0f;           // 仮

        // ターゲットの選定（生存している最初の敵を狙う）
        CharacterBase targetEnemy = GetFirstAliveCharacter(enemyTeam);
        if (targetEnemy == null) return;

        // 一致したキャラが一斉に攻撃
        foreach (var player in attackers)
        {
            int bonus = Mathf.RoundToInt(player.Attack * comboMultiplier);      // 仮
            player.AttackTarget(targetEnemy, bonus);

            Debug.Log($"{currentCombo}Combo {player.Name}の攻撃 {targetEnemy.Name}にダメージ");
        }

        // 攻撃のたびに勝敗をチェック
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