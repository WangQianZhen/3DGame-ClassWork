using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using DG.Tweening;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class ButtonHoverTween : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform scaleTarget;
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private Color hoverTint = new Color(0.85f, 0.93f, 1f, 1f);
    [SerializeField] private float duration = 0.15f;
    [SerializeField] private Ease ease = Ease.OutQuad;
    private Button button;
    private Graphic graphic;
    private Vector3 baseline;
    private Color original;
    private Tween motion, tint;
    private bool engaged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        InstallAll();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => InstallAll();

    private static void InstallAll()
    {
        foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (b.GetComponent<ButtonHoverTween>() == null)
                b.gameObject.AddComponent<ButtonHoverTween>();
    }

    private void Awake()
    {
        button = GetComponent<Button>();
        if (scaleTarget == null) scaleTarget = transform as RectTransform;
        graphic = button.targetGraphic;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (!button.IsInteractable() || scaleTarget == null) return;
        if (!engaged)
        {
            baseline = scaleTarget.localScale;
            if (graphic != null) original = graphic.color;
            engaged = true;
        }
        Animate(true);
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (engaged) Animate(false);
    }

    private void Animate(bool hover)
    {
        motion?.Kill();
        tint?.Kill();
        float seconds = Mathf.Max(0.01f, duration);
        motion = scaleTarget.DOScale(baseline * (hover ? hoverScale : 1f), seconds)
            .SetEase(ease).SetUpdate(true);
        if (graphic != null)
        {
            Color target = hover ? Color.Lerp(original, hoverTint, 0.35f) : original;
            target.a = original.a;
            tint = graphic.DOColor(target, seconds).SetEase(ease).SetUpdate(true);
        }
        if (!hover) motion.OnComplete(() => engaged = false);
    }

    private void Update()
    {
        if (engaged && !button.IsInteractable()) ResetMotion();
    }

    // Reset before an upgrade card starts its own entrance animation.
    public void ResetVisual() => ResetMotion();

    private void OnDisable() => ResetMotion();

    private void ResetMotion()
    {
        motion?.Kill();
        tint?.Kill();
        if (engaged)
        {
            if (scaleTarget != null) scaleTarget.localScale = baseline;
            if (graphic != null) graphic.color = original;
        }
        engaged = false;
    }
}
