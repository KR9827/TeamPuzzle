using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleSystem : MonoBehaviour
{
    public GameObject[] dropPrefabs;
    public GameObject[] rowPrefabs;
    public GameObject[] colPrefabs;
    public float cellSize = 2f;

    public Material glowMaterial;
    public Material normalMaterial;

    List<List<int>> puzzle;
    GameObject[,] views;

    private int row = 0;        // 選択中の行
    private int col = 0;        // 選択中の列

    private int combo = 0;

    // Input Actions
    private InputAction selectRow;  // 行選択
    private InputAction selectCol;  // 列選択
    private InputAction move;       // スライド

    // アニメーション用のフラグと速度
    bool isAnimating = false;
    [SerializeField]float animSpeed = 20f; // 1フレームでほぼ到達するスピード

    Vector3 OffscreenAbove(int x)
    {
        return GridToWorld(x, -1) + new Vector2(0, cellSize * 2);
    }

    Vector3 OffscreenBelow(int x)
    {
        return GridToWorld(x, 6) + new Vector2(0, -cellSize * 2);
    }

    Vector3 OffscreenLeft(int y)
    {
        return GridToWorld(-1, y) + new Vector2(-cellSize * 2, 0);
    }

    Vector3 OffscreenRight(int y)
    {
        return GridToWorld(6, y) + new Vector2(cellSize * 2, 0);
    }
    
    void Start()
    {
        InitPuzzle();
        InitInput();
    }

    void Update()
    {
        if (isAnimating)
        {
            bool allDone = true;

            int h = puzzle.Count;
            int w = puzzle[0].Count;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (views[y, x] == null) continue;

                    Vector3 target = GridToWorld(x, y);
                    Transform t = views[y, x].transform;

                    // 位置を補間
                    t.localPosition = Vector3.Lerp(t.localPosition, target, animSpeed * Time.deltaTime);

                    // ほぼ到達したらスナップ
                    if ((t.localPosition - target).sqrMagnitude > 0.001f)
                        allDone = false;
                    else
                        t.localPosition = target;
                }
            }

            // 全部動き終わったら終了
            if (allDone)
                isAnimating = false;
        }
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
        selectRow?.Enable();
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
    //    CheckAndResolve();
        StartCoroutine(CheckAndResolve());
    }

    // -------------------------
    // Slide Logic
    // -------------------------
    // 行を左にスライド
    void SlideRowLeft(int r)
    {
        int w = puzzle[0].Count;

        // 一番上のピースを画面外左へ飛ばす
        GameObject firstObj = views[r, 0];
        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenLeft(r);

        // データ入れ替え
        var list = puzzle[r];
        int first = list[0];
        for (int i = 0; i < w - 1; i++)
        {
            list[i] = list[i + 1];
            views[r, i] = views[r, i + 1];
        }

        list[w - 1] = first;
        views[r, w - 1] = firstObj;

        // 新しい位置のピースを画面外右に置く
        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenRight(r);
    }

    // 行を右にスライド
    void SlideRowRight(int r)
    {
        int w = puzzle[0].Count;

        // 一番上のピースを画面外右へ飛ばす
        GameObject lastObj = views[r, w - 1];
        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenRight(r);

        // データ入れ替え
        var list = puzzle[r];
        int last = list[w - 1];
        for (int i = w - 1; i > 0; i--)
        {
            list[i] = list[i - 1];
            views[r, i] = views[r, i - 1];
        }

        list[0] = last;
        views[r, 0] = lastObj;

        // 新しい位置に来るピースを画面外左に置く
        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenLeft(r);
    }

    // 列を上にスライド
    void SlideColumnUp(int c)
    {
        int h = puzzle.Count;

        // 一番上のピースを画面外上へ飛ばす
        GameObject firstObj = views[0, c];
        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenAbove(c);

        // データ入れ替え
        int first = puzzle[0][c];
        for (int y = 0; y < h - 1; y++)
        {
            puzzle[y][c] = puzzle[y + 1][c];
            views[y, c] = views[y + 1, c]; 
        }

        puzzle[h - 1][c] = first;
        views[h - 1, c] = firstObj;

        // 新しい位置に来るピースを画面外下に置く
        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenBelow(c);
    }


        // 列を下にスライド
    void SlideColumnDown(int c)
    {
        int h = puzzle.Count;

        // 一番下のピースを画面外下へ飛ばす
        GameObject lastObj = views[h - 1, c];
        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenBelow(c);

        // データ入れ替え
        int last = puzzle[h - 1][c];
        for (int y = h - 1; y > 0; y--)
        {
            puzzle[y][c] = puzzle[y - 1][c];
            views[y, c] = views[y - 1, c];
        }

        puzzle[0][c] = last;
        views[0, c] = lastObj;

        // 新しい位置に来るピースを画面外上に置く
        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenAbove(c);
    }

    // 見た目の更新
    void UpdateView()
    {
        isAnimating = true;
    }

    // 3つ揃いを処理するメイン関数
    /*
    void CheckAndResolve()
    {
        while (true)
        {
            var matches = FindMatches();
            if (matches.Count == 0)
                break;

            ClearMatches(matches);
            ApplyGravity();
            Refill();
            UpdateView();
        }
    }
    */

    IEnumerator CheckAndResolve()
    {
        while (true)
        {
            var matches = FindMatches();
            if (matches.Count == 0)
                break;

            // 0.2秒間発光してから消す
            yield return StartCoroutine(GlowMatches(matches, 0.2f));
            ClearMatches(matches);

            // 0.2秒待ってから落とす
            yield return new WaitForSeconds(0.2f);
            ApplyGravity();
            UpdateView();

            // 0.2秒待ってから補充
            // yield return new WaitForSeconds(0.2f);
            Refill();
            UpdateView();
        }
    }

    // 3つ揃い検知
    List<Vector2Int> FindMatches()
    {
        List<Vector2Int> result = new List<Vector2Int>();
        int h = puzzle.Count;
        int w = puzzle[0].Count;

        // 横方向チェック
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w - 2; x++)
            {
                int a = puzzle[y][x];
                int b = puzzle[y][x + 1];
                int c = puzzle[y][x + 2];

                if (a != -1 && a == b && b == c)
                {
                    result.Add(new Vector2Int(x, y));
                    result.Add(new Vector2Int(x + 1, y));
                    result.Add(new Vector2Int(x + 2, y));
                    combo ++;
                    Debug.Log($"{combo}コンボ！");
                }
            }
        }

        // 縦方向チェック
        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h - 2; y++)
            {
                int a = puzzle[y][x];
                int b = puzzle[y + 1][x];
                int c = puzzle[y + 2][x];

                if (a != -1 && a == b && b == c)
                {
                    result.Add(new Vector2Int(x, y));
                    result.Add(new Vector2Int(x, y + 1));
                    result.Add(new Vector2Int(x, y + 2));
                    combo ++;
                    Debug.Log($"{combo}コンボ！");
                }
            }
        }

        return result;
    }

    // 発光コルーチン
    IEnumerator GlowMatches(List<Vector2Int> matches, float duration)
    {
        // 発光開始
        foreach (var pos in matches)
        {
            var obj = views[pos.y, pos.x];
            if (obj != null)
            {
                var sr = obj.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.material = glowMaterial;
            }
        }

        // duration 秒待つ
        yield return new WaitForSeconds(duration);

        // 発光解除（元に戻す）
        foreach (var pos in matches)
        {
            var obj = views[pos.y, pos.x];
            if (obj != null)
            {
                var sr = obj.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.material = normalMaterial;
            }
        }
    }

    // 揃った場所を消す
    void ClearMatches(List<Vector2Int> matches)
    {
        foreach (var pos in matches)
        {
            puzzle[pos.y][pos.x] = -1;

            // 表示オブジェクトも消す
            if (views[pos.y, pos.x] != null)
            {
                Destroy(views[pos.y, pos.x]);
                views[pos.y, pos.x] = null;
            }
        }
    }

    // 上から落とす
    void ApplyGravity()
    {
        int h = puzzle.Count;
        int w = puzzle[0].Count;

        for (int x = 0; x < w; x++)
        {
            int writeY = h - 1;

            for (int y = h - 1; y >= 0; y--)
            {
                if (puzzle[y][x] != -1)
                {
                    puzzle[writeY][x] = puzzle[y][x];
                    views[writeY, x] = views[y, x];
                    writeY--;
                }
            }

            // 残りは空にする
            for (int y = writeY; y >= 0; y--)
            {
                puzzle[y][x] = -1;
                views[y, x] = null;
            }
        }
    }

    //空いた場所をランダムに補充
    void Refill()
    {
        
        int h = puzzle.Count;
        int w = puzzle[0].Count;

        

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (puzzle[y][x] == -1)
                {
                    int type = Random.Range(0, dropPrefabs.Length);
                    puzzle[y][x] = type;

                    GameObject obj = Instantiate(dropPrefabs[type], transform);
                    obj.transform.localPosition = GridToWorld(x, y);
                    views[y, x] = obj;
                    obj.transform.localPosition = OffscreenAbove(x);
                }
            }
        }
    }
}
