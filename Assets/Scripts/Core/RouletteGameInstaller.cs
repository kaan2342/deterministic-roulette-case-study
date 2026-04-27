using System.IO;
using UnityEngine;

public sealed class RouletteGameInstaller : MonoBehaviour
{
    private RouletteGameController _controller;
    private SpinPresentationController _presentationController;
    private SaveLoadService _saveLoadService;

    public RouletteGameController Controller => _controller ??= CreateController();
    private GameConfig Config => GameConfig.Instance;
    private RouletteTextCatalog TextCatalog => Config.TextCatalog;
    private SaveLoadService SaveLoadService => _saveLoadService ??= CreateSaveLoadService();
    public SpinPresentationController PresentationController => _presentationController;

    private void Awake()
    {
        TryAutoLoadSession();
        _ = Controller;
        InstallSpinPresentationIfNeeded();
        InstallOperatorPanelIfNeeded();
    }

    private void Start()
    {
        if (ResolveAutoRunDebugFlag())
        {
            RunConfiguredDebugSpin();
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && ResolveAutoSaveOnPauseFlag())
        {
            TryAutoSaveSession("application pause", requireAfterRoundFlag: false);
        }
    }

    private void OnApplicationQuit()
    {
        if (ResolveAutoSaveOnQuitFlag())
        {
            TryAutoSaveSession("application quit", requireAfterRoundFlag: false);
        }
    }
    
    [ContextMenu("Roulette/Debug Spin Configured")]
    private void RunConfiguredDebugSpin()
    {
        EnsureControllerIsReady();

        var shouldUseForcedPocket = ResolveUseForcedDebugPocketFlag();
        if (shouldUseForcedPocket)
        {
            var pocketLabel = ResolveForcedDebugPocketLabel();
            if (!RouletteNumber.TryParse(pocketLabel, out var forcedPocket))
            {
                Debug.LogWarning(TextCatalog.FormatInvalidDebugPocket(pocketLabel));
                Controller.ClearForcedPocket();
                LogRoundResult(Controller.ResolveRound(), false);
                Controller.OpenBettingForNextRound();
                return;
            }

            try
            {
                Controller.QueueForcedPocket(forcedPocket);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning(TextCatalog.FormatUnsupportedForcedPocket(forcedPocket, Controller.SessionState.Variant, exception.Message));
                Controller.ClearForcedPocket();
                LogRoundResult(Controller.ResolveRound(), false);
                Controller.OpenBettingForNextRound();
                return;
            }
        }
        else
        {
            Controller.ClearForcedPocket();
        }

        LogRoundResult(Controller.ResolveRound(), shouldUseForcedPocket);
        Controller.OpenBettingForNextRound();
    }

    private RouletteGameController CreateController()
    {
        var variant = Config.StartingVariant;
        var startingBankroll = Config.StartingBankroll;
        int? seed = Config.UseFixedDebugSeed
            ? Config.FixedDebugSeed
            : null;

        return new RouletteGameController(variant, startingBankroll, seed);
    }

    public int[] GetChipDenominations()
    {
        return Config.GetChipDenominations();
    }

    public string GetSaveFilePath()
    {
        return SaveLoadService.SaveFilePath;
    }

    public bool HasSavedSession()
    {
        return SaveLoadService.SaveExists();
    }

    public bool TrySaveSession(out string message)
    {
        var saveData = Controller.CreateSaveData();
        return SaveLoadService.TrySave(saveData, out message);
    }

    public bool TryLoadSession(out string message)
    {
        if (!SaveLoadService.TryLoad(out var saveData, out message))
        {
            return false;
        }

        var seed = Config.UseFixedDebugSeed
            ? Config.FixedDebugSeed
            : (int?)null;

        if (!RouletteGameController.TryCreateFromSaveData(saveData, seed, out var restoredController, out message))
        {
            return false;
        }

        _controller = restoredController;
        if (_presentationController != null)
        {
            _presentationController.Initialize(this);
        }

        return true;
    }

    public bool TryDeleteSavedSession(out string message)
    {
        return SaveLoadService.TryDelete(out message);
    }

