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
    [Header("チーム（最大3体）")]
    [SerializeField] private List<CharacterBase> playerTeam = new List<CharacterBase>();
    [SerializeField] private List<CharacterBase> enemyTeam = new List<CharacterBase>();

    [Header("プレハブ生成用")]
    [SerializeField] private GameObject characterPrefab;            // characterBaseがアタッチされたプレファブ
    [SerializeField] private Transform[] playerSpawnPosition;       // プレイヤーを表示する位置

    [Header("敵の攻撃設定")]
    public float attackIntervalSeconds = 5.0f;          // 敵が攻撃する周期
    private float enemyAttackTimer = 0f;

    private bool isBattleOver = false;                  // 戦闘終了してるかどうか

    private void Start()
    {
        // 敵の初期化
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager が存在しません");
            return;
        }
                
        // プレイヤーの初期化（編成画面で選択したキャラを渡す）
        SetupPlayerTeam();

        //foreach (var player in playerTeam)// ★
        //{
        //    player.Initialize(player.Data);
        //}

        // ゲーム開始時はタイマーをリセットする
        enemyAttackTimer = attackIntervalSeconds;
    }

    /// <summary>
    /// GameManagerから編成したキャラのデータをもらって、生成する
    /// </summary>
    private void SetupPlayerTeam()
    {
        // GameManager が存在しない
        if (GameManager.Instance == null)
        {
            Debug.LogError("[BattleManager] GameManager.Instance が null");
            return;
        }

        // 配列そのものが null
        if (GameManager.Instance.SelectedCharacters == null)
        {
            Debug.LogError("[BattleManager] SelectedCharacters が null");
            return;
        }

        CharacterData[] selected = GameManager.Instance.SelectedCharacters;

        // 配列が3つ未満なら防御
        if (selected.Length < 3)
        {
            Debug.LogError("[BattleManager] SelectedCharacters のサイズが不正");
            return;
        }

        // キャラ生成
        for (int i = 0; i < selected.Length; i++)
        {
            if (selected[i] == null) continue;

            Vector2 spawnPos =
                (i < playerSpawnPosition.Length && playerSpawnPosition[i] != null)
                ? playerSpawnPosition[i].position
                : transform.position;

            GameObject obj = Instantiate(characterPrefab, spawnPos, Quaternion.identity, transform);
            CharacterBase chara = obj.GetComponent<CharacterBase>();

            if (chara != null)
            {
                chara.Initialize(selected[i]);

                var sr = obj.GetComponent<SpriteRenderer>();
                if (sr != null && selected[i].CharacterBattleSprite != null)
                {
                    sr.sprite = selected[i].CharacterBattleSprite;
                }

                playerTeam.Add(chara);
            }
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
    public void OnDropCleared(int clearedType, int currentCombo)
    {
        {
            Debug.Log($"[BattleManager] OnDropCleared: 属性={clearedType}, コンボ={currentCombo}");

            if (isBattleOver)
            {
                Debug.Log("[BattleManager] 戦闘終了済み → 攻撃無効");
                return;
            }

            // 生存している敵を取得
            CharacterBase targetEnemy = GetFirstAliveCharacter(enemyTeam);
            if (targetEnemy == null)
            {
                Debug.Log("[BattleManager] 敵がいない or 全員死亡 → 攻撃なし");
                return;
            }

            // 属性一致キャラを抽出
            List<CharacterBase> attackers = playerTeam.FindAll(c =>
                c != null &&
                c.IsAlive &&
                (c.MainElementType == clearedType || c.SubElementType == clearedType)
            );

            if (attackers.Count == 0)
            {
                Debug.Log("[BattleManager] 属性一致キャラなし → 攻撃なし");
                return;
            }

            // コンボ倍率計算
            float comboMultiplier = CalculateComboMultiplier(currentCombo);
            Debug.Log($"[BattleManager] コンボ倍率 = {comboMultiplier}");

            // 全員攻撃
            foreach (var player in attackers)
            {
                int bonus = Mathf.RoundToInt(player.Attack * (comboMultiplier - 1f)); // 追加ダメージ
                int totalDamage = player.Attack + bonus;

                Debug.Log($"[BattleManager] {player.Name} が攻撃！ ATK={player.Attack}, ボーナス={bonus}, 合計={totalDamage}");

                targetEnemy.TakeDamage(totalDamage);

                Debug.Log($"[BattleManager] → {targetEnemy.Name} の残りHP: {targetEnemy.CurrentHP}");

                if (!targetEnemy.IsAlive)
                    break; // 敵が倒れたら攻撃終了
            }

            CheckBattleResult();
        }
    }

    /// <summary>
    /// コンボ倍率を計算する
    /// </summary>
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

    /** ヘルパー関数 */
    ///  生存してるキャラを探す
    private CharacterBase GetFirstAliveCharacter(List<CharacterBase> team)
    {
        return team.Find(c => c != null && c.IsAlive);
    }

    /// <summary>
    /// チームのキャラが全滅してるか確認する
    /// </summary>
    /// <param name="team"> 敵か味方のチーム </param>
    /// <returns></returns>
    private bool IsAllDead(List<CharacterBase> team)
    {
        return team.FindAll(c => c != null && c.IsAlive).Count == 0;
    }
}