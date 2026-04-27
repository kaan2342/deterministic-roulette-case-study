using UnityEngine;

[DisallowMultipleComponent]
public sealed class BallAnimator : MonoBehaviour
{
    private const float TwoPi = Mathf.PI * 2f;

    private Transform _ballTransform;
    private Transform _orbitCenter;
    private RouletteTableRig _tableRig;
    private RouletteSpinPlan _spinPlan;
    private float _spinDirection;
    private float _startAngleDegrees;
    private float _targetAngleDegrees;
    private float _finalLandingAngleDegrees;
    private float _spinNoisePhaseRadians;
    private Vector3 _lastBallWorldPosition;
    private bool _hasLastBallWorldPosition;

    private RoulettePresentationConfig Config => GameConfig.Instance.PresentationConfig;

    public void BeginSpin(RouletteTableRig tableRig, RouletteSpinPlan spinPlan)
    {
        _tableRig = tableRig;
        _spinPlan = spinPlan;
        _orbitCenter = tableRig.BallOrbitCenter;
        EnsureBallInstance();

        _spinDirection = Config.OrbitClockwise ? -1f : 1f;
        _finalLandingAngleDegrees = spinPlan.FinalLandingAngleDegrees;
        _spinNoisePhaseRadians = Mathf.Repeat(
            (_finalLandingAngleDegrees * 12.9898f) + (spinPlan.BallExtraRotations * 78.233f),
            360f) * Mathf.Deg2Rad;
        _hasLastBallWorldPosition = false;

        var totalTravelDegrees = Mathf.Max(360f, spinPlan.BallExtraRotations * 360f);
        _startAngleDegrees = TryGetCurrentBallAngleDegrees(out var currentAngleDegrees)
            ? currentAngleDegrees
            : _finalLandingAngleDegrees;

        var directedDeltaToLanding = GetDirectedDeltaDegrees(
            _startAngleDegrees,
            _finalLandingAngleDegrees,
            _spinDirection);
        _targetAngleDegrees = _startAngleDegrees + directedDeltaToLanding + (_spinDirection * totalTravelDegrees);

        Sample(0f);
    }

    public void Sample(float elapsedSeconds)
    {
        var orbitDuration = _spinPlan.OrbitDurationSeconds;
        var dropDuration = _spinPlan.DropDurationSeconds;
        var settleDuration = _spinPlan.SettleDurationSeconds;
        var totalDuration = orbitDuration + dropDuration + settleDuration;
        var clampedElapsed = Mathf.Clamp(elapsedSeconds, 0f, totalDuration);
        var normalizedTime = totalDuration > 0f ? clampedElapsed / totalDuration : 1f;
        var angleDegrees = EvaluateContinuousAngle(normalizedTime);

        if (clampedElapsed <= orbitDuration)
        {
            SampleFastOrbit(clampedElapsed / orbitDuration, angleDegrees);
            return;
        }

        if (clampedElapsed <= orbitDuration + dropDuration)
        {
            var dropElapsed = clampedElapsed - orbitDuration;
            SampleDrop(dropElapsed / dropDuration, angleDegrees);
            return;
        }

        var settleElapsed = clampedElapsed - orbitDuration - dropDuration;
        SampleSettle(settleElapsed / settleDuration, angleDegrees);
    }

    public void Complete()
    {
        var finalPoint = _tableRig.GetOrbitLocalPoint(
            _finalLandingAngleDegrees,
            _tableRig.InnerBallRadius,
            _tableRig.InnerBallHeight);

        _ballTransform.position = _orbitCenter.TransformPoint(finalPoint);
    }

    private float EvaluateContinuousAngle(float normalizedTime)
    {
        var curve = Config.AngularDecelerationCurve;
        var progress = curve.Evaluate(normalizedTime);

        return Mathf.LerpUnclamped(_startAngleDegrees, _targetAngleDegrees, Mathf.Clamp01(progress));
    }

