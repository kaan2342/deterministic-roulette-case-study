using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RouletteOperatorPanel : MonoBehaviour
{
    private const int MaxVisibleHistoryEntries = 8;

    private static readonly BetKind[] BetKindOrder =
    {
        BetKind.Straight,
        BetKind.Split,
        BetKind.Street,
        BetKind.Corner,
        BetKind.SixLine,
        BetKind.RedBlack,
        BetKind.EvenOdd,
        BetKind.HighLow,
        BetKind.Dozen,
        BetKind.Column,
    };

    private static readonly string[] BetKindLabels =
    {
        "Straight",
        "Split",
        "Street",
        "Corner",
        "Six Line",
        "Red / Black",
        "Even / Odd",
        "High / Low",
        "Dozens",
        "Columns",
    };

    [Header("Bindings")]
    [SerializeField] private RouletteGameInstaller installer;

    private bool showOverlay = true;
    private int selectedChipIndex;
    private int selectedBetKindIndex;
    private string forcedPocketInput;

    private Vector2 _scrollPosition;
    private RouletteVariant _cachedVariant;
    private BetDefinition[][] _definitionsByKind;
    private int[] _chipDenominations;
    private SpinPresentationController _spinPresentation;
    private SpinPresentationController _subscribedSpinPresentation;
    private string _statusMessage;
    private bool _statusIsError;

    private GUIStyle _titleStyle;
    private GUIStyle _sectionTitleStyle;
    private GUIStyle _labelStyle;
    private GUIStyle _bodyStyle;
    private GUIStyle _statusStyle;
    private GUIStyle _errorStyle;
    private GUIStyle _betButtonStyle;

    private RouletteOperatorPanelConfig PanelConfig => GameConfig.Instance.OperatorPanelConfig;

    private RouletteTextCatalog TextCatalog => GameConfig.Instance.TextCatalog;

    public void Initialize(RouletteGameInstaller sourceInstaller)
    {
        installer = sourceInstaller;
        ApplyDefaultForcedPocketInput();
        SetStatus(TextCatalog.Ready, false);
        RefreshChipDenominations();
        RefreshBetCache(true);
        ResolveSpinPresentation();
        SubscribeToSpinPresentationIfNeeded();
    }

    private void Reset()
    {
        installer = GetComponentInParent<RouletteGameInstaller>();
    }

    private void OnEnable()
    {
        ResolveSpinPresentation();
        SubscribeToSpinPresentationIfNeeded();
    }

    private void OnDisable()
    {
        UnsubscribeFromSpinPresentation();
    }

    private void Awake()
    {
        TryResolveInstaller();
        ApplyDefaultForcedPocketInput();
        SetStatus(TextCatalog.Ready, false);
        RefreshChipDenominations();
        RefreshBetCache(true);
        ResolveSpinPresentation();
        SubscribeToSpinPresentationIfNeeded();
    }

    private void OnGUI()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        HandleToggleEvent(Event.current);

        if (!showOverlay)
        {
            DrawCollapsedOpenControl();
            return;
        }

        if (!TryResolveInstaller())
        {
            DrawCollapsedOpenControl("Debug unavailable");
            return;
        }

        EnsureStyles();
        RefreshChipDenominations();
        RefreshBetCache(false);
        ResolveSpinPresentation();
        SubscribeToSpinPresentationIfNeeded();

        var panelConfig = PanelConfig;
        var panelHeight = Mathf.Max(panelConfig.MinimumPanelHeight, Screen.height - (panelConfig.PanelMargin * 2f));
        GUILayout.BeginArea(new Rect(panelConfig.PanelMargin, panelConfig.PanelMargin, panelConfig.PanelWidth, panelHeight), GUI.skin.box);
        _scrollPosition = GUILayout.BeginScrollView(_scrollPosition);

        DrawHeader();
        DrawSessionSection();
        DrawVariantSection();
        DrawChipSection();
        DrawForcedPocketSection();
        DrawBetCatalogSection();
        DrawActiveBetsSection();
        DrawRoundControlsSection();
        DrawLastRoundSection();
        DrawStatisticsSection();
        DrawHistorySection();
        DrawPersistenceSection();
        DrawStatusSection();

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private bool TryResolveInstaller()
    {
        if (installer != null)
        {
            return true;
        }

        installer = GetComponentInParent<RouletteGameInstaller>();
   
        return installer != null;
    }

    private bool ResolveSpinPresentation()
    {
        if (_spinPresentation != null)
        {
            return true;
        }

        if (installer != null && installer.PresentationController != null)
        {
            _spinPresentation = installer.PresentationController;
            return true;
        }

        _spinPresentation = FindFirstObjectByType<SpinPresentationController>();
        return _spinPresentation != null;
    }

    private void SubscribeToSpinPresentationIfNeeded()
    {
        if (!ResolveSpinPresentation() || _subscribedSpinPresentation == _spinPresentation)
        {
            return;
        }

        UnsubscribeFromSpinPresentation();
        _spinPresentation.SpinStarted += HandleSpinStarted;
        _spinPresentation.SpinCompleted += HandleSpinCompleted;
        _subscribedSpinPresentation = _spinPresentation;
    }

    private void UnsubscribeFromSpinPresentation()
    {
        if (_subscribedSpinPresentation == null)
        {
            return;
        }

        _subscribedSpinPresentation.SpinStarted -= HandleSpinStarted;
        _subscribedSpinPresentation.SpinCompleted -= HandleSpinCompleted;
        _subscribedSpinPresentation = null;
    }

    private void HandleSpinStarted()
    {
        SetStatus(TextCatalog.SpinPresentationStarted, false);
    }

    private void HandleSpinCompleted(RoundResult roundResult)
    {
        var statusMessage = RouletteFormatUtility.FormatRoundHeadline(roundResult);
        if (roundResult.Settlements.Count == 0)
        {
            statusMessage += $" | {TextCatalog.NoBetsPlaced}";
        }

        SetStatus(statusMessage, false);
    }

    private void EnsureStyles()
    {
        if (_titleStyle != null)
        {
            return;
        }

        _titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 16,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
        };

        _sectionTitleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 13,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
        };

        _labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontStyle = FontStyle.Bold,
            wordWrap = true,
        };

        _bodyStyle = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
        };

        _statusStyle = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            normal =
            {
                textColor = new Color(0.85f, 0.95f, 0.85f),
            },
        };

        _errorStyle = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            normal =
            {
                textColor = new Color(1f, 0.7f, 0.7f),
            },
        };

        _betButtonStyle = new GUIStyle(GUI.skin.button)
        {
            wordWrap = true,
            alignment = TextAnchor.MiddleLeft,
            fixedHeight = 34f,
        };
    }

    private void RefreshChipDenominations()
    {
        if (installer == null)
        {
            return;
        }

        var source = installer.GetChipDenominations();
        if (source == null || source.Length == 0)
        {
            return;
        }

        if (AreChipArraysEqual(_chipDenominations, source))
        {
            return;
        }

        _chipDenominations = new int[source.Length];
        Array.Copy(source, _chipDenominations, source.Length);
        selectedChipIndex = Mathf.Clamp(selectedChipIndex, 0, _chipDenominations.Length - 1);
    }

    private void RefreshBetCache(bool force)
    {
        if (installer == null)
        {
            return;
        }

        var variant = installer.Controller.SessionState.Variant;
        if (!force && _definitionsByKind != null && _cachedVariant == variant)
        {
            return;
        }

        var catalog = installer.Controller.SessionState.Ruleset.BetCatalog;
        _definitionsByKind = new BetDefinition[BetKindOrder.Length][];

        for (var kindIndex = 0; kindIndex < BetKindOrder.Length; kindIndex++)
        {
            var sourceDefinitions = catalog.GetDefinitionsByKind(BetKindOrder[kindIndex]);
            var copiedDefinitions = new BetDefinition[sourceDefinitions.Count];
            for (var definitionIndex = 0; definitionIndex < sourceDefinitions.Count; definitionIndex++)
            {
                copiedDefinitions[definitionIndex] = sourceDefinitions[definitionIndex];
            }

            _definitionsByKind[kindIndex] = copiedDefinitions;
        }

        _cachedVariant = variant;
        selectedBetKindIndex = Mathf.Clamp(selectedBetKindIndex, 0, BetKindOrder.Length - 1);
    }

    private void DrawHeader()
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label("Roulette Operator Panel", _titleStyle);
        if (GUILayout.Button("Close", GUILayout.Width(72f)))
        {
            showOverlay = false;
        }

        GUILayout.EndHorizontal();
        GUILayout.Label(
            "Runtime controls for chip selection, bet placement, deterministic next outcome, spin presentation, session persistence, and result review.",
            _bodyStyle);
        GUILayout.Space(8f);
    }

    private void DrawCollapsedOpenControl(string label = "Debug")
    {
        var panelConfig = PanelConfig;
        var rect = new Rect(
            panelConfig.PanelMargin,
            panelConfig.PanelMargin,
            panelConfig.CollapsedButtonWidth,
            panelConfig.CollapsedButtonHeight);
        if (GUI.Button(rect, label))
        {
            showOverlay = true;
        }
    }

    private void HandleToggleEvent(Event currentEvent)
    {
        var toggleKey = PanelConfig.ToggleKey;
        if (toggleKey == KeyCode.None
            || currentEvent == null
            || currentEvent.type != EventType.KeyDown
            || currentEvent.keyCode != toggleKey)
        {
            return;
        }

        showOverlay = !showOverlay;
        currentEvent.Use();
    }

    private void DrawSessionSection()
    {
        var session = installer.Controller.SessionState;
        var round = session.CurrentRound;

        BeginSection("Session");
        DrawInfoRow("Variant", RouletteFormatUtility.FormatVariant(session.Variant));
        DrawInfoRow("Phase", RouletteFormatUtility.FormatPhase(round.Phase));
        DrawInfoRow("Bankroll", RouletteFormatUtility.FormatChips(session.CurrentBankroll));
        DrawInfoRow("Stake On Table", RouletteFormatUtility.FormatChips(round.TotalStakeOnTable));
        DrawInfoRow("Completed Spins", RouletteFormatUtility.FormatChips(session.CompletedSpins));
        DrawInfoRow("Last Pocket", round.LastResolvedPocket.HasValue ? round.LastResolvedPocket.Value.Label : "None");
        DrawInfoRow("Presentation", _spinPresentation != null && _spinPresentation.IsPresentationActive ? "Active" : "Idle");
        EndSection();
    }

    private void DrawVariantSection()
    {
        var controller = installer.Controller;
        var currentVariant = controller.SessionState.Variant;
        var previousEnabled = GUI.enabled;
        GUI.enabled = previousEnabled && !IsSpinLocked();

        BeginSection("Variant");
        GUILayout.BeginHorizontal();
        if (GUILayout.Button(BuildSelectionLabel("European (0)", currentVariant == RouletteVariant.European)))
        {
            TrySwitchVariant(RouletteVariant.European);
        }

        if (GUILayout.Button(BuildSelectionLabel("American (0 / 00)", currentVariant == RouletteVariant.American)))
        {
            TrySwitchVariant(RouletteVariant.American);
        }

        GUILayout.EndHorizontal();
        EndSection();
        GUI.enabled = previousEnabled;
    }

    private void DrawChipSection()
    {
        var previousEnabled = GUI.enabled;
        GUI.enabled = previousEnabled && !IsSpinLocked();

        BeginSection("Chip Selection");

        if (_chipDenominations == null || _chipDenominations.Length == 0)
        {
            GUILayout.Label("No chip denominations available.", _errorStyle);
            EndSection();
            GUI.enabled = previousEnabled;
            return;
        }

        GUILayout.BeginHorizontal();
        for (var index = 0; index < _chipDenominations.Length; index++)
        {
            if (GUILayout.Button(BuildSelectionLabel(RouletteFormatUtility.FormatChips(_chipDenominations[index]), index == selectedChipIndex)))
            {
                selectedChipIndex = index;
                SetStatus(TextCatalog.FormatSelectedChip(_chipDenominations[index]), false);
            }
        }

        GUILayout.EndHorizontal();
        DrawInfoRow("Selected Chip", RouletteFormatUtility.FormatChips(GetSelectedChipValue()));
        EndSection();
        GUI.enabled = previousEnabled;
    }

    private void DrawForcedPocketSection()
    {
        var pendingPocket = installer.Controller.SessionState.CurrentRound.PendingForcedPocket;
        var previousEnabled = GUI.enabled;
        GUI.enabled = previousEnabled && !IsSpinLocked();

        BeginSection("Deterministic Next Outcome");
        DrawInfoRow("Queued Pocket", pendingPocket.HasValue ? pendingPocket.Value.Label : "Random");

        GUILayout.BeginHorizontal();
        GUILayout.Label("Pocket", _labelStyle, GUILayout.Width(52f));
        forcedPocketInput = GUILayout.TextField(forcedPocketInput, GUILayout.Width(96f));

        if (GUILayout.Button("Queue Next Pocket"))
        {
            QueueForcedPocket();
        }

        if (GUILayout.Button("Clear Queue"))
        {
            installer.Controller.ClearForcedPocket();
            SetStatus(TextCatalog.ClearedForcedPocket, false);
        }

        GUILayout.EndHorizontal();
        EndSection();
        GUI.enabled = previousEnabled;
    }

    private void DrawBetCatalogSection()
    {
        var previousEnabled = GUI.enabled;
        GUI.enabled = previousEnabled && !IsSpinLocked();

        BeginSection("Bet Placement");

        if (_definitionsByKind == null || _definitionsByKind.Length == 0)
        {
            GUILayout.Label("Bet catalog is not available yet.", _errorStyle);
            EndSection();
            GUI.enabled = previousEnabled;
            return;
        }

        selectedBetKindIndex = GUILayout.SelectionGrid(selectedBetKindIndex, BetKindLabels, 3);
        selectedBetKindIndex = Mathf.Clamp(selectedBetKindIndex, 0, _definitionsByKind.Length - 1);

        var selectedKind = BetKindOrder[selectedBetKindIndex];
        var visibleDefinitions = _definitionsByKind[selectedBetKindIndex];

        GUILayout.Space(6f);
        GUILayout.Label(
            $"{RouletteFormatUtility.FormatBetKind(selectedKind)} Bets ({visibleDefinitions.Length})",
            _labelStyle);

        for (var index = 0; index < visibleDefinitions.Length; index++)
        {
            var definition = visibleDefinitions[index];
            if (GUILayout.Button(RouletteFormatUtility.FormatBetButton(definition), _betButtonStyle))
            {
                TryPlaceBet(definition);
            }
        }

        EndSection();
        GUI.enabled = previousEnabled;
    }

    private void DrawActiveBetsSection()
    {
        var round = installer.Controller.SessionState.CurrentRound;
        var previousEnabled = GUI.enabled;

        BeginSection("Active Bets");
        if (round.ActiveBets.Count == 0)
        {
            GUILayout.Label("No active bets placed.", _bodyStyle);
        }
        else
        {
            for (var index = 0; index < round.ActiveBets.Count; index++)
            {
                GUILayout.Label(RouletteFormatUtility.FormatActiveBet(round.ActiveBets[index]), _bodyStyle);
            }
        }

        GUI.enabled = previousEnabled && !IsSpinLocked();
        if (GUILayout.Button("Refund And Clear All Bets"))
        {
            var refundedAmount = installer.Controller.RefundAndClearAllBets();
            SetStatus($"Refunded {RouletteFormatUtility.FormatChips(refundedAmount)} and cleared all active bets.", false);
        }

        EndSection();
        GUI.enabled = previousEnabled;
    }

    private void DrawRoundControlsSection()
    {
        var pendingPocket = installer.Controller.SessionState.CurrentRound.PendingForcedPocket;
        var isPresentationActive = _spinPresentation != null && _spinPresentation.IsPresentationActive;
        var buttonLabel = isPresentationActive
            ? "Spin In Progress..."
            : pendingPocket.HasValue
                ? $"Play Spin ({pendingPocket.Value.Label})"
                : "Play Spin (Random)";

        var previousEnabled = GUI.enabled;
        GUI.enabled = previousEnabled
            && !isPresentationActive
            && installer.Controller.SessionState.CurrentRound.Phase == GamePhase.BettingOpen;

        BeginSection("Round Control");
        if (GUILayout.Button(buttonLabel, GUILayout.Height(40f)))
        {
            if (_spinPresentation != null)
            {
                if (_spinPresentation.TryStartSpin(out var message))
                {
                    SetStatus(TextCatalog.SpinPresentationStarted, false);
                }
                else
                {
                    SetStatus(message, true);
                }
            }
            else
            {
                var roundResult = installer.Controller.ResolveRound();
                var statusMessage = RouletteFormatUtility.FormatRoundHeadline(roundResult);
                if (roundResult.Settlements.Count == 0)
                {
                    statusMessage += $" | {TextCatalog.NoBetsPlaced}";
                }

                SetStatus(statusMessage, false);
                installer.Controller.OpenBettingForNextRound();
            }
        }

        EndSection();
        GUI.enabled = previousEnabled;
    }

    private void DrawLastRoundSection()
    {
        var lastRoundResult = installer.Controller.SessionState.CurrentRound.LastRoundResult;

        BeginSection("Last Round");
        if (lastRoundResult == null)
        {
            GUILayout.Label("No round has been resolved yet.", _bodyStyle);
            EndSection();
            return;
        }

        GUILayout.Label(RouletteFormatUtility.FormatRoundHeadline(lastRoundResult), _bodyStyle);
        DrawInfoRow("Balance Before", RouletteFormatUtility.FormatChips(lastRoundResult.BalanceBeforeRound));
        DrawInfoRow("Total Staked", RouletteFormatUtility.FormatChips(lastRoundResult.TotalStaked));
        DrawInfoRow("Total Returned", RouletteFormatUtility.FormatChips(lastRoundResult.TotalReturned));
        DrawInfoRow("Balance After", RouletteFormatUtility.FormatChips(lastRoundResult.BalanceAfterRound));

        if (lastRoundResult.Settlements.Count > 0)
        {
            GUILayout.Space(4f);
            GUILayout.Label("Settlements", _labelStyle);
            for (var index = 0; index < lastRoundResult.Settlements.Count; index++)
            {
                GUILayout.Label(RouletteFormatUtility.FormatSettlement(lastRoundResult.Settlements[index]), _bodyStyle);
            }
        }

        EndSection();
    }

    private void DrawStatisticsSection()
    {
        var statistics = installer.Controller.SessionState.Statistics;

        BeginSection("Statistics");
        DrawInfoRow("Completed Rounds", RouletteFormatUtility.FormatChips(statistics.CompletedRounds));
        DrawInfoRow("Profitable / Losing", $"{RouletteFormatUtility.FormatChips(statistics.ProfitableRounds)} / {RouletteFormatUtility.FormatChips(statistics.LosingRounds)}");
        DrawInfoRow("Break Even", RouletteFormatUtility.FormatChips(statistics.BreakEvenRounds));
        DrawInfoRow("Forced / Random", $"{RouletteFormatUtility.FormatChips(statistics.ForcedRounds)} / {RouletteFormatUtility.FormatChips(statistics.RandomRounds)}");
        DrawInfoRow("Total Staked", RouletteFormatUtility.FormatChips(statistics.TotalStaked));
        DrawInfoRow("Total Returned", RouletteFormatUtility.FormatChips(statistics.TotalReturned));
        DrawInfoRow("Net Profit", RouletteFormatUtility.FormatSignedProfit(statistics.NetProfit));
        DrawInfoRow("Largest Profit", RouletteFormatUtility.FormatSignedProfit(statistics.LargestProfit));
        DrawInfoRow("Largest Loss", RouletteFormatUtility.FormatSignedProfit(statistics.LargestLoss));
        EndSection();
    }

    private void DrawHistorySection()
    {
        var historyEntries = installer.Controller.SessionState.HistoryEntries;

        BeginSection($"Spin History (Last {MaxVisibleHistoryEntries})");
        if (historyEntries.Count == 0)
        {
            GUILayout.Label("No resolved spins recorded yet.", _bodyStyle);
            EndSection();
            return;
        }

        var startIndex = Mathf.Max(0, historyEntries.Count - MaxVisibleHistoryEntries);
        for (var index = historyEntries.Count - 1; index >= startIndex; index--)
        {
            GUILayout.Label(RouletteFormatUtility.FormatHistoryEntry(historyEntries[index]), _bodyStyle);
        }

        EndSection();
    }

    private void DrawPersistenceSection()
    {
        var previousEnabled = GUI.enabled;
        GUI.enabled = previousEnabled && !IsSpinLocked();

        BeginSection("Persistence");
        DrawInfoRow("Save File", installer.GetSaveFilePath());
        DrawInfoRow("Saved Session", installer.HasSavedSession() ? "Available" : "None");

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Save Session"))
        {
            TrySaveSession();
        }

        if (GUILayout.Button("Load Session"))
        {
            TryLoadSession();
        }

        if (GUILayout.Button("Delete Save"))
        {
            TryDeleteSave();
        }

        GUILayout.EndHorizontal();

        if (GUILayout.Button("Fresh Start (Clear Live Session And Save)"))
        {
            TryStartFreshSession();
        }

        EndSection();
        GUI.enabled = previousEnabled;
    }

    private void DrawStatusSection()
    {
        BeginSection("Status");
        GUILayout.Label(_statusMessage, _statusIsError ? _errorStyle : _statusStyle);
        EndSection();
    }

    private void TrySwitchVariant(RouletteVariant variant)
    {
        var currentVariant = installer.Controller.SessionState.Variant;
        if (currentVariant == variant)
        {
            SetStatus(TextCatalog.FormatVariantAlreadySelected(variant), false);
            return;
        }

        installer.Controller.SetVariant(variant);
        RefreshBetCache(true);
        SetStatus(TextCatalog.FormatVariantSwitched(variant), false);
    }

    private void TrySaveSession()
    {
        if (installer.TrySaveSession(out var message))
        {
            SetStatus(message, false);
            return;
        }

        SetStatus(message, true);
    }

    private void TryLoadSession()
    {
        if (!installer.TryLoadSession(out var message))
        {
            SetStatus(message, true);
            return;
        }

        SynchronizeAfterSessionStateChange();
        SetStatus(message, false);
    }

    private void TryDeleteSave()
    {
        if (installer.TryDeleteSavedSession(out var message))
        {
            SetStatus(message, false);
            return;
        }

        SetStatus(message, true);
    }

    private void TryStartFreshSession()
    {
        if (!installer.TryStartFreshSession(out var message))
        {
            SetStatus(message, true);
            return;
        }

        SynchronizeAfterSessionStateChange();
        SetStatus(message, false);
    }

    private void QueueForcedPocket()
    {
        if (!RouletteNumber.TryParse(forcedPocketInput, out var pocket))
        {
            SetStatus(TextCatalog.FormatInvalidPocket(forcedPocketInput), true);
            return;
        }

        try
        {
            installer.Controller.QueueForcedPocket(pocket);
            SetStatus(TextCatalog.FormatQueuedForcedPocket(pocket), false);
        }
        catch (Exception exception)
        {
            SetStatus(exception.Message, true);
        }
    }

    private void TryPlaceBet(BetDefinition definition)
    {
        var chipValue = GetSelectedChipValue();
        var result = installer.Controller.TryPlaceBet(definition.Id, chipValue);

        if (!result.Success)
        {
            SetStatus(result.Message, true);
            return;
        }

        SetStatus(TextCatalog.FormatPlacedBet(chipValue, definition.DisplayName, result.StakeOnBet, result.CurrentBankroll), false);
    }

    private bool IsSpinLocked()
    {
        if (installer == null)
        {
            return false;
        }

        if (_spinPresentation != null && _spinPresentation.IsPresentationActive)
        {
            return true;
        }

        return installer.Controller.SessionState.CurrentRound.Phase != GamePhase.BettingOpen;
    }

    private int GetSelectedChipValue()
    {
        if (_chipDenominations == null || _chipDenominations.Length == 0)
        {
            return 1;
        }

        selectedChipIndex = Mathf.Clamp(selectedChipIndex, 0, _chipDenominations.Length - 1);
        return _chipDenominations[selectedChipIndex];
    }

    private void SynchronizeAfterSessionStateChange()
    {
        RefreshChipDenominations();
        RefreshBetCache(true);
        ResolveSpinPresentation();
        SubscribeToSpinPresentationIfNeeded();

        var pendingPocket = installer.Controller.SessionState.CurrentRound.PendingForcedPocket;
        if (pendingPocket.HasValue)
        {
            forcedPocketInput = pendingPocket.Value.Label;
        }
    }

    private void SetStatus(string message, bool isError)
    {
        _statusMessage = string.IsNullOrWhiteSpace(message) ? TextCatalog.Ready : message;
        _statusIsError = isError;
    }

    private void ApplyDefaultForcedPocketInput()
    {
        if (string.IsNullOrWhiteSpace(forcedPocketInput))
        {
            forcedPocketInput = PanelConfig.DefaultForcedPocketLabel;
        }
    }

    private void BeginSection(string title)
    {
        GUILayout.Label(title, _sectionTitleStyle);
        GUILayout.BeginVertical(GUI.skin.box);
    }

    private void EndSection()
    {
        GUILayout.EndVertical();
        GUILayout.Space(6f);
    }

    private void DrawInfoRow(string label, string value)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(label, _labelStyle, GUILayout.Width(120f));
        GUILayout.Label(value, _bodyStyle);
        GUILayout.EndHorizontal();
    }

    private static string BuildSelectionLabel(string label, bool isSelected)
    {
        return isSelected ? $"[X] {label}" : $"[ ] {label}";
    }

    private static bool AreChipArraysEqual(int[] left, int[] right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left == null || right == null || left.Length != right.Length)
        {
            return false;
        }

        for (var index = 0; index < left.Length; index++)
        {
            if (left[index] != right[index])
            {
                return false;
            }
        }

        return true;
    }
}
