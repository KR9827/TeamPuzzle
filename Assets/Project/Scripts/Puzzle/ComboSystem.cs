using UnityEngine;
using TMPro;

/*
ここでしていること
コンボの管理
*/

public class ComboSystem : MonoBehaviour
{
    [SerializeField] float comboLimit = 1f;          // コンボ継続可能時間（秒）
    [SerializeField] TextMeshProUGUI comboText;      // コンボ表示用テキスト

    private int combo = 0;                           // 現在のコンボ数
    private float lastClearTime = -999f;             // 最後にマッチした時間
    private CanvasGroup canvasGroup;                 // フェードアウト用 CanvasGroup

    public int CurrentCombo => combo;                // 外部から参照するためのプロパティ

    /// <summary>
    /// 初期化：CanvasGroup の取得と透明化
    /// </summary>
    void Start()
    {
        // Text に CanvasGroup が付いていなければ追加
        canvasGroup = comboText.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = comboText.gameObject.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 0f; // 初期状態は非表示
    }

    /// <summary>
    /// コンボのフェードアウト処理（時間経過で透明にする）
    /// </summary>
    void Update()
    {
        if (combo <= 0) return; // コンボが 0 のときは何もしない

        float elapsed = Time.time - lastClearTime; // 最後のマッチからの経過時間
        float remain = comboLimit - elapsed;       // コンボ継続可能な残り時間

        if (remain <= 0)
        {
            // コンボ切れ
            combo = 0;
            canvasGroup.alpha = 0f; // 完全に非表示
        }
        else
        {
            // 残り時間に応じてフェードアウト
            canvasGroup.alpha = remain / comboLimit;
        }
    }

    /// <summary>
    /// マッチ発生時のコンボ更新処理
    /// </summary>
    public void OnMatch()
    {
        float now = Time.time; // 現在時間

        // 前回のマッチから comboLimit 秒以内ならコンボ継続
        if (now - lastClearTime <= comboLimit)
        {
            combo++;
            Debug.Log($"[ComboSystem] コンボ継続 → {combo}");
        }
        else
        {
            // コンボリセット
            combo = 1;
            Debug.Log("[ComboSystem] コンボリセット → 1");
        }

        lastClearTime = now; // マッチ時間更新

        // UI 更新
        comboText.text = combo + " Combo!";
        canvasGroup.alpha = 1f; // 表示を最大に戻す
    }
}
