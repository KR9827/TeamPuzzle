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
        }
    }
}