    private void SampleFastOrbit(float phaseT, float angleDegrees)
    {
        var config = Config;
        var orbitCurve = config.FastOrbitCurve;
        var orbitProgress = orbitCurve != null ? Mathf.Clamp01(orbitCurve.Evaluate(phaseT)) : phaseT;
        var rimRelease = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.72f, 1f, phaseT));
        var rimBuzz = GetLayeredSine(phaseT, 18f, 31f, 0.65f);
        var radius = _tableRig.OuterBallRadius + (config.RimOutwardPressure * (1f - rimRelease));
        var bob = rimBuzz * config.OuterTrackBobAmplitude * (1f - (orbitProgress * 0.45f));

        SetBallPose(angleDegrees, radius, _tableRig.OuterBallHeight + bob);
    }

    private void SampleDrop(float phaseT, float angleDegrees)
    {
        var config = Config;
        var curve = config.DropCurve;
        var dropProgress = curve != null ? Mathf.Clamp01(curve.Evaluate(phaseT)) : phaseT;
        var rattleDecay = 1f - dropProgress;
        var angleRattle = GetLayeredSine(phaseT, 7f, 15f, 0.55f) * config.DropAngleRattleDegrees * rattleDecay;
        var radiusRattle = GetLayeredSine(phaseT, 9f, 23f, 0.45f) * config.DropRadiusRattle * rattleDecay;
        var heightRattle = Mathf.Abs(GetLayeredSine(phaseT, 10f, 19f, 0.5f)) * config.DropHeightRattle * rattleDecay;
        var radius = Mathf.Lerp(_tableRig.OuterBallRadius, _tableRig.InnerBallRadius, dropProgress);
        var height = Mathf.Lerp(_tableRig.OuterBallHeight + config.DropLiftHeight, _tableRig.InnerBallHeight, dropProgress);

        SetBallPose(
            angleDegrees + angleRattle,
            radius + radiusRattle,
            height + heightRattle);
    }

    private void SampleSettle(float phaseT, float angleDegrees)
    {
        var config = Config;
        var curve = config.SettleCurve;
        var settleProgress = curve != null ? Mathf.Clamp01(curve.Evaluate(phaseT)) : phaseT;
        var decay = 1f - settleProgress;
        var impact = Mathf.Pow(Mathf.Abs(Mathf.Sin((phaseT * Mathf.PI * 5.5f) + _spinNoisePhaseRadians)), 1.65f);
        var angleWobble = Mathf.Sin((phaseT * Mathf.PI * 5f) + _spinNoisePhaseRadians) * decay * config.SettleAngleWobbleDegrees;
        var radiusWobble = Mathf.Sin((phaseT * Mathf.PI * 4f) + (_spinNoisePhaseRadians * 0.7f)) * decay * config.SettleRadiusWobble;
        var bounceHeight = impact * decay * config.SettleBounceHeight;

        SetBallPose(
            angleDegrees + (-_spinDirection * angleWobble),
            _tableRig.InnerBallRadius + radiusWobble,
            _tableRig.InnerBallHeight + bounceHeight);
    }

    private float GetLayeredSine(float phaseT, float primaryFrequency, float secondaryFrequency, float secondaryWeight)
    {
        var primary = Mathf.Sin((phaseT * TwoPi * primaryFrequency) + _spinNoisePhaseRadians);
        var secondary = Mathf.Sin((phaseT * TwoPi * secondaryFrequency) + (_spinNoisePhaseRadians * 1.73f));
        return (primary + (secondary * secondaryWeight)) / (1f + secondaryWeight);
    }

    private void SetBallPose(float angleDegrees, float radius, float height)
    {
        var localPoint = _tableRig.GetOrbitLocalPoint(angleDegrees, radius, height);
        var worldPoint = _orbitCenter.TransformPoint(localPoint);

        ApplyVisualRoll(worldPoint);
        _ballTransform.position = worldPoint;
    }

    private void ApplyVisualRoll(Vector3 nextWorldPosition)
    {
        if (!Config.RotateBallVisual || !_hasLastBallWorldPosition)
        {
            _lastBallWorldPosition = nextWorldPosition;
            _hasLastBallWorldPosition = true;
            return;
        }

        var movement = nextWorldPosition - _lastBallWorldPosition;
        var distance = movement.magnitude;
        if (distance <= 0.00001f)
        {
            return;
        }

        var upAxis = _orbitCenter.up;
        var rollAxis = Vector3.Cross(upAxis, movement.normalized);
        if (rollAxis.sqrMagnitude <= 0.000001f)
        {
            return;
        }

        var rollDegrees = (distance / Config.VisualRollRadius) * Mathf.Rad2Deg;
        _ballTransform.rotation = Quaternion.AngleAxis(rollDegrees, rollAxis.normalized) * _ballTransform.rotation;
        _lastBallWorldPosition = nextWorldPosition;
    }

    private bool TryGetCurrentBallAngleDegrees(out float angleDegrees)
    {
        angleDegrees = 0f;

        var localPosition = _orbitCenter.InverseTransformPoint(_ballTransform.position);
        var planarDistanceSquared = (localPosition.x * localPosition.x) + (localPosition.z * localPosition.z);
        if (planarDistanceSquared < 0.000001f)
        {
            return false;
        }

        angleDegrees = RouletteWheelMath.NormalizeDegrees(Mathf.Atan2(localPosition.x, localPosition.z) * Mathf.Rad2Deg);
        return true;
    }

    private static float GetDirectedDeltaDegrees(float fromDegrees, float toDegrees, float direction)
    {
        var from = RouletteWheelMath.NormalizeDegrees(fromDegrees);
        var to = RouletteWheelMath.NormalizeDegrees(toDegrees);

        if (direction >= 0f)
        {
            return Mathf.Repeat(to - from, 360f);
        }

        return -Mathf.Repeat(from - to, 360f);
    }

    private void EnsureBallInstance()
    {
        if (_ballTransform != null)
        {
            return;
        }

        var ballContainer = _tableRig.BallContainer;

        var ballInstance = Instantiate(_tableRig.BallPrefab, ballContainer);
        ballInstance.name = $"{_tableRig.BallPrefab.name}_Runtime";
        _ballTransform = ballInstance.transform;
    }
}
