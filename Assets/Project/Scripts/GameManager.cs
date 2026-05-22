using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // シーン遷移
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }


    // パーティー編成

    // 戦闘結果の受け流し

    // BGM管理
}