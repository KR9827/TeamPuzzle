using UnityEngine;
using UnityEngine.InputSystem;

public class TitleScene : MonoBehaviour
{
    void Update()
    {
        // 決定ボタン（旧式）
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {

            GameManager.Instance.ChangeScene("BattleScene");
        }
    }
}