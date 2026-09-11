using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PartyEditManager : MonoBehaviour
{
    [Header("UI Document")]
    [SerializeField] private UIDocument uIDocument;

    [Header("アイコンテンプレート（任意）")]
    [Tooltip("キャラアイコンのUXML。未設定の場合はコードで自動生成します")]
    [SerializeField] private VisualTreeAsset characterIconTemplate;


    //[Header("UI参照")]
    //[SerializeField] private Image[] slotImages;                // 上画面立ち絵表示用
    //[SerializeField] private GameObject[] slotPlusIcons;        // 上画面「+」マーク
    //[SerializeField] private Button StartBattleButton;          // 戦闘開始ボタン
//
    //[Header("アイコン生成設定")]
    //[SerializeField] private GameObject characterIconPrefab;    // 下画面リスト用のアイコンプレファブ
    //[SerializeField] private Transform IconContainer;           // アイコンを並べる親オブジェクト

    [Header("全所有キャラデータ（テスト用）")]
    [SerializeField] private List<CharacterData> availableCharacters = new List<CharacterData>();

    // UI toolkitの要素参照
    private VisualElement[] slotElements = new VisualElement[3];
    private VisualElement[] slotPlusIcons = new VisualElement[3];
    private Button startBattleButton;
    private ScrollView iconContainer;

    // 現在選択されているキャラのリスト
    private List<CharacterData> selectedParty = new List<CharacterData>();
    
    void OnEnable()
    {
        var root = uIDocument.rootVisualElement;

        // 上部スロットと+アイコンの取得、イベント登録
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            slotElements[i] = root.Q<VisualElement>($"Slot_{i}");

            if (slotElements[i] != null)
            {
                slotPlusIcons[i] = slotElements[i].Q<VisualElement>("PlusIcon");

                // スロットをタップしたら選択解除できるようにする
                slotElements[i].RegisterCallback<ClickEvent>(evt =>DeSelectCharacter(index));
            }
        }

        // 下部コンテナとボタンの取得
        iconContainer = root.Q<ScrollView>("IconContainer");
        startBattleButton = root.Q<Button>("StartBattleButton");

        if (startBattleButton != null)
        {
            startBattleButton.clicked += OnClickStartBattle;
        }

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
        if (iconContainer == null) return;

        iconContainer.Clear();

        foreach (var data in availableCharacters)
        {
            if (data == null) continue;

            // テンプレートから生成
            VisualElement iconElement = characterIconTemplate.Instantiate();

            // アイコン画像をセット
            var img = iconElement.Q<VisualElement>("IconImage");
            if (img != null && data.CharacterIconSprite != null)
            {
                img.style.backgroundImage = new StyleBackground(data.CharacterIconSprite);
            }

            // 名前ラベル
            var nameLabel = iconElement.Q<Label>("NameLabel");
            if (nameLabel != null)
            {
                nameLabel.text = data.CharacterName;
            }

            // クリックでキャラ選択
            iconElement.RegisterCallback<ClickEvent>(evt => SelecteCharacter(data));

            // ScrollView に追加
            iconContainer.Add(iconElement);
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
        for (int i = 0; i < 3; i++)
        {
            if (i < selectedParty.Count)
            {
                // キャラがセットされている場合、立ち絵をセットし「+」マーク非表示
                if (selectedParty[i].CharacterBattleSprite != null)
                {
                    slotElements[i].style.backgroundImage = new StyleBackground(selectedParty[i].CharacterBattleSprite);
                }

                if (slotPlusIcons[i] != null)
                {
                    slotPlusIcons[i].style.display = DisplayStyle.None;
                }
            }
            else
            {
                // 空きスロットの場合、立ち絵なし「+」マーク表示
                slotElements[i].style.backgroundImage = null;

                if (slotPlusIcons[i] != null)
                {
                    slotPlusIcons[i].style.display = DisplayStyle.Flex;
                }
            }
        }

        // 戦闘開始ボタンの判定(一体以上選択されていれば有効化)
        if (startBattleButton != null)
        {
            startBattleButton.SetEnabled(selectedParty.Count >= 1);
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
        CharacterData c1 = selectedParty.Count > 1 ? selectedParty[1] : null;
        CharacterData c2 = selectedParty.Count > 2 ? selectedParty[2] : null;

        // GameManagerにセット
        GameManager.Instance.SetParty(c0, c1, c2);

        // シーンを遷移
        GameManager.Instance.ChangeScene("BattleScene");
    }
}
