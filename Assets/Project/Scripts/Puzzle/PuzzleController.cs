using UnityEngine;
using UnityEngine.InputSystem;

/*
ここでしていること
パズルの操作：行、列の選択
それに付随する選択中のセルのハイライト表示（RowColSelectの機能統合）
*/

public class PuzzleController : MonoBehaviour
{
    public PuzzleSystem puzzleSystem;   // パズルの行/列スライド処理を担当するシステム

    [Header("Highlight (SpriteRenderer Objects)")]
    [SerializeField] private GameObject[] rowPrefabs;    // 行ハイライト用オブジェクトの配列
    [SerializeField] private GameObject[] colPrefabs;    // 列ハイライト用オブジェクトの配列

    private InputAction move;   // WASD / スティック入力

    private int row = 0;                // 現在選択中の行
    private int col = 0;                // 現在選択中の列

    void Start()
    {
        var actions = InputSystem.actions;  // InputActionsアセットを取得

        move = actions.FindAction("move");
        if (move != null)
        {
            move.performed += OnMove;
        }

        // 初期ハイライトの更新
        UpdateRowHighlight();
        UpdateColHighlight();
    }

    void OnEnable()
    {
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
    /// 行ハイライト更新（選択中のみ表示/透明度変更）
    /// </summary>
    void UpdateRowHighlight()
    {
        for (int i = 0; i < rowPrefabs.Length; i++)
        {
            if (rowPrefabs[i] == null) continue;

            // 例としてSetActiveで切り替える場合（またはSetAlphaを使用）
            rowPrefabs[i].SetActive(i == row);
            
            // もし透明度で制御したい場合はこちらを有効にしてください
            // SetAlpha(rowPrefabs[i], i == row ? 0.5f : 0f);
        }
    }

    /// <summary>
    /// 列ハイライト更新（選択中のみ表示/透明度変更）
    /// </summary>
    void UpdateColHighlight()
    {
        for (int i = 0; i < colPrefabs.Length; i++)
        {
            if (colPrefabs[i] == null) continue;

            colPrefabs[i].SetActive(i == col);
            
            // SetAlpha(colPrefabs[i], i == col ? 0.5f : 0f);
        }
    }

    /// <summary>
    /// SpriteRenderer の透明度変更（必要に応じて利用）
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

    void OnDestroy()
    {
        if (move != null) move.performed -= OnMove;
    }
}