using UnityEngine;

public class ElementFrame : MonoBehaviour
{
    [Header("フレーム設定 (0,1: Main / 2,3: Sub)")]
    [SerializeField] private SpriteRenderer frame1;
    [SerializeField] private SpriteRenderer frame2;
    [SerializeField] private SpriteRenderer frame3;
    [SerializeField] private SpriteRenderer frame4;

    /// <summary>
    /// キャラクターデータを受け取り、フレームの色を更新する
    /// </summary>
    public void UpdateFrames(CharacterData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[ElementFrame] CharacterDataがnullです。");
            return;
        }

        // Main属性の色を取得
        Color mainColor = GetElementColor(data.MainElementType);

        // Sub属性が 6（なし）の場合は Main と同じ色にする
        Color subColor;
        if (data.SubElementType == 6)
        {
            subColor = mainColor;
        }
        else
        {
            subColor = GetElementColor(data.SubElementType);
        }

        // Frame1, 2 は MainElementType に対応
        SetSpriteColor(frame1, mainColor);
        SetSpriteColor(frame2, mainColor);

        // Frame3, 4 は SubElementType に対応
        SetSpriteColor(frame3, subColor);
        SetSpriteColor(frame4, subColor);
    }

    /// <summary>
    /// 属性番号に対応する色を返す
    /// 0:赤, 1:青, 2:緑, 3:黄色, 4:紫
    /// </summary>
    private Color GetElementColor(int elementType)
    {
        switch (elementType)
        {
            case 0: return Color.red;                   // 赤
            case 1: return Color.blue;                  // 青
            case 2: return new Color(0f, 0.5f, 0f);     // 緑
            case 3: return Color.yellow;                // 黄色
            case 4: return new Color(0.5f, 0f, 0.5f);   // 紫
            default: 
                Debug.LogWarning($"[ElementFrame] 未定義または特殊な属性番号です: {elementType}");
                return Color.white;                     // デフォルト
        }
    }

    /// <summary>
    /// SpriteRendererの色を安全に変更するヘルパー
    /// </summary>
    private void SetSpriteColor(SpriteRenderer targetRenderer, Color color)
    {
        if (targetRenderer != null)
        {
            targetRenderer.color = color;
        }
    }
}