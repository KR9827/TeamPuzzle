using UnityEngine;
using UnityEngine.TextCore.Text;

public class CharacterBase : MonoBehaviour
{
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

    // 状態
    public bool IsAlive;

    // スキルを使う関数
    public void UseSkill(CharacterBase target)
    {
        if (ActiveSkill == null) return;

        ActiveSkill.Execute(this, target);
    }

    // ダメージを食らってHPを減らす関数
    public void TakeDamage(int damage)
    {
        CurrentHP -= damage;

        if (CurrentHP <= 0)
        {
            CurrentHP = 0;
            IsAlive = false;
        }
    }
}
