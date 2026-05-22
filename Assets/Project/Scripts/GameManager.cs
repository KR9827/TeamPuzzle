using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool IsWin;                      // 戦闘結果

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


    // パーティー編成（おいおい）

    // BGM管理（おいおい）
}