    public bool TryStartFreshSession(out string message)
    {
        if (PresentationController != null && PresentationController.IsPresentationActive)
        {
            message = "Cannot start a fresh session while a spin presentation is active.";
            return false;
        }

        if (HasSavedSession() && !TryDeleteSavedSession(out message))
        {
            return false;
        }

        var variant = Config.StartingVariant;
        Controller.ResetForFreshStart(variant);
        if (_presentationController != null)
        {
            _presentationController.Initialize(this);
        }

        message = TextCatalog.FormatFreshSession(variant);
        return true;
    }

    private void EnsureControllerIsReady()
    {
        _ = Controller;
    }

    public void TryAutoSaveSession(string triggerLabel, bool requireAfterRoundFlag = true)
    {
        if (requireAfterRoundFlag && !ResolveAutoSaveAfterRoundFlag())
        {
            return;
        }

        if (_controller == null)
        {
            return;
        }

        if (!TrySaveSession(out var message))
        {
            Debug.LogWarning(TextCatalog.FormatAutoSaveFailure(triggerLabel, message));
        }
    }

    private void InstallSpinPresentationIfNeeded()
    {
        if (!Application.isPlaying || !ResolveAutoInstallPresentationFlag())
        {
            return;
        }

        _presentationController = GetComponentInChildren<SpinPresentationController>(true);
        if (_presentationController != null)
        {
            _presentationController.Initialize(this);
            return;
        }

        var presentationRoot = new GameObject("RoulettePresentation");
        presentationRoot.transform.SetParent(transform, false);

        _presentationController = presentationRoot.AddComponent<SpinPresentationController>();
        _presentationController.Initialize(this);
    }

    private void InstallOperatorPanelIfNeeded()
    {
        if (!Application.isPlaying || !ResolveAutoInstallOperatorPanelFlag())
        {
            return;
        }

        var existingPanel = GetComponentInChildren<RouletteOperatorPanel>(true);
        existingPanel.Initialize(this);
    }

    private bool ResolveAutoRunDebugFlag()
    {
        return Config.AutoRunDebugSpinOnPlay;
    }

    private void TryAutoLoadSession()
    {
        if (!ResolveAutoLoadSaveFlag())
        {
            return;
        }

        if (!HasSavedSession())
        {
            return;
        }

        if (!TryLoadSession(out var message))
        {
            Debug.LogWarning(TextCatalog.FormatAutoLoadFailure(message));
        }
    }

    private SaveLoadService CreateSaveLoadService()
    {
        var fileName = Config.SaveFileName;
        var savePath = Path.Combine(Application.persistentDataPath, fileName);
        return new SaveLoadService(savePath);
    }

    private bool ResolveAutoLoadSaveFlag()
    {
        return Config.AutoLoadSavedSessionOnPlay;
    }

    private bool ResolveAutoSaveAfterRoundFlag()
    {
        return Config.AutoSaveAfterRound;
    }

    private bool ResolveAutoSaveOnPauseFlag()
    {
        return Config.AutoSaveOnApplicationPause;
    }

    private bool ResolveAutoSaveOnQuitFlag()
    {
        return Config.AutoSaveOnApplicationQuit;
    }

    private bool ResolveUseForcedDebugPocketFlag()
    {
        return Config.UseForcedDebugOutcome;
    }

    private string ResolveForcedDebugPocketLabel()
    {
        return Config.ForcedDebugPocketLabel;
    }

    private bool ResolveAutoInstallOperatorPanelFlag()
    {
        return Config.AutoInstallOperatorPanelInPlayMode;
    }

    private bool ResolveAutoInstallPresentationFlag()
    {
        return Config.AutoInstallSpinPresentationInPlayMode;
    }

    private void LogRoundResult(RoundResult roundResult, bool expectedForcedFlow)
    {
        var session = Controller.SessionState;
        var ruleset = session.Ruleset;
        var sourceLabel = session.CurrentRound.LastResolutionUsedForcedPocket ? "Forced" : "Random";
        var winningPocket = roundResult.SpinResult.WinningPocket;
        var wheelIndex = ruleset.GetWheelIndex(winningPocket);
        var color = ruleset.GetPocketColor(winningPocket);

        Debug.Log(
            $"[Roulette Debug] Variant={session.Variant} Pocket={winningPocket} Color={color} WheelIndex={wheelIndex} Source={sourceLabel} " +
            $"Spins={session.CompletedSpins} ForcedRequested={expectedForcedFlow} Staked={roundResult.TotalStaked} Returned={roundResult.TotalReturned} Net={roundResult.NetChange}");
    }
}