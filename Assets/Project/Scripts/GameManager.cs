using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    public bool IsWin = false;                      // 戦闘結果

    [Header("=== 選択されたプレイヤーキャラ(最大3体) ===")]
    public CharacterData[] SelectedCharacters {get; private set;} = new CharacterData[3]; 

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

    /// <summary>
    /// パーティー編成画面で呼ばれる関数（データをセットする）
    /// </summary>
    /// <param name="char0"> 1体目 </param>
    /// <param name="char1"> 2体目 </param>
    /// <param name="char2"> 3体目 </param>
    public void SetParty(CharacterData char0, CharacterData char1, CharacterData char2)
    {
        SelectedCharacters[0] = char0;
        SelectedCharacters[1] = char1;
        SelectedCharacters[2] = char2;
    }

    /// <summary>
    /// シーン遷移
    /// </summary>
    /// <param name="sceneName"> シーンの名前 </param>
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // BGM管理（おいおい）
}