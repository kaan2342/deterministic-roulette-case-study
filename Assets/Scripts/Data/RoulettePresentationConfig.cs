using UnityEngine;

[CreateAssetMenu(fileName = "RoulettePresentationConfig", menuName = "Joker Games/Deterministic Roulette/Presentation Config")]
public sealed class RoulettePresentationConfig : ScriptableObject
{
    [Header("Spin Presentation")]
    [SerializeField] [Min(0f)] private float postResultHoldDuration = 1f;
    [SerializeField] private bool autoOpenNextRoundAfterPresentation = true;

    [Header("Wheel Calibration")]
    [SerializeField] private float zeroPocketAngleDegrees = 216.3f;
    [SerializeField] private bool pocketIndicesAdvanceClockwise;
    [SerializeField] private float landingAngleDegrees;

    [Header("Spin Variation")]
    [SerializeField] private bool useVariableLandingAngles = true;
    [SerializeField] private bool useFullWheelLandingAngleVariation = true;
    [SerializeField] [Range(0f, 180f)] private float minimumLandingAngleDeltaDegrees = 45f;
    [SerializeField] private Vector2 landingAngleOffsetRangeDegrees = new(-110f, 110f);
    [SerializeField] private Vector2 pocketLocalOffsetRangeDegrees = new(-1.1f, 1.1f);
    [SerializeField] private Vector2Int wheelExtraRotationRange = new(6, 9);
    [SerializeField] private Vector2Int ballExtraRotationRange = new(8, 11);
    [SerializeField] [Min(0.1f)] private float ballDurationScale = 1.25f;
    [SerializeField] [Range(0.35f, 0.95f)] private float wheelDurationRatioOfBall = 0.62f;
    [SerializeField] [Min(0f)] private float minimumBallAfterWheelStopSeconds = 1.35f;
    [SerializeField] private Vector2 orbitDurationRangeSeconds = new(2.2f, 2.9f);
    [SerializeField] private Vector2 dropDurationRangeSeconds = new(0.7f, 0.95f);
    [SerializeField] private Vector2 settleDurationRangeSeconds = new(0.45f, 0.7f);

    [Header("Ball Path")]
    [SerializeField] [Min(0.05f)] private float outerBallRadius = 0.6f;
    [SerializeField] [Min(0.05f)] private float innerBallRadius = 0.34f;
    [SerializeField] [Min(0f)] private float outerBallHeight = 0.04f;
    [SerializeField] [Min(0f)] private float innerBallHeight = 0.01f;
    [SerializeField] [Min(0f)] private float indicatorHeight = 0.06f;

    [Header("Ball Animation")]
    [SerializeField] private bool orbitClockwise = true;
    [SerializeField] private AnimationCurve angularDecelerationCurve;
    [SerializeField] private AnimationCurve fastOrbitCurve;
    [SerializeField] private AnimationCurve dropCurve;
    [SerializeField] private AnimationCurve settleCurve;
    [SerializeField] [Min(0f)] private float rimOutwardPressure = 0.014f;
    [SerializeField] [Min(0f)] private float outerTrackBobAmplitude = 0.006f;
    [SerializeField] [Min(0f)] private float dropLiftHeight = 0.01f;
    [SerializeField] [Min(0f)] private float dropAngleRattleDegrees = 4.5f;
    [SerializeField] [Min(0f)] private float dropRadiusRattle = 0.014f;
    [SerializeField] [Min(0f)] private float dropHeightRattle = 0.012f;
    [SerializeField] [Min(0f)] private float settleAngleWobbleDegrees = 3f;
    [SerializeField] [Min(0f)] private float settleRadiusWobble = 0.007f;
    [SerializeField] [Min(0f)] private float settleBounceHeight = 0.006f;
    [SerializeField] private bool rotateBallVisual = true;
    [SerializeField] [Min(0.001f)] private float visualRollRadius = 0.018f;

    [Header("Wheel Animation")]
    [SerializeField] private bool spinClockwise;
    [SerializeField] private AnimationCurve spinProgressCurve;

