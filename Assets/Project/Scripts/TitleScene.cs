using UnityEngine;
using UnityEngine.InputSystem;

public class TitleScene : MonoBehaviour
{
    void Start()
    {
        
    }
    
    // InputAction "Decision" が押されたら呼ばれる
    void OnDecision(InputValue value)
    {
        if (value.isPressed)
        {
            GameManager.Instance.ChangeScene("CharacterSelectScene");
        }
    }
}