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

    private InputAction move;   // WASD入力だけ使う

    private int row = 0;                // 現在選択中の行
    private int col = 0;                // 現在選択中の列

    void Start()
    {
        var actions = InputSystem.actions;  // InputActionsアセットを取得

        // WASD入力だけ使う
        move = actions.FindAction("move");
        move.performed += OnMove;
    }

    void OnEnable()
    {
        // 有効化時にアクションをEnable
        move?.Enable();
    }

    void OnDisable()
    {
        if (move != null) move.performed -= OnMove;
        move?.Disable();
    }

        void Update()
    {
        HandleMouseSelection();
    }

    /// <summary>
    /// マウスクリックで行・列を即選択
    /// </summary>
void HandleMouseSelection()
{
    if (!Mouse.current.leftButton.wasPressedThisFrame)
        return;

    // マウス座標 → ワールド座標
    Vector3 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    worldPos.z = 0f;

    // PuzzleSystem ローカル座標に変換
    Vector3 localPos = puzzleSystem.transform.InverseTransformPoint(worldPos);

    // GridToWorld: x * cellSize, -(y + 1) * cellSize
    // その逆変換
    float cellSize = puzzleSystem.cellSize;

    int x = Mathf.RoundToInt(localPos.x / cellSize);
    int y = Mathf.RoundToInt(-localPos.y / cellSize - 1);

    // 範囲チェック
    if (x < 0 || x >= puzzleSystem.Width) return;
    if (y < 0 || y >= puzzleSystem.Height) return;

    row = y;
    col = x;

    UpdateRowHighlight();
    UpdateColHighlight();

    Debug.Log($"[PuzzleController] Click local={localPos}, Grid=({x},{y})");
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
        if (move != null) move.performed -= OnMove;
    }
}
