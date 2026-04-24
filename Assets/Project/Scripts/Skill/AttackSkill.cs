using UnityEngine;

[CreateAssetMenu(menuName = "Skill/AttackSkill")]
public class AttackSkill : SkillData
{
    public int power;

    public override void Execute(CharacterBase user, CharacterBase target)
    {
        target.CurrentHP -= user.Attack + power;
    }
}
