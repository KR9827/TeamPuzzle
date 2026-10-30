using System.Runtime.CompilerServices;
using TMPro;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ResultScene : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI resultText;
    [SerializeField] UIDocument uiDocument;

    [SerializeField] private AudioSource audioSource;       // アタッチするAudioSource
    [SerializeField] private AudioClip winBGM;              // 勝利時のBGM
    [SerializeField] private AudioClip loseBGM;             // 敗北時のBGM

    private Button changeToTitleButton;
    private Button changeToBattleButton;
    private Button changeToPartyEditButton;

    void Start()
    {
        Debug.Log(GameManager.Instance.IsWin);

        if (GameManager.Instance.IsWin == true)
        {
            resultText.text = "勝利！！";
            PlayBGM(winBGM);
        }
        else
        {
            resultText.text = "敗北！！";
            PlayBGM(loseBGM);
        }
    }

    void PlayBGM(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }

    void Update()
    {
        
    }

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        changeToTitleButton = root.Q<Button>("ChangeToTitleButton");
        changeToBattleButton = root.Q<Button>("ChangeToBattleButton");
        changeToPartyEditButton = root.Q<Button>("ChangeToPartyEditButton");

        if (changeToTitleButton != null)
        {
            changeToTitleButton.clicked += OnClickTitleButton;
        }

        if (changeToBattleButton != null)
        {
            changeToBattleButton.clicked += OnClickBattleButton;
        }

        if (changeToPartyEditButton != null)
        {
            changeToPartyEditButton.clicked += OnClickPartyEditButton;
        }
    }

    void OnDisable()
    {
        if (changeToTitleButton != null)
        {
            changeToTitleButton.clicked -= OnClickTitleButton;
        }

        if (changeToBattleButton != null)
        {
            changeToBattleButton.clicked -= OnClickBattleButton;
        }

        if (changeToPartyEditButton != null)
        {
            changeToPartyEditButton.clicked -= OnClickPartyEditButton;
        }
    }

    private void OnClickTitleButton()
    {
        GameManager.Instance.ChangeScene("TitleScene");

        Debug.Log("タイトルへ戻る、が押された");
    }

    private void OnClickBattleButton()
    {
        GameManager.Instance.ChangeScene("BattleScene");

        Debug.Log("再戦、が押された");
    }

    private void OnClickPartyEditButton()
    {
        GameManager.Instance.ChangeScene("PartyEditScene");

        Debug.Log("パーティー編成、が押された");
    }
}
