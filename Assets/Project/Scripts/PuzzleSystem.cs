using System.Collections.Generic;
using System.Data;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleSystem : MonoBehaviour
{
    public GameObject[] dropPrefabs;
    public float cellSize = 2f;

    List<List<int>> puzzle;
    GameObject[,] views;

    private int row = 0;        // 行
    private int col = 0;        // 列
    private InputAction puzzleAction;
    private InputAction rowSelect;
    private InputAction columSelect;
    
    void Start()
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

        puzzleAction = InputSystem.actions.FindAction("Action");
        rowSelect = InputSystem.actions.FindAction("RowSelect");
        columSelect = InputSystem.actions.FindAction("ColumSelect");
    }

    Vector2 GridToWorld(int x, int y)
    {
        return new Vector2(x * cellSize, -y * cellSize);
    }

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
