using System;
using System.Collections;
using Unity.Collections;
using UnityEngine;
using Random = System.Random;

[DisallowMultipleComponent]
public sealed class SpinPresentationController : MonoBehaviour
{
    [Header("Bindings")]
    [SerializeField] private RouletteGameInstaller installer;
    [SerializeField] private RouletteTableRig tableRig;
    [SerializeField] private WheelAnimator wheelAnimator;
    [SerializeField] private BallAnimator ballAnimator;

    [Header("Last Spin Diagnostics")]
    [SerializeField, ReadOnly] private string lastWinningPocketLabel;
    [SerializeField, ReadOnly] private int lastWinningWheelIndex = -1;
    [SerializeField, ReadOnly] private float lastFinalLandingAngleDegrees;
    [SerializeField, ReadOnly] private float lastWheelTargetAngleDegrees;
    [SerializeField, ReadOnly] private float lastBallTargetAngleDegrees;
    [SerializeField, ReadOnly] private float lastPocketLocalOffsetDegrees;
    [SerializeField, ReadOnly] private float lastPresentationDurationSeconds;
    [SerializeField, ReadOnly] private float lastWheelDurationSeconds;
    [SerializeField, ReadOnly] private float lastBallAfterWheelStopSeconds;

    private Coroutine _activePresentationRoutine;
    private Random _presentationRandom;
    private float? _previousFinalLandingAngleDegrees;
    private bool _autoOpenNextRoundAfterPresentation = true;

    public bool IsPresentationActive => _activePresentationRoutine != null;
    public bool AutoOpenNextRoundAfterPresentation
    {
        set => _autoOpenNextRoundAfterPresentation = value;
    }

    private RoulettePresentationConfig PresentationConfig => GameConfig.Instance.PresentationConfig;
    private RouletteTextCatalog TextCatalog => GameConfig.Instance.TextCatalog;

    public event Action SpinStarted;
    public event Action<RoundResult> SpinCompleted;

    public void Initialize(RouletteGameInstaller sourceInstaller)
    {
        installer = sourceInstaller;
        _autoOpenNextRoundAfterPresentation = PresentationConfig.AutoOpenNextRoundAfterPresentation;
    }

    public bool TryStartSpin(out string message)
    {
        if (IsPresentationActive)
        {
            message = TextCatalog.SpinAlreadyActive;
            return false;
        }

        if (installer.Controller.SessionState.CurrentRound.Phase != GamePhase.BettingOpen)
        {
            message = TextCatalog.FormatInvalidSpinPhase(installer.Controller.SessionState.CurrentRound.Phase);
            return false;
        }

        RoundResult roundResult;
        try
        {
            roundResult = installer.Controller.ResolveRound();
        }
        catch (Exception exception)
        {
            message = exception.Message;
            return false;
        }

        _activePresentationRoutine = StartCoroutine(PlaySpinPresentation(roundResult));
        message = TextCatalog.SpinPresentationStarted;
        SpinStarted?.Invoke();
        return true;
    }

    private void Awake()
    {
        EnsurePresentationRandom();
        _autoOpenNextRoundAfterPresentation = PresentationConfig.AutoOpenNextRoundAfterPresentation;
    }

    private IEnumerator PlaySpinPresentation(RoundResult roundResult)
    {
        var ruleset = installer.Controller.SessionState.Ruleset;
        var spinPlan = RouletteSpinPlan.Create(
            roundResult,
            ruleset,
            tableRig,
            _presentationRandom,
            _previousFinalLandingAngleDegrees);
        StoreSpinPlanDebugInfo(spinPlan);

        wheelAnimator.BeginSpin(tableRig, spinPlan);
        ballAnimator.BeginSpin(tableRig, spinPlan);

        var duration = Mathf.Max(0.1f, spinPlan.TotalDurationSeconds);
        var elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            wheelAnimator.Sample(elapsed);
            ballAnimator.Sample(elapsed);
            yield return null;
        }

        wheelAnimator.Complete();
        ballAnimator.Complete();

        SpinCompleted?.Invoke(roundResult);

        if (PresentationConfig.PostResultHoldDuration > 0f)
        {
            yield return new WaitForSeconds(PresentationConfig.PostResultHoldDuration);
        }

        if (_autoOpenNextRoundAfterPresentation)
        {
            installer.Controller.OpenBettingForNextRound();
            installer.TryAutoSaveSession(TextCatalog.RoundCompletionSaveTrigger);
        }

        _activePresentationRoutine = null;
    }

    private void EnsurePresentationRandom()
    {
        if (_presentationRandom != null)
        {
            return;
        }

        // Presentation randomness is intentionally separate from gameplay RNG.
        // The chosen SpinResult remains deterministic; only the wheel's final table angle varies.
        var runtimeSeed = unchecked(Environment.TickCount ^ (GetInstanceID() * 397) ^ Guid.NewGuid().GetHashCode());
        _presentationRandom = new Random(runtimeSeed);
    }

    private void StoreSpinPlanDebugInfo(RouletteSpinPlan spinPlan)
    {
        lastWinningPocketLabel = spinPlan.WinningPocket.Label;
        lastWinningWheelIndex = spinPlan.WinningWheelIndex;
        lastFinalLandingAngleDegrees = spinPlan.FinalLandingAngleDegrees;
        lastWheelTargetAngleDegrees = spinPlan.TargetWheelLocalAngleDegrees;
        lastBallTargetAngleDegrees = spinPlan.BallTargetWorldAngleDegrees;
        lastPocketLocalOffsetDegrees = spinPlan.PocketLocalOffsetDegrees;
        lastPresentationDurationSeconds = spinPlan.TotalDurationSeconds;
        lastWheelDurationSeconds = spinPlan.WheelDurationSeconds;
        lastBallAfterWheelStopSeconds = spinPlan.BallAfterWheelStopSeconds;
        _previousFinalLandingAngleDegrees = spinPlan.FinalLandingAngleDegrees;
    }
}
