using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
ここでしていること
パズル盤面全体の管理
盤面の初期生成
パズルのスライド処理
つながる→消去→重力→補充 のループ処理
それに付随するアニメーション処理
*/

public class PuzzleSystem : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] dropPrefabs;   // ドロップの種類ごとのプレハブ

    [Header("References")]
    public ComboSystem comboSystem;    // コンボ管理
    public BattleManager battleManager; // バトル処理へ通知

    [Header("Board Settings")]
    public float cellSize = 2f;        // グリッド1マスの大きさ
    public float animSpeed = 20f;      // Lerp の補間速度

    private List<List<int>> puzzle;    // 盤面の数値データ（-1 は空）
    private GameObject[,] views;       // 表示中のドロップ GameObject

    private bool isAnimating = false;  // アニメーション中フラグ

    public int Width => puzzle[0].Count;
    public int Height => puzzle.Count;


    void Start()
    {
        InitPuzzle(); // 初期盤面生成
    }

    void Update()
    {
        if (isAnimating)
            AnimatePieces(); // アニメーション更新
    }

    /// <summary>
    /// パズル盤面の初期生成（ドロップ配置）
    /// </summary>
    void InitPuzzle()
    {
        // 初期盤面の固定データ
        puzzle = new List<List<int>>()
        {
            new List<int>{0,1,2,3,4,5},
            new List<int>{2,4,0,1,3,4},
            new List<int>{4,1,0,3,2,2},
            new List<int>{3,0,4,1,2,3},
            new List<int>{0,1,3,2,4,1},
        };

        int h = puzzle.Count;      // 高さ
        int w = puzzle[0].Count;   // 幅

        views = new GameObject[h, w]; // 表示用配列を確保

        // 盤面にドロップを生成して配置
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int type = puzzle[y][x]; // ドロップの種類
                GameObject obj = Instantiate(dropPrefabs[type], transform); // プレハブ生成
                obj.transform.localPosition = GridToWorld(x, y); // グリッド位置へ配置
                views[y, x] = obj; // 表示配列に登録
            }
        }
    }

    // -------------------------
    // スライド処理
    // -------------------------

    /// <summary>
    /// 行を左方向へスライド
    /// </summary>
    public void SlideRowLeft(int r)
    {
        int w = puzzle[0].Count;

        GameObject firstObj = views[r, 0]; // 左端のオブジェクト
        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenLeft(r); // 一旦画面外へ

        int first = puzzle[r][0]; // 左端の値

        // 左シフト
        for (int i = 0; i < w - 1; i++)
        {
            puzzle[r][i] = puzzle[r][i + 1];
            views[r, i] = views[r, i + 1];
        }

        // 右端へ回す
        puzzle[r][w - 1] = first;
        views[r, w - 1] = firstObj;

        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenRight(r); // 右側の外へ移動

        UpdateView(); // アニメーション開始
    }

    /// <summary>
    /// 行を右方向へスライド
    /// </summary>
    public void SlideRowRight(int r)
    {
        int w = puzzle[0].Count;

        GameObject lastObj = views[r, w - 1]; // 右端のオブジェクト
        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenRight(r);

        int last = puzzle[r][w - 1];

        // 右シフト
        for (int i = w - 1; i > 0; i--)
        {
            puzzle[r][i] = puzzle[r][i - 1];
            views[r, i] = views[r, i - 1];
        }

        // 左端へ回す
        puzzle[r][0] = last;
        views[r, 0] = lastObj;

        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenLeft(r);

        UpdateView();
    }

    /// <summary>
    /// 列を上方向へスライド
    /// </summary>
    public void SlideColumnUp(int c)
    {
        int h = puzzle.Count;

        GameObject firstObj = views[0, c];
        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenAbove(c);

        int first = puzzle[0][c];

        // 上シフト
        for (int y = 0; y < h - 1; y++)
        {
            puzzle[y][c] = puzzle[y + 1][c];
            views[y, c] = views[y + 1, c];
        }

        // 下端へ回す
        puzzle[h - 1][c] = first;
        views[h - 1, c] = firstObj;

        if (firstObj != null)
            firstObj.transform.localPosition = OffscreenBelow(c);

        UpdateView();
    }

    /// <summary>
    /// 列を下方向へスライド
    /// </summary>
    public void SlideColumnDown(int c)
    {
        int h = puzzle.Count;

        GameObject lastObj = views[h - 1, c];
        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenBelow(c);

        int last = puzzle[h - 1][c];

        // 下シフト
        for (int y = h - 1; y > 0; y--)
        {
            puzzle[y][c] = puzzle[y - 1][c];
            views[y, c] = views[y - 1, c];
        }

        // 上端へ回す
        puzzle[0][c] = last;
        views[0, c] = lastObj;

        if (lastObj != null)
            lastObj.transform.localPosition = OffscreenAbove(c);

        UpdateView();
    }

    // -------------------------
    // マッチ処理
    // -------------------------

    /// <summary>
    /// 揃い判定 → 消去 → 重力 → 補充 をループ処理
    /// </summary>
    public IEnumerator CheckAndResolve()
    {
        while (true)
        {
            var matches = FindMatches(); // 揃い検索
            if (matches.Count == 0)
                break; // 揃いが無ければ終了

            int clearedType = puzzle[matches[0].y][matches[0].x]; // 揃った属性

            comboSystem.OnMatch(); // コンボ加算
            battleManager.OnDropCleared(clearedType, comboSystem.CurrentCombo); // バトルへ通知

            ClearMatches(matches); // 消去
            yield return new WaitForSeconds(0.2f);

            ApplyGravity(); // 重力で落とす
            Refill();       // 補充
            UpdateView();   // アニメーション開始
        }
    }

    /// <summary>
    /// 揃っている 3 つ以上のドロップを検索
    /// </summary>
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
                }
            }
        }

        return result;
    }

    /// <summary>
    /// 揃ったドロップを消去（-1 にし、GameObject を破棄）
    /// </summary>
    void ClearMatches(List<Vector2Int> matches)
    {
        foreach (var pos in matches)
        {
            puzzle[pos.y][pos.x] = -1; // 空にする

            if (views[pos.y, pos.x] != null)
            {
                Destroy(views[pos.y, pos.x]); // GameObject を破棄
                views[pos.y, pos.x] = null;
            }
        }
    }

    // -------------------------
    // 重力
    // -------------------------

    /// <summary>
    /// 上のドロップを下へ落とす（空白を詰める）
    /// </summary>
    void ApplyGravity()
    {
        int h = puzzle.Count;
        int w = puzzle[0].Count;

        for (int x = 0; x < w; x++)
        {
            int writeY = h - 1; // 書き込み位置（下から詰める）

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

    // -------------------------
    // 補充
    // -------------------------

    /// <summary>
    /// 空白マスに新しいドロップを生成して補充
    /// </summary>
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
                    int type = Random.Range(0, dropPrefabs.Length); // ランダム生成
                    puzzle[y][x] = type;

                    GameObject obj = Instantiate(dropPrefabs[type], transform);
                    obj.transform.localPosition = GridToWorld(x, y);
                    views[y, x] = obj;

                    obj.transform.localPosition = OffscreenAbove(x); // 上から落ちてくる演出
                }
            }
        }
    }

    // -------------------------
    // アニメーション
    // -------------------------

    /// <summary>
    /// アニメーション開始フラグを立てる
    /// </summary>
    void UpdateView()
    {
        isAnimating = true;
    }

    /// <summary>
    /// ドロップをターゲット位置へ補間移動させる
    /// </summary>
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

                Vector3 target = GridToWorld(x, y); // 目標位置
                Transform t = views[y, x].transform;

                t.localPosition = Vector3.Lerp(t.localPosition, target, animSpeed * Time.deltaTime);

                if ((t.localPosition - target).sqrMagnitude > 0.001f)
                    allDone = false; // まだ移動中
                else
                    t.localPosition = target; // 誤差を消す
            }
        }

        if (allDone)
            isAnimating = false; // 完了
    }

    // -------------------------
    // 座標変換
    // -------------------------

    /// <summary>
    /// グリッド座標 → ワールド座標へ変換
    /// </summary>
    Vector2 GridToWorld(int x, int y)
    {
        return new Vector2(x * cellSize, -(y + 1f) * cellSize);
    }

    /// <summary>
    /// 画面上方向の外側座標
    /// </summary>
    Vector3 OffscreenAbove(int x) => GridToWorld(x, -1) + new Vector2(0, cellSize * 2);

    /// <summary>
    /// 画面下方向の外側座標
    /// </summary>
    Vector3 OffscreenBelow(int x) => GridToWorld(x, 5) + new Vector2(0, -cellSize * 2);

    /// <summary>
    /// 画面左方向の外側座標
    /// </summary>
    Vector3 OffscreenLeft(int y) => GridToWorld(-1, y) + new Vector2(-cellSize * 2, 0);

    /// <summary>
    /// 画面右方向の外側座標
    /// </summary>
    Vector3 OffscreenRight(int y) => GridToWorld(6, y) + new Vector2(cellSize * 2, 0);
}
