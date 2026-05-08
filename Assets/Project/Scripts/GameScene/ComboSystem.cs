using UnityEngine;
using TMPro;

public class ComboSystem : MonoBehaviour
{
    [SerializeField] float comboLimit = 1f;
    [SerializeField] TextMeshProUGUI comboText;

    public SlotSystem slotSystem;

    private int combo = 0;
    private float lastClearTime = -999f;
    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = comboText.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = comboText.gameObject.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
    }

    void Update()
    {
        if (combo <= 0) return;

        float elapsed = Time.time - lastClearTime;
        float remain = comboLimit - elapsed;

        if (remain <= 0)
        {
            combo = 0;
            canvasGroup.alpha = 0f;
            slotSystem.ConsumeStoredDrops();
        }
        else
        {
            canvasGroup.alpha = remain / comboLimit;
        }
    }

    public void OnMatch()
    {
        float now = Time.time;

        if (now - lastClearTime <= comboLimit)
            combo++;
        else
            combo = 1;

        lastClearTime = now;

        comboText.text = combo + " Combo!";
        canvasGroup.alpha = 1f;
    }
}
