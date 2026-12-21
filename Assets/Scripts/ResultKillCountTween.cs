using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class ResultKillCountTween : MonoBehaviour
{
    [Header("擊殺數演出")]
    [SerializeField] private GridLayoutGroup grid;
    [SerializeField] private Image imageTemplate;

    [Header("生成節奏")]
    [SerializeField, Min(0f)] private float startDelay = 0.35f;
    [SerializeField, Min(0.01f)] private float revealDuration = 2.4f;
    [SerializeField] private AnimationCurve spawnCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("圖示動畫")]
    [SerializeField, Min(1f)] private float startScale = 1.7f;
    [SerializeField, Min(0.01f)] private float iconDuration = 0.25f;
    [SerializeField] private Ease iconEase = Ease.OutQuad;

    private readonly List<Image> spawnedImages = new();
    private Tween revealTween;
    private Vector2 originalCellSize;
    private Vector2 originalSpacing;
    private GridLayoutGroup.Constraint originalConstraint;
    private int originalConstraintCount;
    private bool layoutCaptured;
    private int totalKills;
    private float progress;

    private void OnEnable()
    {
        if (grid == null || imageTemplate == null ||
            imageTemplate.gameObject == grid.gameObject ||
            imageTemplate.transform.parent != grid.transform)
        {
            return;
        }

        imageTemplate.gameObject.SetActive(false);
        GameManager manager = GameManager.Instance;
        if (manager == null || !manager.IsGameOver)
        {
            return;
        }

        Canvas.ForceUpdateCanvases();
        totalKills = Mathf.Max(0, manager.KillCount);
        if (totalKills == 0 || !ConfigureGrid(totalKills))
        {
            return;
        }

        progress = 0f;
        revealTween = DOTween.To(() => progress, value =>
            {
                progress = value;
                SpawnUntil(Mathf.CeilToInt(Mathf.Clamp01(value) * totalKills));
            }, 1f, Mathf.Max(0.01f, revealDuration))
            .SetDelay(Mathf.Max(0f, startDelay))
            .SetUpdate(true)
            .SetAutoKill(true)
            .SetRecyclable(false)
            .OnComplete(() => SpawnUntil(totalKills))
            .OnKill(() => revealTween = null);

        if (spawnCurve != null && spawnCurve.length >= 2)
        {
            revealTween.SetEase(spawnCurve);
        }
        else
        {
            revealTween.SetEase(Ease.InOutQuad);
        }

        revealTween.Play();
    }

    private void SpawnUntil(int targetCount)
    {
        targetCount = Mathf.Clamp(targetCount, 0, totalKills);

        // 曲線即使往回也不會移除已生成的圖示。
        while (spawnedImages.Count < targetCount)
        {
            Image icon = Instantiate(imageTemplate, grid.transform, false);
            spawnedImages.Add(icon);

            RectTransform rect = icon.rectTransform;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.localScale = Vector3.one * Mathf.Max(1f, startScale);
            icon.raycastTarget = false;
            icon.gameObject.SetActive(true);

            rect.DOScale(Vector3.one, Mathf.Max(0.01f, iconDuration))
                .SetEase(iconEase)
                .SetUpdate(true)
                .SetAutoKill(true)
                .Play();
        }
    }

    private bool ConfigureGrid(int count)
    {
        Rect area = ((RectTransform)grid.transform).rect;
        float width = area.width - grid.padding.horizontal;
        float height = area.height - grid.padding.vertical;

        if (width <= 0f || height <= 0f)
        {
            return false;
        }

        originalCellSize = grid.cellSize;
        originalSpacing = grid.spacing;
        originalConstraint = grid.constraint;
        originalConstraintCount = grid.constraintCount;
        layoutCaptured = true;

        float cellWidth = Mathf.Max(1f, originalCellSize.x);
        float cellHeight = Mathf.Max(1f, originalCellSize.y);
        float spacingX = Mathf.Max(0f, originalSpacing.x);
        float spacingY = Mathf.Max(0f, originalSpacing.y);

        int columns = Mathf.Max(1, Mathf.FloorToInt(
            (width + spacingX) / (cellWidth + spacingX)));
        int rows = Mathf.Max(1, Mathf.FloorToInt(
            (height + spacingY) / (cellHeight + spacingY)));

        // 超出原本格數時，依區域比例縮小格子，不丟棄任何擊殺圖示。
        if ((long)columns * rows < count)
        {
            columns = Mathf.Clamp(Mathf.CeilToInt(
                Mathf.Sqrt(count * (width / height) * (cellHeight / cellWidth))),
                1, count);
        }

        rows = Mathf.CeilToInt(count / (float)columns);
        float requiredWidth = columns * cellWidth + (columns - 1) * spacingX;
        float requiredHeight = rows * cellHeight + (rows - 1) * spacingY;
        float fit = Mathf.Min(1f, width / requiredWidth, height / requiredHeight);

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.cellSize = new Vector2(cellWidth, cellHeight) * fit;
        grid.spacing = new Vector2(spacingX, spacingY) * fit;
        return true;
    }

    private void OnDisable()
    {
        revealTween?.Kill();
        revealTween = null;

        foreach (Image icon in spawnedImages)
        {
            if (icon == null)
            {
                continue;
            }

            icon.rectTransform.DOKill();
            icon.gameObject.SetActive(false);
            Destroy(icon.gameObject);
        }

        spawnedImages.Clear();
        if (layoutCaptured && grid != null)
        {
            grid.cellSize = originalCellSize;
            grid.spacing = originalSpacing;
            grid.constraint = originalConstraint;
            grid.constraintCount = originalConstraintCount;
        }

        layoutCaptured = false;
    }
}
