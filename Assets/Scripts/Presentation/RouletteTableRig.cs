using UnityEngine;

[DisallowMultipleComponent]
public sealed class RouletteTableRig : MonoBehaviour
{
    private const string PreviewBallName = "CalibrationPreviewBall";
    
    [Header("Scene References")]
    [SerializeField] private Transform wheelTransform;
    [SerializeField] private Transform ballOrbitCenter;
    [SerializeField] private Transform ballContainer;
    [SerializeField] private Transform winningIndicatorAnchor;
    [SerializeField] private GameObject ballPrefab;

    [SerializeField] [HideInInspector] private bool previewPoseActive;
    [SerializeField] [HideInInspector] private bool hasStoredPreviewWheelRotation;
    [SerializeField] [HideInInspector] private Quaternion storedPreviewWheelLocalRotation;

    private RoulettePresentationConfig Config => GameConfig.Instance.PresentationConfig;
    public Transform WheelTransform => wheelTransform;
    public Transform BallOrbitCenter => ballOrbitCenter;
    public Transform BallContainer => ballContainer;
    public Transform WinningIndicatorAnchor => winningIndicatorAnchor;
    public GameObject BallPrefab => ballPrefab;
    public float ZeroPocketAngleDegrees => Config.ZeroPocketAngleDegrees;
    public bool PocketIndicesAdvanceClockwise => Config.PocketIndicesAdvanceClockwise;
    public float LandingAngleDegrees => Config.LandingAngleDegrees;
    public bool UseVariableLandingAngles => Config.UseVariableLandingAngles;
    public bool UseFullWheelLandingAngleVariation => Config.UseFullWheelLandingAngleVariation;
    public float MinimumLandingAngleDeltaDegrees => Config.MinimumLandingAngleDeltaDegrees;
    public Vector2 LandingAngleOffsetRangeDegrees => Config.LandingAngleOffsetRangeDegrees;
    public Vector2 PocketLocalOffsetRangeDegrees => Config.PocketLocalOffsetRangeDegrees;
    public Vector2Int WheelExtraRotationRange => Config.WheelExtraRotationRange;
    public Vector2Int BallExtraRotationRange => Config.BallExtraRotationRange;
    public float BallDurationScale => Config.BallDurationScale;
    public float WheelDurationRatioOfBall => Config.WheelDurationRatioOfBall;
    public float MinimumBallAfterWheelStopSeconds => Config.MinimumBallAfterWheelStopSeconds;
    public Vector2 OrbitDurationRangeSeconds => Config.OrbitDurationRangeSeconds;
    public Vector2 DropDurationRangeSeconds => Config.DropDurationRangeSeconds;
    public Vector2 SettleDurationRangeSeconds => Config.SettleDurationRangeSeconds;
    public float OuterBallRadius => Config.OuterBallRadius;
    public float InnerBallRadius => Config.InnerBallRadius;
    public float OuterBallHeight => Config.OuterBallHeight;
    public float InnerBallHeight => Config.InnerBallHeight;
    public float IndicatorHeight => Config.IndicatorHeight;
    public string PreviewPocketLabel => Config.PreviewPocketLabel;
    
    [ContextMenu("Roulette/Preview Calibration Pocket")]
    public void PreviewCalibrationPocketFromContext()
    {
        TryApplyCalibrationPreview(out _);
    }

    [ContextMenu("Roulette/Clear Calibration Preview")]
    public void ClearCalibrationPreviewFromContext()
    {
        ClearCalibrationPreview(true);
    }

    public bool TryApplyCalibrationPreview(out string message)
    {
        message = string.Empty;

        if (!RouletteNumber.TryParse(Config.PreviewPocketLabel, out var previewPocket))
        {
            message = $"'{Config.PreviewPocketLabel}' is not a valid roulette pocket label.";
            return false;
        }

        var ruleset = RouletteRuleset.Create(Config.VisualWheelVariant);
        if (!ruleset.ContainsPocket(previewPocket))
        {
            message = $"Pocket '{previewPocket}' is not valid for {Config.VisualWheelVariant} roulette.";
            return false;
        }

        if (!hasStoredPreviewWheelRotation)
        {
            storedPreviewWheelLocalRotation = wheelTransform.localRotation;
            hasStoredPreviewWheelRotation = true;
        }

        var targetWheelAngle = RouletteWheelMath.GetTargetWheelRotationDegrees(
            ruleset.GetWheelIndex(previewPocket),
            ruleset.PocketCount,
            Config.ZeroPocketAngleDegrees,
            Config.PocketIndicesAdvanceClockwise,
            Config.LandingAngleDegrees);

        var wheelEulerAngles = wheelTransform.localEulerAngles;
        wheelEulerAngles.y = targetWheelAngle;
        wheelTransform.localEulerAngles = wheelEulerAngles;

        previewPoseActive = true;
        message = $"Previewing pocket {previewPocket.Label}. Wheel Y rotation set to {targetWheelAngle:0.###} degrees.";
        return true;
    }

