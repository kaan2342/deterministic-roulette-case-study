using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class UISlideFadeGroup : MonoBehaviour
{
    [Header("Bindings")]
    [SerializeField] private RectTransform target;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Positions")]
    [SerializeField] private Vector2 hiddenOffset = new(0f, -160f);

    [Header("Animation")]
    [SerializeField] [Min(0f)] private float duration = 0.25f;
    [SerializeField] private AnimationCurve easeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Vector2 _shownAnchoredPosition;
    private Coroutine _activeTween;

    public float Duration => duration;

    private Vector2 HiddenAnchoredPosition => _shownAnchoredPosition + hiddenOffset;

    private void Awake()
    {
        _shownAnchoredPosition = target.anchoredPosition;
    }

    private void OnValidate()
    {
        if (duration < 0f)
        {
            duration = 0f;
        }
    }

    public void Show()
    {
        StartTween(true);
    }

    public void Hide()
    {
        StartTween(false);
    }

    public void SetInstantVisible()
    {
        ApplyState(1f, _shownAnchoredPosition);
        SetInteractable(true);
    }

    public void SetInstantHidden()
    {
        ApplyState(0f, HiddenAnchoredPosition);
        SetInteractable(false);
    }

    public void SetInteractable(bool value)
    {
        canvasGroup.interactable = value;
        canvasGroup.blocksRaycasts = value;
    }

    private void StartTween(bool visible)
    {
        if (!isActiveAndEnabled)
        {
            if (visible)
            {
                SetInstantVisible();
            }
            else
            {
                SetInstantHidden();
            }

            return;
        }

        if (_activeTween != null)
        {
            StopCoroutine(_activeTween);
        }

        _activeTween = StartCoroutine(AnimateRoutine(visible));
    }

    private IEnumerator AnimateRoutine(bool visible)
    {
        if (!visible)
        {
            SetInteractable(false);
        }

        var startAlpha = canvasGroup.alpha;
        var endAlpha = visible ? 1f : 0f;
        var startPosition = target.anchoredPosition;
        var endPosition = visible ? _shownAnchoredPosition : HiddenAnchoredPosition;

        if (duration <= 0f)
        {
            ApplyState(endAlpha, endPosition);
            SetInteractable(visible);
            _activeTween = null;
            yield break;
        }

        var elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            var normalizedTime = Mathf.Clamp01(elapsed / duration);
            var easedTime = easeCurve != null ? easeCurve.Evaluate(normalizedTime) : normalizedTime;
            ApplyState(
                Mathf.Lerp(startAlpha, endAlpha, easedTime),
                Vector2.LerpUnclamped(startPosition, endPosition, easedTime));
            yield return null;
        }

        ApplyState(endAlpha, endPosition);
        SetInteractable(visible);
        _activeTween = null;
    }

    private void ApplyState(float alpha, Vector2 anchoredPosition)
    {
        canvasGroup.alpha = alpha;
        target.anchoredPosition = anchoredPosition;
    }
}
