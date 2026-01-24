using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class PuzzleSystem : MonoBehaviour
{
    public GameObject[] dropPrefabs;
    public GameObject[] rowPrefabs;
    public GameObject[] colPrefabs;
    public float cellSize = 2f;

    List<List<int>> puzzle;
    GameObject[,] views;

    private int row = 0;        // 選択中の行
    private int col = 0;        // 選択中の列

    // Input Actions
    private InputAction selectRow;  // 行選択
    private InputAction selectCol;  // 列選択
    private InputAction move;       // スライド
    
    void Start()
    {
        InitPuzzle();
        InitInput();
    }

    // -------------------------
    // パズルの初期化
    // -------------------------
    void InitPuzzle()
    {
        puzzle = new List<List<int>>()
        {
            new List<int>{1, 2, 3, 4, 0, 5},
            new List<int>{2, 4, 0, 1, 3, 5},
            new List<int>{4, 1, 0, 3, 2, 5},
            new List<int>{3, 0, 4, 1, 2, 5},
            new List<int>{0, 1, 3, 2, 4, 5},
            new List<int>{5, 2, 0, 4, 1, 3},
        };

        int h = puzzle.Count;
        int w = puzzle[0].Count;

        views = new GameObject[h, w];

        for (int y = 0; y < h; ++y)
        {
            for (int x = 0; x < w; ++x)
            {
                int type = puzzle[y][x];
                GameObject obj = Instantiate(dropPrefabs[type], transform);
                obj.transform.localPosition = GridToWorld(x, y);
                views[y, x] = obj;
            }
        }
    }

    // -------------------------
    // Input System の初期化
    // -------------------------
    void InitInput()
    {
        var actions = InputSystem.actions;

        // Input Actions を取得
        selectRow = actions.FindAction("selectRow");
        selectCol = actions.FindAction("selectCol");
        move = actions.FindAction("move");

        // イベント登録
        selectRow.performed += OnSelectRow;
        selectCol.performed += OnSelectCol;
        move.performed += OnMove;
    }

    // 入力の受付を開始
    void OnEnable()
    {
        selectRow?.Enable();            // ?.：nullの場合は何もしないって意味らしい
        selectCol?.Enable();
        move?.Enable();
    }

    // 入力の受付を停止
    void OnDisable()
    {
        selectRow?.Disable();
        selectCol?.Disable();
        move?.Disable();
    }

    // グリッド座標をワールド座標に変換
    Vector2 GridToWorld(int x, int y)
    {
        return new Vector2(x * cellSize, -y * cellSize);
    }

    // 行選択
    public void OnSelectRow(InputAction.CallbackContext ctx)
    {
        int value = int.Parse(ctx.control.displayName) - 1;
        row = Mathf.Clamp(value, 0, 5);

        Debug.Log($"Row Selected: {row}");
        UpdateRowHighlight();
    }

        void UpdateRowHighlight()
    {
        for (int i = 0; i < rowPrefabs.Length; i++)
        {
            SetAlpha(rowPrefabs[i], i == row ? 0.5f : 0f);
        }
    }

    // 列選択
    public void OnSelectCol(InputAction.CallbackContext ctx)
    {
        string key = ctx.control.displayName.ToLower();
        string keys = "qwerty";

        int index = keys.IndexOf(key);
        if (index >= 0) col = index;

        Debug.Log($"Column Selected: {col}");
        UpdateColHighlight();
    }

        void UpdateColHighlight()
    {
        for (int i = 0; i < colPrefabs.Length; i++)
        {
            SetAlpha(colPrefabs[i], i == col ? 0.5f : 0f);
        }
    }

    // 透明度
    void SetAlpha(GameObject obj, float alpha)
    {
        var renderer = obj.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            Color c = renderer.color;
            c.a = alpha;
            renderer.color = c;
        }
    }


    // 矢印キーでスライド
    public void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 dir = ctx.ReadValue<Vector2>();
        Debug.Log(dir);

        // 左右入力 行スライドへ
        if (dir.x < 0) SlideRowLeft(row);
        else if (dir.x > 0) SlideRowRight(row);

        // 上下入力 列スライドへ
        if (dir.y > 0) SlideColumnUp(col);
        else if (dir.y < 0) SlideColumnDown(col);

        UpdateView();
    }

    // -------------------------
    // Slide Logic
    // -------------------------
    // 行を左にスライド
    void SlideRowLeft(int r)
    {
        var list = puzzle[r];
        int first = list[0];

        for (int i = 0; i < list.Count - 1; ++i)
            list[i] = list[i + 1];

        list[list.Count - 1] = first;

        // viewsの方も移動させる
        GameObject firstObj = views[r, 0];
        int w = puzzle[0].Count;
        for (int x = 0; x < w - 1; ++x)
        {
            views[r, x] = views[r, x + 1];
        }
        views[r, w - 1] = firstObj;
    }

    // 行を右にスライド
    void SlideRowRight(int r)
    {
        var list = puzzle[r];
        int last = list[list.Count - 1];

        for (int i = list.Count - 1; i > 0; --i)
            list[i] = list[i - 1];

        list[0] = last;

        // viewsの方も
        int w = puzzle[0].Count;
        GameObject lastObj = views[r, w - 1];
        for (int x = w - 1; x > 0; --x)
        {
            views[r, x] = views[r, x - 1];
        }
        views[r, 0] = lastObj;
    }

    // 列を上にスライド
    void SlideColumnUp(int c)
    {
        int h = puzzle.Count;
        int first = puzzle[0][c];

        for (int j = 0; j < h - 1; ++j)
            puzzle[j][c] = puzzle[j + 1][c];

        puzzle[h - 1][c] = first;

        // viewsの方も
        GameObject firstObj = views[0, c];
        for (int y = 0; y < h - 1; ++y)
        {
            views[y, c] = views[y + 1, c];
        }
        views[h - 1, c] = firstObj;
    }

        // 列を下にスライド
    void SlideColumnDown(int c)
    {
        int h = puzzle.Count;
        int last = puzzle[h - 1][c];

        for (int j = h - 1; j > 0; --j)
            puzzle[j][c] = puzzle[j - 1][c];

        puzzle[0][c] = last;

        // viewsの方も
        GameObject lastObj = views[h - 1, c];
        for (int y = h - 1; y > 0; --y)
        {
            views[y, c] = views[y - 1, c];
        }
        views[0, c] = lastObj;
    }

    // 見た目の更新
    void UpdateView()
    {
        int h = puzzle.Count;
        int w = puzzle[0].Count;

        for (int y = 0; y < h; ++y)
        {
            for (int x = 0; x < w; ++x)
            {
                int type = puzzle[y][x];

                views[y, x].transform.localPosition = GridToWorld(x, y);
            }
        }
    }
}