    [Header("Calibration Gizmos")]
    [SerializeField] private bool drawCalibrationGizmos = true;
    [SerializeField] private RouletteVariant visualWheelVariant = RouletteVariant.European;
    [SerializeField] [Min(0.002f)] private float gizmoMarkerRadius = 0.0075f;
    [SerializeField] private Color landingGizmoColor;
    [SerializeField] private Color wheelPocketGizmoColor;
    [SerializeField] private Color orbitGizmoColor;

    [Header("Edit Mode Preview")]
    [SerializeField] private string previewPocketLabel = "0";
    [SerializeField] private Color previewPocketGizmoColor;

    public float PostResultHoldDuration => postResultHoldDuration;
    public bool AutoOpenNextRoundAfterPresentation => autoOpenNextRoundAfterPresentation;
    public float ZeroPocketAngleDegrees => zeroPocketAngleDegrees;
    public bool PocketIndicesAdvanceClockwise => pocketIndicesAdvanceClockwise;
    public float LandingAngleDegrees => landingAngleDegrees;
    public bool UseVariableLandingAngles => useVariableLandingAngles;
    public bool UseFullWheelLandingAngleVariation => useFullWheelLandingAngleVariation;
    public float MinimumLandingAngleDeltaDegrees => minimumLandingAngleDeltaDegrees;
    public Vector2 LandingAngleOffsetRangeDegrees => landingAngleOffsetRangeDegrees;
    public Vector2 PocketLocalOffsetRangeDegrees => pocketLocalOffsetRangeDegrees;
    public Vector2Int WheelExtraRotationRange => wheelExtraRotationRange;
    public Vector2Int BallExtraRotationRange => ballExtraRotationRange;
    public float BallDurationScale => ballDurationScale;
    public float WheelDurationRatioOfBall => wheelDurationRatioOfBall;
    public float MinimumBallAfterWheelStopSeconds => minimumBallAfterWheelStopSeconds;
    public Vector2 OrbitDurationRangeSeconds => orbitDurationRangeSeconds;
    public Vector2 DropDurationRangeSeconds => dropDurationRangeSeconds;
    public Vector2 SettleDurationRangeSeconds => settleDurationRangeSeconds;
    public float OuterBallRadius => outerBallRadius;
    public float InnerBallRadius => innerBallRadius;
    public float OuterBallHeight => outerBallHeight;
    public float InnerBallHeight => innerBallHeight;
    public float IndicatorHeight => indicatorHeight;
    public bool OrbitClockwise => orbitClockwise;
    public AnimationCurve AngularDecelerationCurve => angularDecelerationCurve;
    public AnimationCurve FastOrbitCurve => fastOrbitCurve;
    public AnimationCurve DropCurve => dropCurve;
    public AnimationCurve SettleCurve => settleCurve;
    public float RimOutwardPressure => rimOutwardPressure;
    public float OuterTrackBobAmplitude => outerTrackBobAmplitude;
    public float DropLiftHeight => dropLiftHeight;
    public float DropAngleRattleDegrees => dropAngleRattleDegrees;
    public float DropRadiusRattle => dropRadiusRattle;
    public float DropHeightRattle => dropHeightRattle;
    public float SettleAngleWobbleDegrees => settleAngleWobbleDegrees;
    public float SettleRadiusWobble => settleRadiusWobble;
    public float SettleBounceHeight => settleBounceHeight;
    public bool RotateBallVisual => rotateBallVisual;
    public float VisualRollRadius => visualRollRadius;
    public bool SpinClockwise => spinClockwise;
    public AnimationCurve SpinProgressCurve => spinProgressCurve;
    public bool DrawCalibrationGizmos => drawCalibrationGizmos;
    public RouletteVariant VisualWheelVariant => visualWheelVariant;
    public float GizmoMarkerRadius => gizmoMarkerRadius;
    public Color LandingGizmoColor => landingGizmoColor;
    public Color WheelPocketGizmoColor => wheelPocketGizmoColor;
    public Color OrbitGizmoColor => orbitGizmoColor;
    public string PreviewPocketLabel => previewPocketLabel;
    public Color PreviewPocketGizmoColor => previewPocketGizmoColor;
}
