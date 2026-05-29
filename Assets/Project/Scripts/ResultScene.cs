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
            resultText.text = "�����I�I";
        }
        else
        {
            resultText.text = "�s�k�I�I";
        }
    }

    void Update()
    {
        
    }

    void OnDecision(InputValue val)
    {
        if (val.isPressed)
        {
            Debug.Log("�X�y�[�X����");
            GameManager.Instance.ChangeScene("TitleScene");
        }
    }


}