    public void RefreshCalibrationPreviewIfActive()
    {
        if (!previewPoseActive)
        {
            return;
        }

        TryApplyCalibrationPreview(out _);
    }

    public void ClearCalibrationPreview(bool restoreWheelRotation)
    {
        if (restoreWheelRotation && hasStoredPreviewWheelRotation)
        {
            wheelTransform.localRotation = storedPreviewWheelLocalRotation;
        }

        previewPoseActive = false;
        hasStoredPreviewWheelRotation = false;
        storedPreviewWheelLocalRotation = Quaternion.identity;
    }

    public Vector3 GetOrbitLocalPoint(float angleDegrees, float radius, float height)
    {
        return RouletteWheelMath.GetLocalPointOnCircle(angleDegrees, radius, height);
    }

    public Vector3 GetLandingWorldPoint(float radius, float height)
    {
        return ballOrbitCenter.TransformPoint(GetOrbitLocalPoint(Config.LandingAngleDegrees, radius, height));
    }

    public Vector3 GetWheelPocketWorldPoint(int wheelIndex, int pocketCount, float radius, float height)
    {
        var localAngle = RouletteWheelMath.GetPocketLocalAngleDegrees(
            wheelIndex,
            pocketCount,
            Config.ZeroPocketAngleDegrees,
            Config.PocketIndicesAdvanceClockwise);

        var localPoint = RouletteWheelMath.GetLocalPointOnCircle(localAngle, radius, height);
        return wheelTransform.TransformPoint(localPoint);
    }

    private void OnValidate()
    {
        RefreshCalibrationPreviewIfActive();
    }

    private void OnDrawGizmosSelected()
    {
        if (!Config.DrawCalibrationGizmos)
        {
            return;
        }

        DrawOrbitGizmos();
        DrawLandingGizmo();
        DrawWheelPocketGizmos();
        DrawPreviewPocketGizmo();
    }

    private void DrawOrbitGizmos()
    {
        Gizmos.color = Config.OrbitGizmoColor;
        DrawCircle(ballOrbitCenter.position, ballOrbitCenter.up, Config.OuterBallRadius);
        DrawCircle(ballOrbitCenter.position, ballOrbitCenter.up, Config.InnerBallRadius);
    }

    private void DrawLandingGizmo()
    {
        var outerPoint = GetLandingWorldPoint(Config.OuterBallRadius, Config.OuterBallHeight);
        var innerPoint = GetLandingWorldPoint(Config.InnerBallRadius, Config.InnerBallHeight);

        Gizmos.color = Config.LandingGizmoColor;
        Gizmos.DrawLine(ballOrbitCenter.position, outerPoint);
        Gizmos.DrawLine(outerPoint, innerPoint);
        Gizmos.DrawSphere(innerPoint, Config.GizmoMarkerRadius);
    }

    private void DrawWheelPocketGizmos()
    {
        var pocketCount = Config.VisualWheelVariant == RouletteVariant.American ? 38 : 37;
        Gizmos.color = Config.WheelPocketGizmoColor;

        for (var wheelIndex = 0; wheelIndex < pocketCount; wheelIndex++)
        {
            var pocketPoint = GetWheelPocketWorldPoint(wheelIndex, pocketCount, Config.InnerBallRadius, Config.InnerBallHeight);
            Gizmos.DrawSphere(pocketPoint, Config.GizmoMarkerRadius * 0.55f);
        }
    }

    private void DrawPreviewPocketGizmo()
    {
        if (!previewPoseActive || !RouletteNumber.TryParse(Config.PreviewPocketLabel, out var previewPocket))
        {
            return;
        }

        var ruleset = RouletteRuleset.Create(Config.VisualWheelVariant);
        if (!ruleset.ContainsPocket(previewPocket))
        {
            return;
        }

        var previewPocketPoint = GetWheelPocketWorldPoint(
            ruleset.GetWheelIndex(previewPocket),
            ruleset.PocketCount,
            Config.InnerBallRadius,
            Config.InnerBallHeight + 0.018f);

        Gizmos.color = Config.PreviewPocketGizmoColor;
        Gizmos.DrawSphere(previewPocketPoint, Config.GizmoMarkerRadius * 1.4f);
        Gizmos.DrawLine(GetLandingWorldPoint(Config.InnerBallRadius, Config.InnerBallHeight), previewPocketPoint);
    }

    private static void DrawCircle(Vector3 center, Vector3 normal, float radius, int segments = 48)
    {
        if (radius <= 0f)
        {
            return;
        }

        var rotation = Quaternion.FromToRotation(Vector3.up, normal.normalized);
        var previousPoint = center + (rotation * (Vector3.forward * radius));

        for (var segmentIndex = 1; segmentIndex <= segments; segmentIndex++)
        {
            var angle = (segmentIndex / (float)segments) * Mathf.PI * 2f;
            var nextPoint = center + (rotation * new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius));
            Gizmos.DrawLine(previousPoint, nextPoint);
            previousPoint = nextPoint;
        }
    }
}
