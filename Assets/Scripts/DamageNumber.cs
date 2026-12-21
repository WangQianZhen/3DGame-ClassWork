using DG.Tweening;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DamageNumber : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private TMP_FontAsset fontAsset;
    [SerializeField, Min(0.01f)] private float duration = 0.22f;
    [SerializeField, Min(0f)] private float rise = 0.45f;
    [SerializeField, Min(0.1f)] private float fontSize = 6.5f;
    [SerializeField] private Color damageColor = new Color(1f, 0.25f, 0.28f, 1f);
    private Sequence animationSequence;
    private Camera viewCamera;
    private Transform followTarget;
    private Vector3 hitOffset;
    private Vector3 anchorPosition;
    private float riseOffset;

    private void Awake()
    {
        if (label != null) return;
        // The prefab can construct its world-space TMP label without any editor-only setup.
        GameObject textObject = new GameObject("DamageText", typeof(RectTransform));
        textObject.transform.SetParent(transform, false);
        TextMeshPro text = textObject.AddComponent<TextMeshPro>();
        if (fontAsset != null) text.font = fontAsset;
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = damageColor;
        text.outlineColor = Color.black;
        text.outlineWidth = 0.12f;
        text.rectTransform.sizeDelta = new Vector2(6f, 2f);
        label = text;
    }

    public void Play(float amount, Transform target = null)
    {
        if (label == null) { Destroy(gameObject); return; }

        viewCamera = Camera.main;
        followTarget = target;
        anchorPosition = transform.position;
        hitOffset = target != null ? anchorPosition - target.position : Vector3.zero;
        riseOffset = 0f;

        label.text = amount.ToString("0.##");
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = damageColor;
        label.alpha = 1f;
        UpdatePosition();

        // Tween the screen-relative rise, not the fixed world position.
        // Non-lethal hits follow the moving enemy throughout the effect.
        animationSequence = DOTween.Sequence();
        animationSequence.Join(DOTween.To(() => riseOffset, value => riseOffset = value, rise, duration)
            .SetEase(Ease.OutQuad));
        animationSequence.Join(DOTween.To(() => label.alpha, value => label.alpha = value, 0f, duration)
            .SetEase(Ease.InQuad));
        animationSequence.OnComplete(() => Destroy(gameObject));
    }

    private void LateUpdate()
    {
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (followTarget != null)
            anchorPosition = followTarget.position + hitOffset;

        Vector3 up = viewCamera != null ? viewCamera.transform.up : Vector3.up;
        if (viewCamera != null)
            transform.rotation = viewCamera.transform.rotation;

        transform.position = anchorPosition + up * (0.45f + riseOffset);
    }

    private void OnDestroy() => animationSequence?.Kill();
}
