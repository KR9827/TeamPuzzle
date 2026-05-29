using UnityEngine;
using UnityEngine.InputSystem;

public class TitleScene : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("UI");
    }
    
    // InputAction "Decision" が押されたら呼ばれる
    void OnDecision(InputValue value)
    {
        if (value.isPressed)
        {
            GameManager.Instance.ChangeScene("BattleScene");
        }
    }
}