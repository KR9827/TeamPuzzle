using System.Collections;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.InputSystem.Utilities;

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

    // Sprite演出系 
    private SpriteRenderer spriteRenderer;
    private Coroutine spriteCoroutine;
    private Coroutine hitEffectCoroutine;

    private Color defaultColor = Color.white;

    [Header("Sprite変更時間")]
    public float attackSpriteDuration = 0.3f;
    public float damageSpriteDuration = 0.3f;

    [Header("攻撃演出")]
    [SerializeField] private float attackMoveDistance = 0.8f;
    [SerializeField] private float attackMoveTime = 0.08f;

    [Header("被弾演出")]
    [SerializeField] private float hitShakeDistance = 0.12f;
    [SerializeField] private float hitShakeDuration = 0.15f;

    [Header("SE")]
    [SerializeField] private AudioSource audioSource;

    [Header("属性フレーム")]
    [SerializeField] private ElementFrame elementFrame; // インスペクターからアタッチ、または自動取得

#region Awake

    void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

#endregion


#region Initialize

    public void Initialize(CharacterData data)
    {
        Data = data;

        Id = data.Id;
        Name = data.CharacterName;

        MaxHP = data.MaxHP;
        CurrentHP = MaxHP; // 初期HPは最大HPに設定

        Attack = data.Attack;
        HealingPower = data.HealingPower;

        ActiveSkill = data.ActiveSkill;
        PassiveSkill = data.PassiveSkill;

        MainElementType = data.MainElementType;
        SubElementType = data.SubElementType;

        IsAlive = true;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            defaultColor = spriteRenderer.color;
        }

        if (spriteRenderer != null && data.CharacterBattleSprite != null)
        {
            spriteRenderer.sprite = data.CharacterBattleSprite;
        }

        // --- 属性フレームの色を更新 ---
        if (elementFrame == null)
        {
            // アサインされていない場合は自身または子階層から自動取得を試みる
            elementFrame = GetComponentInChildren<ElementFrame>();
        }

        if (elementFrame != null)
        {
            elementFrame.UpdateFrames(data);
        }
        else
        {
            Debug.LogWarning($"[{Name}] ElementFrameがアタッチされていません。");
        }
        // ------------------------------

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

        // SEの再生
        PlayDamageSE();

        if (hitEffectCoroutine != null)
        {
            StopCoroutine(hitEffectCoroutine);
        }

        hitEffectCoroutine =
            StartCoroutine(HitEffectRoutine());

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

    private IEnumerator HitEffectRoutine()
    {
        if (spriteRenderer == null)
            yield break;

        Vector3 startPos =
            transform.position;

        spriteRenderer.color =
            new Color(
                1f,
                0.3f,
                0.3f,
                1f);

        float elapsed = 0f;

        while (elapsed < hitShakeDuration)
        {
            elapsed += Time.deltaTime;

            float offset =
                Mathf.Sin(
                    elapsed * 80f)
                * hitShakeDistance;

            transform.position =
                startPos +
                Vector3.right *
                offset;

            yield return null;
        }

        transform.position =
            startPos;

        spriteRenderer.color =
            defaultColor;

        hitEffectCoroutine = null;
    }

#endregion

#region Attack
    //------------------------------------------------
    // 攻撃
    //------------------------------------------------

    public void AttackTarget(CharacterBase target, int bonusPower)
    {
        if (!IsAlive)
            return;

        StartCoroutine(AttackRoutine(target, bonusPower));
    }

    public int CalculateDamage(
        int bonusPower)
    {
        return Attack + bonusPower;
    }

    private IEnumerator AttackRoutine(
        CharacterBase target,
        int bonusPower)
    {
        // SEの再生
        PlayAttackSE();
        
        PlayAttackSprite();

        yield return StartCoroutine(
            AttackMoveRoutine());

        int damage =
            CalculateDamage(
                bonusPower);

        target.TakeDamage(damage);

        
    }

    private IEnumerator AttackMoveRoutine()
    {
        Vector3 startPos =
            transform.position;

        bool isPlayer =
            transform.position.x < 0f;

        float direction =
            isPlayer ? 1f : -1f;

        Vector3 targetPos =
            startPos +
            Vector3.right *
            attackMoveDistance *
            direction;

        float timer = 0f;

        while (timer < attackMoveTime)
        {
            timer += Time.deltaTime;

            transform.position =
                Vector3.Lerp(
                    startPos,
                    targetPos,
                    timer /
                    attackMoveTime);

            yield return null;
        }

        timer = 0f;

        while (timer < attackMoveTime)
        {
            timer += Time.deltaTime;

            transform.position =
                Vector3.Lerp(
                    targetPos,
                    startPos,
                    timer /
                    attackMoveTime);

            yield return null;
        }

        transform.position = startPos;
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
            attackTimerText.gameObject.SetActive(false);
        }

        BattleManager battle =
            FindFirstObjectByType<BattleManager>();

        if (battle != null)
        {
            // 死亡通知
            battle.OnCharacterDead(this);

            // 勝敗判定
            battle.CheckBattleState();
        }
    }

    #endregion

#region SE

    void PlayAttackSE()
    {
        if (!Data || !Data.AttackSE || !audioSource) return;

        audioSource.PlayOneShot(Data.AttackSE);
    }

    void PlayDamageSE()
    {
        if (!Data || !Data.DamageSE || !audioSource) return;

        audioSource.PlayOneShot(Data.DamageSE);
    }

#endregion

}

