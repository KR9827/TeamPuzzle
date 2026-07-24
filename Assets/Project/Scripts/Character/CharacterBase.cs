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

    [Header("UI")]
    public TMPro.TextMeshProUGUI atkText; // 攻撃力表示用
    public TMPro.TextMeshProUGUI skillText; // スキルカウント表示用
    public TMPro.TextMeshProUGUI hpText;  // HP表示用
    public Transform hpBar;          // HPバー
    

    private float hpBarMaxScaleX = 1.296f;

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

        UpdateHPUI(); // ★
    }

    // スキルを使う関数
    public void UseSkill(CharacterBase target)
    {
        if (!IsAlive) return;
        if (ActiveSkill == null) return;
        if (target == null) return;

        ActiveSkill.Execute(this, target);
    }

    // ダメージを食らってHPを減らす関数
    public void TakeDamage(int damage)
    {
        if (!IsAlive)
        {
            Debug.Log($"[CharacterBase] {Name} はすでに死亡しているためダメージ無効");
            return;
        }

        Debug.Log($"[CharacterBase] {Name} が {damage} ダメージを受けた！");

        CurrentHP -= damage;

        if (CurrentHP < 0) CurrentHP = 0;

        Debug.Log($"[CharacterBase] {Name} の現在HP: {CurrentHP}");

        CheckAlive();

        UpdateHPUI(); // ★
    }



    private void UpdateHPUI() // ★
    {
        // ATKテキスト更新
        if (atkText != null)
            atkText.text = $"ATK: {Attack}";
        // スキルカウントテキスト更新
        if (skillText != null){ // 仮
        }
        // HPテキスト更新
        if (hpText != null)
            hpText.text = $"HP: {CurrentHP}";

        // HPバー更新（左端固定で縮む）
        if (hpBar != null)
        {
            float ratio = (float)CurrentHP / MaxHP;
            float newScaleX = hpBarMaxScaleX * ratio;

            Vector3 s = hpBar.localScale;
            s.x = newScaleX;
            hpBar.localScale = s;
        }
    }



    // 回復したらHPを増やす関数
    public void Heal(int amount)
    {
        if (!IsAlive) return;

        CurrentHP += amount;

        if (CurrentHP > MaxHP)
        {
            CurrentHP = MaxHP;
    
        }
        
        UpdateHPUI(); // ★
    }

    // パズルから受け取って敵に攻撃する関数
    public void AttackTarget(CharacterBase target, int bonusPower)
    {
        if (!IsAlive) return;

        int damage = CalculateDamage(bonusPower);
        target.TakeDamage(damage);
    }

    // ダメージ計算用関数
    public int CalculateDamage(int bonusPower)
    {
        return Attack + bonusPower;
    }

    // 死んだかチェックする関数
    private void CheckAlive()
    {
        if (CurrentHP <= 0)
        {
            CurrentHP = 0;
            IsAlive = false;
            Debug.Log($"[CharacterBase] {Name} が倒れた！");

            // ★ 画面上から消す
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.enabled = false;
    }
    }
}
