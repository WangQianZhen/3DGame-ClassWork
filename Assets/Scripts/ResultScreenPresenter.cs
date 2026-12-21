using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class ResultScreenPresenter : MonoBehaviour
{
    [Header("結果頁文字，可留空")]
    [SerializeField] private Text textTimeValue;
    [SerializeField] private Text textScoreValue;
    [SerializeField] private Text textKillValue;
    [SerializeField] private Text textLevelValue;
    [SerializeField] private Text textMaxHealthValue;

    [Header("分數設定")]
    [SerializeField, Min(0)] private int pointsPerKill = 1;

    [Header("擊殺圖示")]
    [SerializeField] private Image killMarker;
    [SerializeField, Min(0)] private int maxVisibleMarkers = 60;
    private readonly System.Collections.Generic.List<Image> markers = new();

    public void ShowResults(float elapsedSeconds, int killCount, int level, float maxHealth)
    {
        killCount = Mathf.Max(0, killCount);
        ShowSurvivalTime(elapsedSeconds);
        if (textScoreValue != null) textScoreValue.text = ((long)killCount * Mathf.Max(0, pointsPerKill)).ToString();
        if (textKillValue != null) textKillValue.text = killCount.ToString();
        if (textLevelValue != null) textLevelValue.text = level.ToString();
        if (textMaxHealthValue != null) textMaxHealthValue.text = maxHealth.ToString("0.#");
        ShowKillMarkers(killCount);
    }

    public void ShowSurvivalTime(float elapsedSeconds)
    {
        if (textTimeValue == null) return;
        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(elapsedSeconds));
        textTimeValue.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private void ShowKillMarkers(int kills)
    {
        if (killMarker == null) return;
        if (markers.Count == 0) markers.Add(killMarker);
        int count = Mathf.Min(kills, Mathf.Max(0, maxVisibleMarkers));
        // Limit the decorative grid to its available area; the numeric kill count remains exact.
        Canvas.ForceUpdateCanvases();
        GridLayoutGroup grid = killMarker.GetComponentInParent<GridLayoutGroup>();
        if (grid != null)
        {
            Rect rect = ((RectTransform)grid.transform).rect;
            int columns = Mathf.Max(0, Mathf.FloorToInt((rect.width - grid.padding.horizontal + grid.spacing.x) / (grid.cellSize.x + grid.spacing.x)));
            int rows = Mathf.Max(0, Mathf.FloorToInt((rect.height - grid.padding.vertical + grid.spacing.y) / (grid.cellSize.y + grid.spacing.y)));
            count = Mathf.Min(count, columns * rows);
        }
        while (markers.Count < count)
            markers.Add(Instantiate(killMarker, killMarker.transform.parent, false));
        for (int i = 0; i < markers.Count; i++)
            markers[i].gameObject.SetActive(i < count);
    }
}
