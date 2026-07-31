using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PartyEditManager : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Image[] slotImages;                // 上画面立ち絵表示用
    [SerializeField] private GameObject[] slotPlusIcons;        // 上画面「+」マーク
    [SerializeField] private Button StartBattleButton;          // 戦闘開始ボタン

    [Header("アイコン生成設定")]
    [SerializeField] private GameObject characterIconPrefab;    // 下画面リスト用のアイコンプレファブ
    [SerializeField] private Transform IconContainer;           // アイコンを並べる親オブジェクト

    [Header("全所有キャラデータ（テスト用）")]
    [SerializeField] private List<CharacterData> availableCharacters = new List<CharacterData>();


    // 現在選択されているキャラのリスト
    private List<CharacterData> selectedParty = new List<CharacterData>();
    
    void Start()
    {
        // 所有キャラの一覧アイコンを生成
        GenerateCharacterList();

        // 初期状態のUIを更新
        UpdateUI();
    }

    /// <summary>
    /// 所有キャラの一覧を生成する
    /// </summary>
    private void GenerateCharacterList()
    {
        foreach (var data in availableCharacters)
        {
            if (data == null) return;

            GameObject obj = Instantiate(characterIconPrefab, IconContainer);
            var iconBtn = obj.GetComponent<CharacterSelectButton>();
            if (iconBtn != null)
            {
                iconBtn.Setup(data, this);
            }
        }
    }

    /// <summary>
    /// キャラクターを選択した時に呼ばれる関数
    /// </summary>
    public void SelecteCharacter(CharacterData data)
    {
        // すでに3体呼ばれてる時は無視
        if (selectedParty.Count >= 3) return;

        // 重複も無視
        if (selectedParty.Contains(data)) return;

        selectedParty.Add(data);
        UpdateUI();
    }

    /// <summary>
    /// キャラクター選択を解除する
    /// </summary>
    /// <param name="slotIndex"> 解除するスロットの番号 </param>
    public void DeSelectCharacter(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < selectedParty.Count)
        {
            selectedParty.RemoveAt(slotIndex);
            UpdateUI();
        }
    }

    /// <summary>
    ///  スロットの表示と戦闘開始ボタンの状態を更新
    /// </summary>
    private void UpdateUI()
    {
        for (int i = 0; i < slotImages.Length; i++)
        {
            if (i < selectedParty.Count)
            {
                // キャラがセットされている場合
                slotImages[i].sprite = selectedParty[i].CharacterBattleSprite;      // 立ち絵をセット
                slotImages[i].enabled = true;
                if (slotPlusIcons[i] != null) slotPlusIcons[i].SetActive(false);    // +マークを非表示
            }
            else
            {
                // 空きスロットの場合
                slotImages[i].sprite = null;
                slotImages[i].enabled = false;
                if (slotPlusIcons[i] != null) slotPlusIcons[i].SetActive(true);     // +マークを表示
            }
        }

        // 戦闘開始ボタンの判定
        if (StartBattleButton != null)
        {
            StartBattleButton.interactable = (selectedParty.Count >= 1);
        }
    }

    /// <summary>
    /// 戦闘開始ボタンが押された時
    /// </summary>
    public void OnClickStartBattle()
    {
        if (selectedParty.Count == 0) return;

        // 選択されたキャラデータを渡す（選択されてない場所はnull）
        CharacterData c0 = selectedParty.Count > 0 ? selectedParty[0] : null;
        CharacterData c1 = selectedParty.Count > 0 ? selectedParty[1] : null;
        CharacterData c2 = selectedParty.Count > 0 ? selectedParty[2] : null;

        // GameManagerにセット
        GameManager.Instance.SetParty(c0, c1, c2);

        // シーンを遷移
        GameManager.Instance.ChangeScene("BattleScene");
    }
}
