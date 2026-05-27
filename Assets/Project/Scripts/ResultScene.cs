using UnityEngine;
using UnityEngine.InputSystem;

public class ResultScene : MonoBehaviour
{
    void Start()
    {
        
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
