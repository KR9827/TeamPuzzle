using UnityEngine;
using UnityEngine.UIElements;

public class Option : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;
    private Button returnToBattleButton;
    private Button changeToPartyEditButton;
    private Button changeToTitleButton;    

    [SerializeField] private BattleManager battleManager;

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        returnToBattleButton = root.Q<Button>("ReturnToBattleButton");
        changeToPartyEditButton = root.Q<Button>("ChangeToPartyEditButton");
        changeToTitleButton = root.Q<Button>("ChangeToTitleButton");

        if (returnToBattleButton != null)
        {
            returnToBattleButton.clicked += OnClickBattleButton;
        }

        //if (changeToPartyEditButton != null)
        //{
        //    changeToPartyEditButton.clicked += OnClickPartyEditButton;
        //}

        if (changeToTitleButton != null)
        {
            changeToTitleButton.clicked += OnClickTitleButton;
        }

        Close();
    }

    void OnDisable()
    {
        if (returnToBattleButton != null)
        {
            returnToBattleButton.clicked -= OnClickBattleButton;
        }

        //if (changeToPartyEditButton != null)
        //{
        //    changeToPartyEditButton.clicked -= OnClickPartyEditButton;
        //}

        if (changeToTitleButton != null)
        {
            changeToTitleButton.clicked -= OnClickTitleButton;
        }
    }

    /// <summary>
    /// オプション画面を開く処理
    /// </summary>
    public void Open()
    {
        if (uiDocument != null && uiDocument.rootVisualElement != null)
        {
            uiDocument.rootVisualElement.style.display = DisplayStyle.Flex;
        }
    }

    /// <summary>
    /// オプション画面を閉じる処理
    /// </summary>
    public void Close()
    {
        if (uiDocument != null && uiDocument.rootVisualElement != null)
        {
            uiDocument.rootVisualElement.style.display = DisplayStyle.None;
        }
    }

    private void OnClickBattleButton()
    {
        // ゲーム時間を戻す
        Time.timeScale = 1.0f;

        if (battleManager != null)
        {
            battleManager.SetIsPaused(false);
        }

        // オプション画面を閉じる
        Close();
    }

    //private void OnClickPartyEditButton()
    //{
    //    GameManager.Instance.ChangeScene("PartyEditScene");

    //    Debug.Log("パーティー編成、が押された");
    //}

    private void OnClickTitleButton()
    {
        // ゲーム時間を戻す
        Time.timeScale = 1.0f;

        GameManager.Instance.ChangeScene("TitleScene");

        Debug.Log("タイトルへ戻る、が押された");
    }
}
