using UnityEngine;



public class CharacterBase : MonoBehaviour
{
    public CharacterData Data;



    // 基本
    public int Id;
    public string Name;



    // ステータス
    public int MaxHP;
    public int CurrentHP;
    public int Attack;
    public int HealingPower;



    // スキル
    public SkillData ActiveSkill;
    public SkillData PassiveSkill;



    // 属性
    public int MainElementType;
    public int SubElementType;



    // 状態
    public bool IsAlive;



    // 敵の攻撃タイマー
    public float AttackTimer;
    public float AttackInterval;



    [Header("UI")]
    public TMPro.TextMeshProUGUI atkText; // 攻撃力表示用
    public TMPro.TextMeshProUGUI skillText; // スキルカウント表示用
    public TMPro.TextMeshProUGUI hpText;  // HP表示用
    public TMPro.TextMeshProUGUI attackTimerText; // 攻撃タイマー表示用
    public Transform hpBar;          // HPバー
    



    private float hpBarMaxScaleX = 1.737f;



    // 初期化関数
    public void Initialize(CharacterData data)
    {
        Data = data;



        Id = data.Id;
        Name = data.CharacterName;



        MaxHP = data.MaxHP;
        CurrentHP = MaxHP;
        Attack = data.Attack;
        HealingPower = data.HealingPower;



        ActiveSkill = data.ActiveSkill;
        PassiveSkill = data.PassiveSkill;



        MainElementType = data.MainElementType;
        SubElementType = data.SubElementType;



        IsAlive = true;



        // キャラのSprite反映
    var sr = GetComponent<SpriteRenderer>();
    if (sr != null && data.CharacterBattleSprite != null)
    {
        sr.sprite = data.CharacterBattleSprite;
    }



    // HPバー更新
    UpdateHPUI();



    // 敵攻撃タイマー
    if (data.AttackInterval > 0)
    {
        AttackInterval = data.AttackInterval;
        AttackTimer = AttackInterval;
    }
    }



    // 敵攻撃タイマー更新
    public void UpdateAttackTimer(float deltaTime)
    {
        if (!IsAlive) return;
        if (AttackInterval <= 0) return;



        AttackTimer -= deltaTime;
        if (AttackTimer < 0f) AttackTimer = 0f;



        UpdateAttackTimerUI();
    }



    // 攻撃可能かどうか
    public bool IsReadyToAttack()
    {
        if (AttackInterval <= 0) return false;
        return AttackTimer <= 0f;
    }



    // 攻撃後にタイマーをリセット
    public void ResetAttackTimer()
    {
        if (AttackInterval <= 0) return;
        AttackTimer = AttackInterval;
        UpdateAttackTimerUI();
    }



    // 攻撃タイマー UI 更新
    private void UpdateAttackTimerUI()
    {
        if (attackTimerText != null && AttackInterval > 0)
        {
            attackTimerText.text = $"{AttackTimer:F1}";
        }
    }



    // ダメージ処理
    public void TakeDamage(int damage)
    {
        if (!IsAlive) return;



        CurrentHP -= damage;
        if (CurrentHP < 0) CurrentHP = 0;



        CheckAlive();
        UpdateHPUI();
    }



    // HPバー 更新
    private void UpdateHPUI()
    {
        if (atkText != null)
            atkText.text = $"Atk:{Attack}";



        if (hpText != null)
            hpText.text = $"HP:{CurrentHP}";



        if (hpBar != null)
        {
            float ratio = (float)CurrentHP / MaxHP;
            float newScaleX = hpBarMaxScaleX * ratio;



            Vector3 s = hpBar.localScale;
            s.x = newScaleX;
            hpBar.localScale = s;
        }
    }



     // 回復処理
    public void Heal(int amount)
    {
        if (!IsAlive) return;



        CurrentHP += amount;
        if (CurrentHP > MaxHP) CurrentHP = MaxHP;



        UpdateHPUI();
    }



    // 攻撃処理
    public void AttackTarget(CharacterBase target, int bonusPower)
    {
        if (!IsAlive) return;



        int damage = CalculateDamage(bonusPower);
        target.TakeDamage(damage);
    }



    /// ダメージ計算
    public int CalculateDamage(int bonusPower)
    {
        return Attack + bonusPower;
    }



    // 生存チェック
    private void CheckAlive()
    {
        if (CurrentHP <= 0)
        {
            CurrentHP = 0;
            IsAlive = false;



            // キャラのSprite非表示
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.enabled = false;



            // 攻撃タイマー非表示
            if (attackTimerText != null)
            attackTimerText.gameObject.SetActive(false);
        }
    }
}