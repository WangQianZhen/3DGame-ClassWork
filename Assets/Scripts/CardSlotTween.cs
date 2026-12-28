using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class CardSlotTween : MonoBehaviour
{
    [Header("入場設定")]
    [SerializeField, Min(0f)] private float startDelay;
    [SerializeField, Min(0f)] private float cardInterval = 0.15f;
    [SerializeField, Min(0.01f)] private float duration = 0.30f;
    [SerializeField, Min(0f)] private float startScale = 0.65f;
    [SerializeField, Min(0f)] private float endScale = 1f;
    [SerializeField, Range(0f, 1f)] private float startAlpha;
    [SerializeField, Range(0f, 1f)] private float endAlpha = 1f;
    [SerializeField] private Vector2 startOffset = new(0f, -36f);
    [SerializeField] private Ease scaleEase = Ease.OutBack;
    [SerializeField] private Ease moveEase = Ease.OutCubic;
    [SerializeField] private Ease fadeEase = Ease.OutQuad;
    [SerializeField] private bool useCustomCurve;
    [SerializeField] private AnimationCurve customCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private sealed class Slot
    {
        public CanvasGroup Group;
        public RectTransform Rect;
        public Vector2 Position;
        public Vector3 Scale;
        public float Alpha;
        public bool Interactable;
        public bool BlocksRaycasts;
    }

    private readonly List<Slot> slots = new();
    private readonly List<LayoutGroup> suspendedLayouts = new();
    private Sequence sequence;

    public void Play(UpgradeRewardCard[] cards, CanvasGroup panel = null,
        float panelFadeDuration = 0f, Action onComplete = null)
    {
        Stop();
        if (!isActiveAndEnabled || cards == null)
        {
            onComplete?.Invoke();
            return;
        }

        Canvas.ForceUpdateCanvases();
        sequence = DOTween.Sequence().SetUpdate(true).Pause();

        // Use the actual on-screen order, not the Inspector array order.
        var ordered = new List<UpgradeRewardCard>();
        foreach (UpgradeRewardCard card in cards)
            if (card != null && card.gameObject.activeInHierarchy && card.transform is RectTransform)
                ordered.Add(card);
        ordered.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));

        if (panel != null)
            sequence.Insert(0f, panel.DOFade(1f, Mathf.Max(0.01f, panelFadeDuration)).SetEase(Ease.OutQuad));

        // HorizontalLayoutGroup drives anchoredPosition. Temporarily suspend it so
        // the entrance offset is not overwritten by a layout rebuild.
        foreach (UpgradeRewardCard card in ordered)
        {
            var rect = (RectTransform)card.transform;
            if (rect.parent != null && rect.parent.TryGetComponent(out LayoutGroup layout)
                && layout.enabled && !suspendedLayouts.Contains(layout))
            {
                suspendedLayouts.Add(layout);
                layout.enabled = false;
            }
        }

        foreach (UpgradeRewardCard card in ordered)
        {
            var rect = (RectTransform)card.transform;
            if (!card.TryGetComponent(out CanvasGroup group))
                group = card.gameObject.AddComponent<CanvasGroup>();

            var slot = new Slot
            {
                Group = group,
                Rect = rect,
                Position = rect.anchoredPosition,
                Scale = rect.localScale,
                Alpha = group.alpha,
                Interactable = group.interactable,
                BlocksRaycasts = group.blocksRaycasts
            };

            float time = (panel != null ? Mathf.Max(0.01f, panelFadeDuration) : 0f)
                + startDelay + slots.Count * cardInterval;
            slots.Add(slot);
            group.interactable = false;
            group.blocksRaycasts = false;
            group.alpha = startAlpha;
            rect.localScale = slot.Scale * startScale;
            rect.anchoredPosition = slot.Position + startOffset;

            Tween scale = rect.DOScale(slot.Scale * endScale, duration).SetEase(scaleEase);
            if (useCustomCurve && customCurve != null && customCurve.length >= 2)
                scale.SetEase(customCurve);

            sequence.Insert(time, scale);
            sequence.Insert(time, rect.DOAnchorPos(slot.Position, duration).SetEase(moveEase));
            sequence.Insert(time, group.DOFade(endAlpha, duration).SetEase(fadeEase));
        }

        if (slots.Count == 0)
        {
            Debug.LogWarning("沒有可播放動畫的獎勵卡片。", this);
            Stop();
            onComplete?.Invoke();
            return;
        }

        sequence.OnComplete(() =>
        {
            sequence = null;
            RestoreInteraction();
            RestoreLayouts();
            onComplete?.Invoke();
        }).Play();
    }

    private void RestoreInteraction()
    {
        foreach (Slot slot in slots)
        {
            if (slot.Group == null)
                continue;

            slot.Group.interactable = slot.Interactable;
            slot.Group.blocksRaycasts = slot.BlocksRaycasts;
        }
    }

    private void RestoreLayouts()
    {
        foreach (LayoutGroup layout in suspendedLayouts)
            if (layout != null) layout.enabled = true;
        suspendedLayouts.Clear();
    }

    public void Stop()
    {
        sequence?.Kill();
        sequence = null;
        RestoreInteraction();

        foreach (Slot slot in slots)
        {
            if (slot.Rect != null)
            {
                slot.Rect.anchoredPosition = slot.Position;
                slot.Rect.localScale = slot.Scale;
            }

            if (slot.Group != null)
                slot.Group.alpha = slot.Alpha;
        }

        slots.Clear();
        RestoreLayouts();
    }

    private void OnDisable()
    {
        Stop();
    }
}
