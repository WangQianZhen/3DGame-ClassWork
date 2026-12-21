using DG.Tweening;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ResultPanelTween : MonoBehaviour
{
    [Header("動畫目標，可留空")]
    [SerializeField] private RectTransform scaleTarget;
    [SerializeField] private CanvasGroup fadeTarget;

    [Header("動畫參數")]
    [SerializeField, Min(0.01f)] private float duration = 0.35f;
    [SerializeField, Range(0.05f, 1f)] private float startScale = 0.85f;
    [SerializeField] private Ease scaleEase = Ease.OutBack;
    [SerializeField] private Ease fadeEase = Ease.OutQuad;

    private Sequence sequence;
    private Vector3 originalScale;
    private float originalAlpha;
    private bool captured;

    private void OnEnable()
    {
        if (scaleTarget == null && fadeTarget == null)
        {
            return;
        }

        if (scaleTarget != null)
        {
            originalScale = scaleTarget.localScale;
            scaleTarget.localScale = originalScale * startScale;
        }

        if (fadeTarget != null)
        {
            originalAlpha = fadeTarget.alpha;
            fadeTarget.alpha = 0f;
        }

        captured = true;
        float safeDuration = Mathf.Max(0.01f, duration);
        sequence = DOTween.Sequence().SetUpdate(true).Pause();

        if (scaleTarget != null)
        {
            sequence.Join(scaleTarget.DOScale(originalScale, safeDuration)
                .SetEase(scaleEase));
        }

        if (fadeTarget != null)
        {
            sequence.Join(DOTween.To(() => fadeTarget.alpha,
                value => fadeTarget.alpha = value, originalAlpha, safeDuration)
                .SetEase(fadeEase));
        }

        sequence.OnKill(() => sequence = null);
        sequence.Play();
    }

    private void OnDisable()
    {
        sequence?.Kill();

        if (!captured)
        {
            return;
        }

        if (scaleTarget != null)
        {
            scaleTarget.localScale = originalScale;
        }

        if (fadeTarget != null)
        {
            fadeTarget.alpha = originalAlpha;
        }

        captured = false;
    }

    private void OnDestroy()
    {
        sequence?.Kill();
    }
}
