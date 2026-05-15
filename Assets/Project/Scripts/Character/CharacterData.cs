using System.Threading;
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

    // キャラの画像
    public Sprite CharacterBattleSprite;
    public Sprite CharacterIconSprite;
    public Sprite CharacterCutinSprite;
}
