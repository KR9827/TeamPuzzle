using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ResultScene : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI resultText;

    void Start()
    {
        Debug.Log(GameManager.Instance.IsWin);

        if (GameManager.Instance.IsWin == true)
        {
            resultText.text = "勝利！！";
        }
        else
        {
            resultText.text = "敗北！！";
        }
    }

    void Update()
    {
        
    }

    void OnDecision(InputValue val)
    {
        if (val.isPressed)
        {
<<<<<<< Updated upstream
            Debug.Log("�X�y�[�X����");
=======
>>>>>>> Stashed changes
            GameManager.Instance.ChangeScene("TitleScene");
        }
    }
}
