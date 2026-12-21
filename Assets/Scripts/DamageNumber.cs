using DG.Tweening;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DamageNumber : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private TMP_FontAsset fontAsset;
    [SerializeField, Min(0.01f)] private float duration = 0.4f;
    [SerializeField, Min(0f)] private float rise = 1f;
    [SerializeField, Min(0.1f)] private float fontSize = 4.5f;
    [SerializeField] private Color damageColor = new Color(1f, 0.25f, 0.28f, 1f);
    private Sequence animationSequence;
    private Camera viewCamera;

    private void Awake()
    {
        if (label != null) return;
        // The prefab can construct its world-space TMP label without any editor-only setup.
        GameObject textObject = new GameObject("DamageText", typeof(RectTransform));
        textObject.transform.SetParent(transform, false);
        TextMeshPro text = textObject.AddComponent<TextMeshPro>();
        if (fontAsset != null) text.font = fontAsset;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = damageColor;
        text.outlineColor = Color.black;
        text.outlineWidth = 0.12f;
        text.rectTransform.sizeDelta = new Vector2(4f, 1.2f);
        label = text;
    }

    public void Play(float amount)
    {
        if (label == null) { Destroy(gameObject); return; }
        viewCamera = Camera.main;
        // A directly overhead camera cannot see world-Y movement as screen movement.
        Vector3 up = viewCamera != null ? viewCamera.transform.up : Vector3.up;
        if (viewCamera != null)
        {
            transform.rotation = viewCamera.transform.rotation;
            transform.position += up * 0.45f;
        }
        label.text = amount.ToString("0.##");
        label.color = damageColor;
        label.alpha = 1f;
        animationSequence = DOTween.Sequence();
        animationSequence.Join(transform.DOMove(transform.position + up * rise, duration).SetEase(Ease.OutQuad));
        animationSequence.Join(DOTween.To(() => label.alpha, value => label.alpha = value, 0f, duration).SetEase(Ease.InQuad));
        animationSequence.OnComplete(() => Destroy(gameObject));
    }

    private void LateUpdate()
    {
        if (viewCamera != null) transform.rotation = viewCamera.transform.rotation;
    }

    private void OnDestroy() => animationSequence?.Kill();
}
