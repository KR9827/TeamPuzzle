using UnityEngine;
using UnityEngine.InputSystem;

/*
ここでしていること
パズルの操作：行、列の選択
それに付随する選択中のセルのハイライト表示
*/

public class PuzzleController : MonoBehaviour
{
    public PuzzleSystem puzzleSystem;   // パズルの行/列スライド処理を担当するシステム

    [Header("Highlight")]
    public GameObject[] rowPrefabs;     // 行ハイライト用オブジェクト
    public GameObject[] colPrefabs;     // 列ハイライト用オブジェクト

    private InputAction selectRow;      // 行選択入力
    private InputAction selectCol;      // 列選択入力
    private InputAction move;           // スライド入力

    private int row = 0;                // 現在選択中の行
    private int col = 0;                // 現在選択中の列

    void Start()
    {
        var actions = InputSystem.actions;  // InputActionsアセットを取得

        // 各アクションを名前で取得
        selectRow = actions.FindAction("selectRow");
        selectCol = actions.FindAction("selectCol");
        move = actions.FindAction("move");

        // 入力イベント登録
        selectRow.performed += OnSelectRow;
        selectCol.performed += OnSelectCol;
        move.performed += OnMove;
    }

    void OnEnable()
    {
        // 有効化時にアクションをEnable
        selectRow?.Enable();
        selectCol?.Enable();
        move?.Enable();
    }

    void OnDisable()
    {
        // Disable時にイベント解除（重複登録防止）
        if (selectRow != null) selectRow.performed -= OnSelectRow;
        if (selectCol != null) selectCol.performed -= OnSelectCol;
        if (move != null) move.performed -= OnMove;

        // アクション無効化
        selectRow?.Disable();
        selectCol?.Disable();
        move?.Disable();
    }

    /// <summary>
    /// 行選択（数字キー 1〜）
    /// </summary>
    void OnSelectRow(InputAction.CallbackContext ctx)
    {
        // displayName は "1" "2" のような文字列 → int に変換して 0 始まりへ
        int value = int.Parse(ctx.control.displayName) - 1;

        // 行数の範囲にClamp
        row = Mathf.Clamp(value, 0, rowPrefabs.Length - 1);

        UpdateRowHighlight();
    }

    /// <summary>
    /// 列選択（QWERTY）
    /// </summary>
    void OnSelectCol(InputAction.CallbackContext ctx)
    {
        // 押されたキー名を小文字化
        string key = ctx.control.displayName.ToLower();

        // QWERTY の位置を列番号として扱う
        string keys = "qwerty";

        int index = keys.IndexOf(key);
        if (index >= 0)
            col = index;

        UpdateColHighlight();
    }

    /// <summary>
    /// スライド入力（上下左右）
    /// </summary>
    void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 dir = ctx.ReadValue<Vector2>(); // スティック or WASD の方向

        // 横方向 → 行スライド
        if (dir.x < 0) puzzleSystem.SlideRowLeft(row);
        else if (dir.x > 0) puzzleSystem.SlideRowRight(row);

        // 縦方向 → 列スライド
        if (dir.y > 0) puzzleSystem.SlideColumnUp(col);
        else if (dir.y < 0) puzzleSystem.SlideColumnDown(col);

        // スライド後の揃い判定 → 揃っていれば解決処理
        StartCoroutine(puzzleSystem.CheckAndResolve());
    }

    /// <summary>
    /// 行ハイライト更新
    /// </summary>
    void UpdateRowHighlight()
    {
        for (int i = 0; i < rowPrefabs.Length; i++)
            SetAlpha(rowPrefabs[i], i == row ? 0.5f : 0f);
    }

    /// <summary>
    /// 列ハイライト更新
    /// </summary>
    void UpdateColHighlight()
    {
        for (int i = 0; i < colPrefabs.Length; i++)
            SetAlpha(colPrefabs[i], i == col ? 0.5f : 0f);
    }
    /// <summary>
    /// SpriteRenderer の透明度変更
    /// </summary>
    void SetAlpha(GameObject obj, float alpha)
    {
        var sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }

    /// <summary>
    /// 破棄時のイベント解除（安全対策）
    /// </summary>
    void OnDestroy()
    {
        if (selectRow != null) selectRow.performed -= OnSelectRow;
        if (selectCol != null) selectCol.performed -= OnSelectCol;
        if (move != null) move.performed -= OnMove;
    }
}
