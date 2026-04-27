using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class RouletteResultRevealView : MonoBehaviour
{
    [Header("Bindings")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private RectTransform numberScaleRoot;

    private Coroutine _activeTween;

    private RouletteUIConfig UIConfig => GameConfig.Instance.UIConfig;

    private void Awake()
    {
        SetInstantHidden();
    }

    public IEnumerator ShowRoutine(RouletteNumber number, RouletteColor color)
    {
        ApplyContent(number.Label, color);
        yield return RunTween(true);
    }

    public IEnumerator HideRoutine()
    {
        yield return RunTween(false);
    }

    public void SetInstantHidden()
    {
        ApplyTweenState(0f, UIConfig.ResultScaleRange.x);
        SetInteractable(false);
    }

    private IEnumerator RunTween(bool visible)
    {
        if (_activeTween != null)
        {
            StopCoroutine(_activeTween);
            _activeTween = null;
        }

        yield return AnimateRoutine(visible);
    }

    private IEnumerator AnimateRoutine(bool visible)
    {
        if (visible)
        {
            SetInteractable(true);
        }

        var startAlpha = canvasGroup.alpha;
        var endAlpha = visible ? 1f : 0f;
        var uiConfig = UIConfig;
        var scaleRange = uiConfig.ResultScaleRange;
        var startScale = numberScaleRoot != null ? numberScaleRoot.localScale.x : scaleRange.x;
        var endScale = visible ? scaleRange.y : scaleRange.x;

        if (uiConfig.ResultFadeDuration <= 0f)
        {
            ApplyTweenState(endAlpha, endScale);
            SetInteractable(visible);
            _activeTween = null;
            yield break;
        }

        var elapsed = 0f;
        while (elapsed < uiConfig.ResultFadeDuration)
        {
            elapsed += Time.deltaTime;
            var normalizedTime = Mathf.Clamp01(elapsed / uiConfig.ResultFadeDuration);
            var easedTime = uiConfig.ResultEaseCurve != null ? uiConfig.ResultEaseCurve.Evaluate(normalizedTime) : normalizedTime;
            ApplyTweenState(
                Mathf.Lerp(startAlpha, endAlpha, easedTime),
                Mathf.Lerp(startScale, endScale, easedTime));
            yield return null;
        }

        ApplyTweenState(endAlpha, endScale);
        SetInteractable(visible);
        _activeTween = null;
    }

    private void ApplyContent(string numberLabel, RouletteColor color)
    {
        numberText.text = numberLabel;
        numberText.color = UIConfig.ResultNumberColor;

        backgroundImage.color = UIConfig.GetResultBackground(color);
    }

    private void ApplyTweenState(float alpha, float scale)
    {
        canvasGroup.alpha = alpha;

        numberScaleRoot.localScale = Vector3.one * scale;
    }

    private void SetInteractable(bool value)
    {
        canvasGroup.interactable = value;
        canvasGroup.blocksRaycasts = value;
    }
}
