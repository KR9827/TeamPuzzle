using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class TitleScene : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;

    private Button changeToPartyEditButton;
    private Button exitButton;

    void Start()
    {
        
    }

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        changeToPartyEditButton = root.Q<Button>("GameStartButton");
        exitButton = root.Q<Button>("ExitButton");

        if (changeToPartyEditButton != null)
        {
            changeToPartyEditButton.clicked += OnClickPartyEditButton;
        }

        if (exitButton != null)
        {
            exitButton.clicked += OnClickExitButton;
        }
    }

    void OnDisable()
    {
        if (changeToPartyEditButton != null)
        {
            changeToPartyEditButton.clicked -= OnClickPartyEditButton;
        }

        if (exitButton != null)
        {
            exitButton.clicked -= OnClickExitButton;
        }
    }

    private void OnClickPartyEditButton()
    {
        GameManager.Instance.ChangeScene("PartyEditScene");

        Debug.Log("パーティー編成、が押された");
    }

    private void OnClickExitButton()
    {
        Debug.Log("ゲームを終了します");
        
#if UNITY_EDITOR    // Unityエディタで再生してる時は
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
    // InputAction "Decision" が押されたら呼ばれる
    void OnDecision(InputValue value)
    {
        if (value.isPressed)
        {
            GameManager.Instance.ChangeScene("PartyEditScene");
        }
    }
}