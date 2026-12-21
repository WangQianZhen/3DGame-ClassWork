using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class ResultScreenPresenter : MonoBehaviour
{
    private void Awake()
    {
        foreach (var button in GetComponentsInChildren<UnityEngine.UI.Button>(true))
            if (button.GetComponent<ButtonHoverTween>() == null)
                button.gameObject.AddComponent<ButtonHoverTween>();
    }

    [Header("結果頁文字，可留空")]
    [SerializeField] private Text textTimeValue;
    [SerializeField] private Text textScoreValue;
    [SerializeField] private Text textKillValue;
    [SerializeField] private Text textLevelValue;
    [SerializeField] private Text textMaxHealthValue;

    [Header("分數設定")]
    [SerializeField, Min(0)] private int pointsPerKill = 1;

    public void ShowResult(float elapsedSeconds, int killCount,
        int? level, float? maxHealth)
    {
        ShowSurvivalTime(elapsedSeconds);
        int safeKills = Mathf.Max(0, killCount);
        long score = (long)safeKills * Mathf.Max(0, pointsPerKill);

        SetText(textScoreValue, score.ToString());
        SetText(textKillValue, safeKills.ToString());
        SetText(textLevelValue, level?.ToString() ?? "-");
        SetText(textMaxHealthValue, maxHealth?.ToString("0.#") ?? "-");
    }

    public void ShowSurvivalTime(float elapsedSeconds)
    {
        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(elapsedSeconds));
        SetText(textTimeValue, $"{totalSeconds / 60:00}:{totalSeconds % 60:00}");
    }

    private static void SetText(Text target, string value)
    {
        if (target != null)
        {
            target.text = value;
        }
    }
}
