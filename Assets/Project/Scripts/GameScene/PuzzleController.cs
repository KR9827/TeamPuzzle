using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleController : MonoBehaviour
{
    public PuzzleSystem puzzleSystem;

    [Header("Highlight")]
    public GameObject[] rowPrefabs;
    public GameObject[] colPrefabs;

    private InputAction selectRow;
    private InputAction selectCol;
    private InputAction move;

    private int row = 0;
    private int col = 0;

    void Start()
    {
        var actions = InputSystem.actions;

        selectRow = actions.FindAction("selectRow");
        selectCol = actions.FindAction("selectCol");
        move = actions.FindAction("move");

        selectRow.performed += OnSelectRow;
        selectCol.performed += OnSelectCol;
        move.performed += OnMove;
    }

    void OnEnable()
    {
        selectRow?.Enable();
        selectCol?.Enable();
        move?.Enable();
    }

void OnDisable()
    {
        if (selectRow != null) selectRow.performed -= OnSelectRow;
        if (selectCol != null) selectCol.performed -= OnSelectCol;
        if (move != null) move.performed -= OnMove;

        selectRow?.Disable();
        selectCol?.Disable();
        move?.Disable();
    }

void OnDestroy()
    {
        if (selectRow != null) selectRow.performed -= OnSelectRow;
        if (selectCol != null) selectCol.performed -= OnSelectCol;
        if (move != null) move.performed -= OnMove;
    }

    // -------------------------
    // 行選択
    // -------------------------
    void OnSelectRow(InputAction.CallbackContext ctx)
    {
        int value = int.Parse(ctx.control.displayName) - 1;
        row = Mathf.Clamp(value, 0, rowPrefabs.Length - 1);
        UpdateRowHighlight();
    }

    // -------------------------
    // 列選択
    // -------------------------
    void OnSelectCol(InputAction.CallbackContext ctx)
    {
        string key = ctx.control.displayName.ToLower();
        string keys = "qwerty";

        int index = keys.IndexOf(key);
        if (index >= 0)
            col = index;

        UpdateColHighlight();
    }

    // -------------------------
    // スライド
    // -------------------------
    void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 dir = ctx.ReadValue<Vector2>();

        if (dir.x < 0) puzzleSystem.SlideRowLeft(row);
        else if (dir.x > 0) puzzleSystem.SlideRowRight(row);

        if (dir.y > 0) puzzleSystem.SlideColumnUp(col);
        else if (dir.y < 0) puzzleSystem.SlideColumnDown(col);

        StartCoroutine(puzzleSystem.CheckAndResolve());
    }

    // -------------------------
    // ハイライト
    // -------------------------
    void UpdateRowHighlight()
    {
        for (int i = 0; i < rowPrefabs.Length; i++)
            SetAlpha(rowPrefabs[i], i == row ? 0.5f : 0f);
    }

    void UpdateColHighlight()
    {
        for (int i = 0; i < colPrefabs.Length; i++)
            SetAlpha(colPrefabs[i], i == col ? 0.5f : 0f);
    }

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
}
