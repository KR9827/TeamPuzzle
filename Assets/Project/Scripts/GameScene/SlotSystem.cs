using System.Collections.Generic;
using UnityEngine;

public class SlotSystem : MonoBehaviour
{
    public PuzzleSystem puzzleSystem;

    [SerializeField] Transform slotParent;
    [SerializeField] GameObject slotIconPrefab;

    [SerializeField] float slotSpacing = 0.75f;

    private List<int> storedDrops = new List<int>();

    // -------------------------
    // 1コンボにつき1個だけ追加
    // -------------------------
    public void AddSlot(int type)
    {
        storedDrops.Add(type);

        GameObject icon = Instantiate(slotIconPrefab, slotParent);

        int index = slotParent.childCount - 1;
        float x = index * slotSpacing;

        icon.transform.localPosition = new Vector3(x, 0f, 0f);

        var sr = icon.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = puzzleSystem.dropPrefabs[type]
                .GetComponent<SpriteRenderer>()
                .sprite;
        }
    }

    // -------------------------
    // コンボ切れ → ストック消費
    // -------------------------
    public void ConsumeStoredDrops()
    {
        if (storedDrops.Count == 0) return;

        storedDrops.Clear();

        foreach (Transform child in slotParent)
            Destroy(child.gameObject);
    }
}
