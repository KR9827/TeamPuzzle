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
    public Sprite CharacterDamageSprite;

    // 属性（0：赤、1：青、2：緑、3：黄色、4：紫、5：回復、6：なし）
    public int MainElementType;
    public int SubElementType;

    // 敵キャラ固有の攻撃間隔（秒）
    // 味方は書き込まない
    public float AttackInterval = 5.0f;
}
