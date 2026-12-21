using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class ButtonHoverTween : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform scaleTarget;
    [SerializeField] private float minScale = 1.02f;
    [SerializeField] private float maxScale = 1.08f;
    [SerializeField] private float breathDuration = 0.6f;
    [SerializeField] private Ease breathEase = Ease.InOutSine;
    [SerializeField] private float enterDuration = 0.15f;
    [SerializeField] private float exitDuration = 0.15f;
    [SerializeField] private Ease transitionEase = Ease.OutQuad;
    [SerializeField] private float pressedScale = 0.95f;
    [SerializeField] private bool ignoreTimeScale = true;
    private Button button;
    private Vector3 baseline;
    private Tween motion;
    private bool hovered, pressed, engaged;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (scaleTarget == null) scaleTarget = (RectTransform)transform;
        baseline = scaleTarget.localScale;
    }

    private bool Ready => button != null && button.IsInteractable() && isActiveAndEnabled;
    private void Move(float factor, float seconds, TweenCallback done = null)
    {
        motion?.Kill();
        motion = scaleTarget.DOScale(baseline * factor, Mathf.Max(0.01f, seconds))
            .SetEase(transitionEase).SetUpdate(ignoreTimeScale).OnComplete(done ?? (() => {}));
    }
    private void Breathe()
    {
        if (!Ready || !hovered || pressed) return;
        motion = scaleTarget.DOScale(baseline * maxScale, Mathf.Max(0.01f, breathDuration))
            .SetEase(breathEase).SetLoops(-1, LoopType.Yoyo).SetUpdate(ignoreTimeScale);
    }
    public void OnPointerEnter(PointerEventData e)
    {
        hovered = true;
        if (!Ready || pressed) return;
        engaged = true;
        Move(minScale, enterDuration, Breathe);
    }
    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;
        pressed = false;
        if (engaged) Move(1f, exitDuration, () => engaged = false);
    }
    public void OnPointerDown(PointerEventData e)
    {
        if (!Ready || e.button != PointerEventData.InputButton.Left) return;
        engaged = pressed = true;
        Move(pressedScale, 0.08f);
    }
    public void OnPointerUp(PointerEventData e)
    {
        if (!pressed || e.button != PointerEventData.InputButton.Left) return;
        pressed = false;
        if (Ready && hovered) Move(minScale, enterDuration, Breathe);
        else Move(1f, exitDuration, () => engaged = false);
    }
    private void Update()
    {
        if (engaged && !Ready) ResetMotion();
    }
    private void OnDisable() => ResetMotion();
    private void ResetMotion()
    {
        motion?.Kill();
        motion = null;
        if (engaged && scaleTarget != null) scaleTarget.localScale = baseline;
        hovered = pressed = engaged = false;
    }
}
