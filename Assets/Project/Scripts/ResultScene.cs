using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ResultScene : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] TextMeshProUGUI resultText;

    void Start()
    {

        if (gameManager.IsWin == true)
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
            Debug.Log("スペース入力");
            GameManager.Instance.ChangeScene("TitleScene");
        }
    }


}
