using UnityEngine;

[DisallowMultipleComponent]
public sealed class WheelAnimator : MonoBehaviour
{
    private Transform _wheelTransform;
    private RouletteSpinPlan _spinPlan;
    private float _startAngleDegrees;
    private float _targetAngleDegrees;
    private float _finalAngleDegrees;

    private RoulettePresentationConfig Config => GameConfig.Instance.PresentationConfig;

    public void BeginSpin(RouletteTableRig tableRig, RouletteSpinPlan spinPlan)
    {
        _wheelTransform = tableRig.WheelTransform;
        _spinPlan = spinPlan;

        _startAngleDegrees = _wheelTransform.localEulerAngles.y;
        _finalAngleDegrees = spinPlan.TargetWheelLocalAngleDegrees;

        var direction = Config.SpinClockwise ? -1f : 1f;
        _targetAngleDegrees = _finalAngleDegrees + (360f * spinPlan.WheelExtraRotations * direction);
        Sample(0f);
    }

    public void Sample(float elapsedSeconds)
    {
        var duration = Mathf.Max(0.01f, _spinPlan.WheelDurationSeconds);
        var normalizedTime = Mathf.Clamp01(elapsedSeconds / duration);
        var progress = EvaluateSpinProgress(normalizedTime);
        var currentAngle = Mathf.LerpUnclamped(_startAngleDegrees, _targetAngleDegrees, progress);
        var localEulerAngles = _wheelTransform.localEulerAngles;
        localEulerAngles.y = currentAngle;
        _wheelTransform.localEulerAngles = localEulerAngles;
    }

    public void Complete()
    {
        var localEulerAngles = _wheelTransform.localEulerAngles;
        localEulerAngles.y = _finalAngleDegrees;
        _wheelTransform.localEulerAngles = localEulerAngles;
    }

    private float EvaluateSpinProgress(float normalizedTime)
    {
        var curve = Config.SpinProgressCurve;
        var progress = curve != null
            ? curve.Evaluate(normalizedTime)
            : Mathf.SmoothStep(0f, 1f, normalizedTime);

        return Mathf.Clamp01(progress);
    }
}
