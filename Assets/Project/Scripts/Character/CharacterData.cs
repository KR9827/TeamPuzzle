using UnityEngine;

[CreateAssetMenu(menuName = "Character/CharacterData")]
public class CharacterData : ScriptableObject
{
    // 基本
    public int Id;
    public string CharacterName;

    // ステータス
    public int MaxHP;
    public int Attack;
    public int HealingPower;

    // スキル
    public SkillData ActiveSkill;
    public SkillData PassiveSkill;

    // Sprite
    public Sprite CharacterBattleSprite;
    public Sprite CharacterIconSprite;
    public Sprite CharacterCutinSprite;

    // 追加
    public Sprite CharacterAttackSprite;
    public Sprite CharacterDamageSprite;

    // 属性
    public int MainElementType;
    public int SubElementType;

    // 敵専用
    public float AttackInterval = 5.0f;

    // 攻撃用SE
    public AudioClip AttackSE;
    // 被弾用SE
    public AudioClip DamageSE;
}