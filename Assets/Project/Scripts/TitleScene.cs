using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class TitleScene : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;

    private Button changeToBattleButton;
    private Button exitButton;

    void Start()
    {
        
    }

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        changeToBattleButton = root.Q<Button>("GameStartButton");
        exitButton = root.Q<Button>("ExitButton");

        if (changeToBattleButton != null)
        {
            changeToBattleButton.clicked += OnClickPartyEditButton;
        }

        if (exitButton != null)
        {
            exitButton.clicked += OnClickExitButton;
        }
    }

    void OnDisable()
    {
        if (changeToBattleButton != null)
        {
            changeToBattleButton.clicked -= OnClickPartyEditButton;
        }

        if (exitButton != null)
        {
            exitButton.clicked -= OnClickExitButton;
        }
    }

    private void OnClickPartyEditButton()
    {
        GameManager.Instance.ChangeScene("BattleScene");

        Debug.Log("戦闘、が押された");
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