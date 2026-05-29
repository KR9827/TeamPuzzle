using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuzzleSystem : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] dropPrefabs;

    [Header("References")]
    public ComboSystem comboSystem;
    public BattleManager battleManager;

    [Header("Board Settings")]
    public float cellSize = 2f;
    public float animSpeed = 20f;

    private List<List<int>> puzzle;
    private GameObject[,] views;

    private bool isAnimating = false;

    void Start()
    {
        InitPuzzle();
    }

    void Update()
    {
        if (isAnimating)
            AnimatePieces();
    }

    // -------------------------
    // 初期化
    // -------------------------
    void InitPuzzle()
    {
        puzzle = new List<List<int>>()
        {
            new List<int>{1,2,3,4,0,5},
            new List<int>{2,4,0,1,3,5},
            new List<int>{4,1,0,3,2,5},
            new List<int>{3,0,4,1,2,5},
            new List<int>{0,1,3,2,4,5},
        };

        int h = puzzle.Count;
        int w = puzzle[0].Count;

        views = new GameObject[h, w];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int type = puzzle[y][x];
                GameObject obj = Instantiate(dropPrefabs[type], transform);
                obj.transform.localPosition = GridToWorld(x, y);
                views[y, x] = obj;
            }
        }
    }

    // -------------------------
    // スライド処理
    // -------------------------
    public void SlideRowLeft(int r)
    {
        int w = puzzle[0].Count;

        GameObject firstObj = views[r, 0];
        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenLeft(r);

        int first = puzzle[r][0];
        for (int i = 0; i < w - 1; i++)
        {
            puzzle[r][i] = puzzle[r][i + 1];
            views[r, i] = views[r, i + 1];
        }

        puzzle[r][w - 1] = first;
        views[r, w - 1] = firstObj;

        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenRight(r);

        UpdateView();
    }

    public void SlideRowRight(int r)
    {
        int w = puzzle[0].Count;

        GameObject lastObj = views[r, w - 1];
        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenRight(r);

        int last = puzzle[r][w - 1];
        for (int i = w - 1; i > 0; i--)
        {
            puzzle[r][i] = puzzle[r][i - 1];
            views[r, i] = views[r, i - 1];
        }

        puzzle[r][0] = last;
        views[r, 0] = lastObj;

        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenLeft(r);

        UpdateView();
    }

    public void SlideColumnUp(int c)
    {
        int h = puzzle.Count;

        GameObject firstObj = views[0, c];
        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenAbove(c);

        int first = puzzle[0][c];
        for (int y = 0; y < h - 1; y++)
        {
            puzzle[y][c] = puzzle[y + 1][c];
            views[y, c] = views[y + 1, c];
        }

        puzzle[h - 1][c] = first;
        views[h - 1, c] = firstObj;

        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenBelow(c);

        UpdateView();
    }

    public void SlideColumnDown(int c)
    {
        int h = puzzle.Count;

        GameObject lastObj = views[h - 1, c];
        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenBelow(c);

        int last = puzzle[h - 1][c];
        for (int y = h - 1; y > 0; y--)
        {
            puzzle[y][c] = puzzle[y - 1][c];
            views[y, c] = views[y - 1, c];
        }

        puzzle[0][c] = last;
        views[0, c] = lastObj;

        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenAbove(c);

        UpdateView();
    }

    // -------------------------
    // マッチ処理
    // -------------------------
    public IEnumerator CheckAndResolve()
{
    while (true)
    {
        var matches = FindMatches();
        if (matches.Count == 0)
        {
            //Debug.Log("[PuzzleSystem] マッチなし → 処理終了");
            break;
        }

        //Debug.Log($"[PuzzleSystem] マッチ発見！ 個数: {matches.Count}");

        // 揃った色の代表
        int clearedType = puzzle[matches[0].y][matches[0].x];
        //Debug.Log($"[PuzzleSystem] 揃った属性: {clearedType}");

        // コンボ更新
        comboSystem.OnMatch();
        //Debug.Log($"[PuzzleSystem] 現在コンボ: {comboSystem.CurrentCombo}");

        // BattleManager に通知
        Debug.Log("[PuzzleSystem] BattleManager.OnDropCleared() を呼び出し");
        battleManager.OnDropCleared(clearedType, comboSystem.CurrentCombo);

        // 消去
        //Debug.Log("[PuzzleSystem] ドロップ消去開始");
        ClearMatches(matches);
        yield return new WaitForSeconds(0.2f);

        //Debug.Log("[PuzzleSystem] 重力処理");
        ApplyGravity();

        //Debug.Log("[PuzzleSystem] 補充処理");
        Refill();

        //Debug.Log("[PuzzleSystem] View更新");
        UpdateView();
    }
}


    List<Vector2Int> FindMatches()
    {
        List<Vector2Int> result = new List<Vector2Int>();
        int h = puzzle.Count;
        int w = puzzle[0].Count;

        // 横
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
                }
            }
        }

        // 縦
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
                }
            }
        }

        return result;
    }

    void ClearMatches(List<Vector2Int> matches)
    {
        foreach (var pos in matches)
        {
            puzzle[pos.y][pos.x] = -1;

            if (views[pos.y, pos.x] != null)
            {
                Destroy(views[pos.y, pos.x]);
                views[pos.y, pos.x] = null;
            }
        }
    }

    // -------------------------
    // 重力
    // -------------------------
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
                    views[writeY, x] = views[y,x];
                    writeY--;
                }
            }

            for (int y = writeY; y >= 0; y--)
            {
                puzzle[y][x] = -1;
                views[y, x] = null;
            }
        }
    }

    // -------------------------
    // 補充
    // -------------------------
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

    // -------------------------
    // アニメーション
    // -------------------------
    void UpdateView()
    {
        isAnimating = true;
    }

    void AnimatePieces()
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

                t.localPosition = Vector3.Lerp(t.localPosition, target, animSpeed * Time.deltaTime);

                if ((t.localPosition - target).sqrMagnitude > 0.001f)
                    allDone = false;
                else
                    t.localPosition = target;
            }
        }

        if (allDone)
            isAnimating = false;
    }

    // -------------------------
    // 座標変換
    // -------------------------
    Vector2 GridToWorld(int x, int y)
    {
        return new Vector2(x * cellSize, -(y + 1f) * cellSize);
    }

    Vector3 OffscreenAbove(int x) => GridToWorld(x, -1) + new Vector2(0, cellSize * 2);
    Vector3 OffscreenBelow(int x) => GridToWorld(x, 5) + new Vector2(0, -cellSize * 2);
    Vector3 OffscreenLeft(int y) => GridToWorld(-1, y) + new Vector2(-cellSize * 2, 0);
    Vector3 OffscreenRight(int y) => GridToWorld(6, y) + new Vector2(cellSize * 2, 0);
}
