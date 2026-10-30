using System.Collections;
using UnityEngine;
using TMPro;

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

    // 敵攻撃タイマー
    public float AttackTimer;
    public float AttackInterval;

    [Header("UI")]
    public TextMeshProUGUI atkText;
    public TextMeshProUGUI skillText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI attackTimerText;
    public Transform hpBar;

    [Header("HPBar")]
    private float hpBarMaxScaleX = 1.737f;

    // Sprite関連
    private SpriteRenderer spriteRenderer;
    private Coroutine spriteCoroutine;

    [Header("Sprite演出時間")]
    public float attackSpriteDuration = 0.3f;
    public float damageSpriteDuration = 0.3f;

#region Initialize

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

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null &&
            data.CharacterBattleSprite != null)
        {
            spriteRenderer.sprite =
                data.CharacterBattleSprite;
        }

        UpdateHPUI();

        if (data.AttackInterval > 0)
        {
            AttackInterval = data.AttackInterval;
            AttackTimer = AttackInterval;
        }
    }

#endregion

#region Enemy Atk Timer
    //------------------------------------------------
    // 攻撃タイマー
    //------------------------------------------------

    public void UpdateAttackTimer(float deltaTime)
    {
        if (!IsAlive) return;
        if (AttackInterval <= 0) return;

        AttackTimer -= deltaTime;

        if (AttackTimer < 0)
            AttackTimer = 0;

        UpdateAttackTimerUI();
    }

    public bool IsReadyToAttack()
    {
        if (AttackInterval <= 0)
            return false;

        return AttackTimer <= 0;
    }

    public void ResetAttackTimer()
    {
        if (AttackInterval <= 0)
            return;

        AttackTimer = AttackInterval;

        UpdateAttackTimerUI();
    }

    private void UpdateAttackTimerUI()
    {
        if (attackTimerText != null &&
            AttackInterval > 0)
        {
            attackTimerText.text =
                $"{AttackTimer:F1}";
        }
    }

#endregion

#region Damage & Heal
    //------------------------------------------------
    // ダメージ
    //------------------------------------------------

    public void TakeDamage(int damage)
    {
        if (!IsAlive) return;

        CurrentHP -= damage;

        if (CurrentHP < 0)
            CurrentHP = 0;

        PlayDamageSprite();

        CheckAlive();
        UpdateHPUI();
    }

    //------------------------------------------------
    // 回復
    //------------------------------------------------

    public void Heal(int amount)
    {
        if (!IsAlive) return;

        CurrentHP += amount;

        if (CurrentHP > MaxHP)
            CurrentHP = MaxHP;

        UpdateHPUI();
    }

#endregion

#region Attack
    //------------------------------------------------
    // 攻撃
    //------------------------------------------------

    public void AttackTarget(
        CharacterBase target,
        int bonusPower)
    {
        if (!IsAlive) return;

        PlayAttackSprite();

        int damage =
            CalculateDamage(bonusPower);

        target.TakeDamage(damage);
    }

    public int CalculateDamage(
        int bonusPower)
    {
        return Attack + bonusPower;
    }

#endregion

#region Sprite Change
    //------------------------------------------------
    // Sprite演出
    //------------------------------------------------

    private void PlayAttackSprite()
    {
        Debug.Log($"{name} AttackSprite開始");

        if (Data == null)
        {
            Debug.Log("Data null");
            return;
        }

        if (Data.CharacterAttackSprite == null)
        {
            Debug.Log("Attack Sprite null");
            return;
        }

        StartSpriteAnimation(
            Data.CharacterAttackSprite,
            attackSpriteDuration);
    }


    private void PlayDamageSprite()
    {
        if (Data == null) return;

        if (Data.CharacterDamageSprite == null)
            return;

        StartSpriteAnimation(
            Data.CharacterDamageSprite,
            damageSpriteDuration);
    }

    private void StartSpriteAnimation(
        Sprite targetSprite,
        float duration)
    {
        if (spriteRenderer == null)
            return;

        if (spriteCoroutine != null)
        {
            StopCoroutine(spriteCoroutine);
        }

        spriteCoroutine =
            StartCoroutine(
                ChangeSpriteRoutine(
                    targetSprite,
                    duration));
    }

    private IEnumerator ChangeSpriteRoutine(
        Sprite tempSprite,
        float duration)
    {
        spriteRenderer.sprite = tempSprite;

        yield return new WaitForSeconds(duration);

        if (IsAlive &&
            Data != null &&
            Data.CharacterBattleSprite != null)
        {
            spriteRenderer.sprite =
                Data.CharacterBattleSprite;
        }

        spriteCoroutine = null;
    }

#endregion

#region HPUI
    //------------------------------------------------
    // UI
    //------------------------------------------------

    private void UpdateHPUI()
    {
        if (atkText != null)
            atkText.text = $"Atk:{Attack}";

        if (hpText != null)
            hpText.text = $"HP:{CurrentHP}";

        if (hpBar != null)
        {
            float ratio =
                (float)CurrentHP /
                MaxHP;

            float newScaleX =
                hpBarMaxScaleX * ratio;

            Vector3 s =
                hpBar.localScale;

            s.x = newScaleX;

            hpBar.localScale = s;
        }
    }

#endregion

#region Die
    //------------------------------------------------
    // 死亡
    //------------------------------------------------

    private void CheckAlive()
    {
        if (CurrentHP > 0)
            return;

        CurrentHP = 0;
        IsAlive = false;

        if (spriteCoroutine != null)
        {
            StopCoroutine(spriteCoroutine);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        if (attackTimerText != null)
        {
            attackTimerText.gameObject
                .SetActive(false);
        }
    }

    #endregion
}