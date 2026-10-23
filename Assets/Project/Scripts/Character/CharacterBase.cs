using System.Collections;
using UnityEngine;
using TMPro;

public class CharacterBase : MonoBehaviour
{
    #region Data

    public CharacterData Data;

    public int Id;
    public string Name;

    public int MaxHP;
    public int CurrentHP;
    public int Attack;
    public int HealingPower;

    public SkillData ActiveSkill;
    public SkillData PassiveSkill;

    public int MainElementType;
    public int SubElementType;

    public bool IsAlive;

    #endregion

    #region Enemy Attack Timer

    public float AttackTimer;
    public float AttackInterval;

    #endregion

    #region UI

    [Header("UI")]
    public TextMeshProUGUI atkText;
    public TextMeshProUGUI skillText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI attackTimerText;
    public Transform hpBar;

    private float hpBarMaxScaleX = 1.737f;

    #endregion

    #region Damage Effect

    private SpriteRenderer spriteRenderer;
    private Sprite normalSprite;
    private Coroutine damageCoroutine;

    #endregion

    //========================================================
    #region Initialize
    //========================================================

    public void Initialize(CharacterData data)
    {

    }

    #endregion

    //========================================================
    #region Attack Timer
    //========================================================

    public void UpdateAttackTimer(float deltaTime)
    {

    }

    public bool IsReadyToAttack()
    {
        return false;
    }

    public void ResetAttackTimer()
    {

    }

    private void UpdateAttackTimerUI()
    {

    }

    #endregion

    //========================================================
    #region Battle
    //========================================================

    public void TakeDamage(int damage)
    {

    }

    public void Heal(int amount)
    {

    }

    public void AttackTarget(CharacterBase target, int bonusPower)
    {

    }

    public int CalculateDamage(int bonusPower)
    {
        return 0;
    }

    #endregion

    //========================================================
    #region Damage Effect
    //========================================================

    private IEnumerator DamageEffect()
    {
        yield break;
    }

    #endregion

    //========================================================
    #region UI Update
    //========================================================

    private void UpdateHPUI()
    {

    }

    #endregion

    //========================================================
    #region Life Cycle
    //========================================================

    private void CheckAlive()
    {

    }

    #endregion
}