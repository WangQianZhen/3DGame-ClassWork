using UnityEngine;
using DG.Tweening;

[DisallowMultipleComponent]
public class ScaleTween : MonoBehaviour
{
    [SerializeField] private Vector3 startScale = Vector3.one * 1.3f;
    [SerializeField] private Vector3 endScale = Vector3.one;
    [SerializeField, Min(0f)] private float duration = 0.35f;
    [SerializeField] private Ease ease = Ease.OutCubic;
    [SerializeField] private bool useCustomCurve;
    [SerializeField] private AnimationCurve customCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private bool playOnEnable = true;
    [SerializeField] private bool ignoreTimeScale = true;

    private Tween tween;

    private void OnEnable()
    {
        if (playOnEnable) Play();
    }

    public void Play()
    {
        Stop();
        transform.localScale = startScale;
        if (duration <= 0f)
        {
            transform.localScale = endScale;
            return;
        }

        tween = transform.DOScale(endScale, duration)
            .SetUpdate(ignoreTimeScale);
        if (useCustomCurve && customCurve != null)
            tween.SetEase(customCurve);
        else
            tween.SetEase(ease);
    }

    public void Stop()
    {
        tween?.Kill();
        tween = null;
    }

    private void OnDisable() => Stop();
    private void OnDestroy() => Stop();
}
