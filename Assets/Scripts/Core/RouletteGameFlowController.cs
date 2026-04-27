using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RouletteGameFlowController : MonoBehaviour
{
    [Header("Bindings")]
    [SerializeField] private RouletteGameInstaller installer;
    [SerializeField] private SpinPresentationController spinPresentation;
    [SerializeField] private RouletteUIScreenController screenController;
    [SerializeField] private RouletteCameraTransitionController cameraTransitionController;
    [SerializeField] private RouletteHUDController hudController;

    private Coroutine _activeFlowRoutine;

    public RouletteScreenState CurrentState { get; private set; } = RouletteScreenState.BettingView;
    private RouletteFlowConfig FlowConfig => GameConfig.Instance.FlowConfig;
    private RouletteTextCatalog TextCatalog => GameConfig.Instance.TextCatalog;

    private void Awake()
    {
        if (FlowConfig.FlowOwnsNextRoundOpening)
        {
            spinPresentation.AutoOpenNextRoundAfterPresentation = false;
        }

        hudController.Initialize();
        screenController.SetBettingUIInstantVisible();
        screenController.HideResultReveal();

        if (FlowConfig.SnapCameraToBettingViewOnStart)
        {
            cameraTransitionController.SetInstantBettingView();
        }

        SetState(RouletteScreenState.BettingView);
    }

    public bool CanRequestSpin()
    {
        if (_activeFlowRoutine != null)
        {
            return false;
        }

        var round = installer.Controller.SessionState.CurrentRound;
        return CurrentState == RouletteScreenState.BettingView
            && round.Phase == GamePhase.BettingOpen
            && !spinPresentation.IsPresentationActive
            && (FlowConfig.AllowFreeSpin || round.TotalStakeOnTable > 0);
    }

    public void RequestSpin()
    {
        if (!CanRequestSpin())
        {
            return;
        }

        _activeFlowRoutine = StartCoroutine(SpinFlowRoutine());
    }

    public void TryPlaceBet(string betId, int chipValue)
    {
        if (CurrentState != RouletteScreenState.BettingView)
        {
            BetPlacementResult.CreateFailure(
                BetPlacementFailureReason.InvalidPhase,
                betId,
                chipValue,
                installer.Controller.SessionState.CurrentBankroll,
                TextCatalog.FormatInvalidScreenStateBet(CurrentState));
            return;
        }

        var result = installer.Controller.TryPlaceBet(betId, chipValue);
        if (result.Success)
        {
            hudController.HideWinBanner();
        }

        hudController.RefreshAll(CurrentState);
    }

    public void RequestUndoLatestBet()
    {
        if (CurrentState != RouletteScreenState.BettingView)
        {
            return;
        }

        if (!installer.Controller.TryUndoLatestBet())
        {
            return;
        }

        hudController.RefreshAll(CurrentState);
    }

    public void RequestDoubleActiveBets()
    {
        if (CurrentState != RouletteScreenState.BettingView)
        {
            return;
        }

        if (!installer.Controller.TryDoubleActiveBets())
        {
            return;
        }

        hudController.HideWinBanner();
        hudController.RefreshAll(CurrentState);
    }

    public void RequestRepeatPreviousBets()
    {
        if (CurrentState != RouletteScreenState.BettingView)
        {
            return;
        }

        if (!installer.Controller.TryRepeatPreviousBets())
        {
            return;
        }

        hudController.HideWinBanner();
        hudController.RefreshAll(CurrentState);
    }

    public void RequestClearActiveBets()
    {
        if (CurrentState != RouletteScreenState.BettingView)
        {
            return;
        }

        if (installer.Controller.SessionState.CurrentRound.TotalStakeOnTable <= 0)
        {
            return;
        }

        installer.Controller.RefundAndClearAllBets();
        hudController.RefreshAll(CurrentState);
    }

    private IEnumerator SpinFlowRoutine()
    {
        SetState(RouletteScreenState.RouletteSpinView);
        hudController.SetControlsLocked(true);
        hudController.HideWinBannerInstant();
        screenController.SetBettingInteractable(false);
        hudController.RefreshAll(CurrentState);

        // The flow deliberately locks betting before any animation starts. That keeps
        // the deterministic round snapshot stable while UI and camera presentation catch up.
        yield return screenController.HideBettingUIRoutine();
        yield return cameraTransitionController.TransitionToRouletteSpinViewRoutine();

        RoundResult completedRoundResult = null;
        var spinCompleted = false;

        void HandleSpinCompleted(RoundResult roundResult)
        {
            completedRoundResult = roundResult;
            spinCompleted = true;
        }

        spinPresentation.SpinCompleted += HandleSpinCompleted;
        var spinStarted = spinPresentation.TryStartSpin(out var message);
        if (!spinStarted)
        {
            spinPresentation.SpinCompleted -= HandleSpinCompleted;
            yield return RecoverToBettingViewRoutine();
            yield break;
        }

        while (!spinCompleted)
        {
            yield return null;
        }

        spinPresentation.SpinCompleted -= HandleSpinCompleted;

        var flowConfig = FlowConfig;
        if (flowConfig.ResultRevealDelay > 0f)
        {
            yield return new WaitForSeconds(flowConfig.ResultRevealDelay);
        }

        SetState(RouletteScreenState.ResultRevealView);
        hudController.RefreshAll(CurrentState);

        yield return screenController.ShowResultRevealRoutine(
            completedRoundResult.SpinResult.WinningPocket,
            completedRoundResult.SpinResult.WinningColor);

        if (flowConfig.ResultRevealDuration > 0f)
        {
            yield return new WaitForSeconds(flowConfig.ResultRevealDuration);
        }

        yield return screenController.HideResultRevealRoutine();

        OpenNextRoundIfNeeded();

        yield return cameraTransitionController.TransitionToBettingViewRoutine();

        SetState(RouletteScreenState.BettingView);
        hudController.RefreshAll(CurrentState);
        hudController.ShowRoundBanner(completedRoundResult);

        yield return screenController.ShowBettingUIRoutine();

        hudController.SetControlsLocked(false);
        hudController.RefreshAll(CurrentState);
        _activeFlowRoutine = null;
    }

    private IEnumerator RecoverToBettingViewRoutine()
    {
        screenController.HideResultReveal();
        yield return cameraTransitionController.TransitionToBettingViewRoutine();

        SetState(RouletteScreenState.BettingView);
        yield return screenController.ShowBettingUIRoutine();

        hudController.SetControlsLocked(false);
        hudController.RefreshAll(CurrentState);
        _activeFlowRoutine = null;
    }

    private void OpenNextRoundIfNeeded()
    {
        if (!FlowConfig.FlowOwnsNextRoundOpening)
        {
            return;
        }

        if (installer.Controller.SessionState.CurrentRound.Phase == GamePhase.RoundComplete)
        {
            installer.Controller.OpenBettingForNextRound();
            installer.TryAutoSaveSession(TextCatalog.FlowRoundCompletionSaveTrigger);
        }
    }

    private void SetState(RouletteScreenState state)
    {
        if (CurrentState == state)
        {
            return;
        }

        CurrentState = state;
    }
}
