using DG.Tweening;
using UnityEngine;

public sealed class DeathVisual : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float duration = 0.3f;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private string colorProperty = "_BaseColor";
    private Material material;
    private Sequence animationSequence;

    public void Play(Transform poseSource = null)
    {
        if (poseSource != null) CopyChildPose(poseSource, transform);
        animationSequence = DOTween.Sequence();
        animationSequence.Join(transform.DOScale(Vector3.zero, duration).SetEase(Ease.InQuad));
        if (targetRenderer != null && targetRenderer.sharedMaterial != null &&
            targetRenderer.sharedMaterial.HasProperty(colorProperty))
        {
            material = targetRenderer.material;
            Color transparent = material.GetColor(colorProperty);
            transparent.a = 0f;
            animationSequence.Join(material.DOColor(transparent, colorProperty, duration));
        }
        animationSequence.OnComplete(() => Destroy(gameObject));
    }

    private static void CopyChildPose(Transform source, Transform target)
    {
        int count = Mathf.Min(source.childCount, target.childCount);
        for (int i = 0; i < count; i++)
        {
            Transform from = source.GetChild(i);
            Transform to = target.GetChild(i);
            to.localPosition = from.localPosition;
            to.localRotation = from.localRotation;
            to.localScale = from.localScale;
            CopyChildPose(from, to);
        }
    }

    private void OnDestroy()
    {
        animationSequence?.Kill();
        if (material != null) Destroy(material);
    }
}