/*
    void Update()
    {
        int h = puzzle.Count;
        int w = puzzle[0].Count;

        //---------------------------
        //InputSystemに変える
        //---------------------------
        
        // 行選択
        //if (Input.GetKeyDown(KeyCode.Q))
        //{
        //    row = (row + 1) % h;
        //}
//
        //// 列選択
        //if (Input.GetKeyDown(KeyCode.E))
        //{
        //    col = (col + 1) % w;
        //}
//
        //// 選択された行を左に移動
        //if (Input.GetKeyDown(KeyCode.A))
        //{
        //    SlideRowLeft(row);
        //}
        //// 選択された行を右に移動
        //else if (Input.GetKeyDown(KeyCode.D))
        //{
        //    SlideRowRight(row);
        //}
//
        //// 選択された行を上に移動
        //if (Input.GetKeyDown(KeyCode.W))
        //{
        //    SlideColumUp(col);
        //}
        //// 選択された行を下に移動
        //else if (Input.GetKeyDown(KeyCode.S))
        //{
        //    SlideColumDown(col);
        //}

    }

    void SlideRowLeft(int r)
    {
        var list = puzzle[r];
        int first = list[0];

        for (int i = 0; i < list.Count - 1; ++i)
        {
            list[i] = list[i + 1];
        }

        list[list.Count - 1] = first;
    }

    void SlideRowRight(int r)
    {
        var list = puzzle[r];
        int last = list[list.Count - 1];

        for (int i = list.Count - 1; i > 0; --i)
        {
            list[i] = list[i - 1];
        }

        list[0] = last;
    }

    void SlideColumUp(int c)
    {
        int h = puzzle.Count;
        int first = puzzle[0][c];

        for (int y = 0; y < h - 1; ++y)
        {
            puzzle[y][c] = puzzle[y + 1][c];
        }

        puzzle[h - 1][c] = first;
    }

    void SlideColumDown(int c)
    {
        int h = puzzle.Count;
        int last = puzzle[h - 1][c];

        for (int y = h - 1; y > 0; --y)
        {
            puzzle[y][c] = puzzle[y - 1][c];
        }

        puzzle[0][c] = last;
    }
}
*/