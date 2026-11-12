using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// パズルの行・列選択位置を視覚的に表示する管理クラス
/// </summary>
public class RowColSelect : MonoBehaviour
{
    [Header("行選択用フレーム (縦に並ぶ行に対応)")]
    [SerializeField] private List<GameObject> rowHighlightObjects = new();

    [Header("列選択用フレーム (横に並ぶ列に対応)")]
    [SerializeField] private List<GameObject> colHighlightObjects = new();

    private int selectedRow = -1;
    private int selectedCol = -1;

    void Start()
    {
        // 初期状態ではすべてのハイライトを非表示にする
        ClearHighlights();
    }

    /// <summary>
    /// 指定した行のハイライトを表示する
    /// </summary>
    /// <param "rowIndex">行インデックス</param>
    public void SelectRow(int rowIndex)
    {
        // 列のハイライトは消す（または両方残す仕様ならそのままでもOK）
        ClearColHighlight();

        if (rowIndex < 0 || rowIndex >= rowHighlightObjects.Count)
        {
            Debug.LogWarning($"[RowColSelect] 無効な行インデックスです: {rowIndex}");
            return;
        }

        selectedRow = rowIndex;

        for (int i = 0; i < rowHighlightObjects.Count; i++)
        {
            if (rowHighlightObjects[i] != null)
            {
                // 選択されている行だけ表示、他は非表示
                rowHighlightObjects[i].SetActive(i == selectedRow);
            }
        }
    }

    /// <summary>
    /// 指定した列のハイライトを表示する
    /// </summary>
    /// <param name="colIndex">列インデックス</param>
    public void SelectCol(int colIndex)
    {
        ClearRowHighlight();

        if (colIndex < 0 || colIndex >= colHighlightObjects.Count)
        {
            Debug.LogWarning($"[RowColSelect] 無効な列インデックスです: {colIndex}");
            return;
        }

        selectedCol = colIndex;

        for (int i = 0; i < colHighlightObjects.Count; i++)
        {
            if (colHighlightObjects[i] != null)
            {
                // 選択されている列だけ表示、他は非表示
                colHighlightObjects[i].SetActive(i == selectedCol);
            }
        }
    }

    /// <summary>
    /// すべてのハイライトを非表示にする
    /// </summary>
    public void ClearHighlights()
    {
        ClearRowHighlight();
        ClearColHighlight();
        selectedRow = -1;
        selectedCol = -1;
    }

    private void ClearRowHighlight()
    {
        foreach (var obj in rowHighlightObjects)
        {
            if (obj != null) obj.SetActive(false);
        }
    }

    private void ClearColHighlight()
    {
        foreach (var obj in colHighlightObjects)
        {
            if (obj != null) obj.SetActive(false);
        }
    }
}