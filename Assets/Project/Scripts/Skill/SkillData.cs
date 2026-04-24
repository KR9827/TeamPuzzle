using UnityEngine;

[CreateAssetMenu(fileName = "Skill", menuName = "Skill/SkillData")]
public abstract class SkillData : ScriptableObject
{
    public int Id;
    public string skillName;
    public string description;

    public int cost;

    public abstract void Execute(CharacterBase user, CharacterBase target);
}