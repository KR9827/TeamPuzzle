using UnityEngine;
using UnityEngine.UIElements;

public class Option : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;
    private Button returnToBattleButton;
    private Button changeToPartyEditButton;
    private Button changeToTitleButton;    

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        returnToBattleButton = root.Q<Button>("ChangeToTitleButton");
        changeToPartyEditButton = root.Q<Button>("ChangeToBattleButton");
        changeToTitleButton = root.Q<Button>("ChangeToPartyEditButton");

        if (returnToBattleButton != null)
        {
            returnToBattleButton.clicked += OnClickBattleButton;
        }

        if (changeToPartyEditButton != null)
        {
            changeToPartyEditButton.clicked += OnClickPartyEditButton;
        }

        if (changeToTitleButton != null)
        {
            changeToTitleButton.clicked += OnClickTitleButton;
        }
    }

    void OnDisable()
    {
        if (returnToBattleButton != null)
        {
            returnToBattleButton.clicked -= OnClickBattleButton;
        }

        if (changeToPartyEditButton != null)
        {
            changeToPartyEditButton.clicked -= OnClickPartyEditButton;
        }

        if (changeToTitleButton != null)
        {
            changeToTitleButton.clicked -= OnClickTitleButton;
        }
    }

    private void OnClickBattleButton()
    {
        // オプション画面を閉じる
    }

    private void OnClickPartyEditButton()
    {
        GameManager.Instance.ChangeScene("PartyEditScene");

        Debug.Log("パーティー編成、が押された");
    }

    private void OnClickTitleButton()
    {
        GameManager.Instance.ChangeScene("TitleScene");

        Debug.Log("タイトルへ戻る、が押された");
    }
}
