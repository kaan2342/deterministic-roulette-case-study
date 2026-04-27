using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class RouletteHUDController : MonoBehaviour
{
    [Serializable]
    public sealed class HistoryEntryBinding
    {
        public CanvasGroup CanvasGroup;
        public Image Background;
        public TMP_Text NumberText;

        public void SetVisible(bool visible)
        {
            if (CanvasGroup != null)
            {
                CanvasGroup.alpha = visible ? 1f : 0f;
            }
            else if (NumberText != null)
            {
                NumberText.gameObject.SetActive(visible);
            }
        }
    }

    [Serializable]
    public sealed class BetChipStackBinding
    {
        public string BetId;
        public CanvasGroup CanvasGroup;
        public TMP_Text AmountText;

        public void SetVisible(bool visible)
        {
            if (CanvasGroup != null)
            {
                CanvasGroup.alpha = visible ? 1f : 0f;
            }
            else if (AmountText != null)
            {
                AmountText.gameObject.SetActive(visible);
            }
        }
    }

    [Header("Bindings")]
    [SerializeField] private RouletteGameInstaller installer;
    [SerializeField] private RouletteGameFlowController flowController;

    [Header("Text")]
    [SerializeField] private TMP_Text totalBalanceText;
    [SerializeField] private TMP_Text currentBetText;

    [Header("Win Banner")]
    [SerializeField] private UISlideFadeGroup winBannerGroup;
    [SerializeField] private TMP_Text winBannerText;

    [Header("Buttons")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button undoButton;
    [SerializeField] private Button doubleBetButton;
    [SerializeField] private Button repeatBetButton;
    [SerializeField] private Button clearBetButton;

    [Header("Betting Controls")]
    [SerializeField] private RouletteChipSelectorButton[] chipButtons;
    [SerializeField] private RouletteBetButton[] betButtons;
    [SerializeField] private BetChipStackBinding[] chipStackBindings;

    [Header("History")]
    [SerializeField] private HistoryEntryBinding[] historyEntries;

    private RouletteScreenState _screenState = RouletteScreenState.BettingView;
    private int[] _chipDenominations = Array.Empty<int>();
    private int _selectedChipValue = 1;
    private bool _controlsLocked;

    public int SelectedChipValue => _selectedChipValue;

    private RouletteUIConfig UIConfig => GameConfig.Instance.UIConfig;
    private RouletteTextCatalog TextCatalog => GameConfig.Instance.TextCatalog;

    public void Initialize()
    {
        SubscribeToController();
        RefreshAll(_screenState);
    }

    private void Awake()
    {
        ConfigureChildControls();
        HideWinBannerInstant();
    }

    private void OnEnable()
    {
        AddButtonListeners();
        SubscribeChildControlEvents();
        RefreshAll(_screenState);
    }

    private void OnDisable()
    {
        RemoveButtonListeners();
        UnsubscribeChildControlEvents();
        UnsubscribeFromController();
    }

    public void RefreshAll(RouletteScreenState screenState)
    {
        _screenState = screenState;
        RefreshChipDenominations();
        RefreshText();
        RefreshHistory();
        RefreshChipStackViews();
        RefreshChipButtons();
        RefreshBetButtons();
        RefreshButtonInteractability();
    }

    public void SetControlsLocked(bool locked)
    {
        _controlsLocked = locked;
        RefreshButtonInteractability();
        RefreshChipButtons();
        RefreshBetButtons();
    }

    public void SelectChipValue(int chipValue)
    {
        if (chipValue <= 0)
        {
            return;
        }

        _selectedChipValue = chipValue;
        RefreshChipButtons();
    }

    public void RequestSpin()
    {
        flowController.RequestSpin();
    }

    public void RequestUndo()
    {
        flowController.RequestUndoLatestBet();
    }

    public void RequestDoubleBet()
    {
        flowController.RequestDoubleActiveBets();
    }

    public void RequestRepeatBet()
    {
        flowController.RequestRepeatPreviousBets();
    }

    public void RequestClearBet()
    {
        flowController.RequestClearActiveBets();
    }

    public void ShowRoundBanner(RoundResult roundResult)
    {
        if (roundResult == null || roundResult.TotalReturned <= 0)
        {
            HideWinBanner();
            return;
        }
        
        winBannerText.text = TextCatalog.FormatWinBanner(roundResult.TotalReturned);
        winBannerGroup.Show();
    }

    public void HideWinBanner()
    {
        winBannerGroup.Hide();
    }

    public void HideWinBannerInstant()
    {
        winBannerGroup.SetInstantHidden();
        winBannerText.text = string.Empty;
    }

    private void RefreshChipDenominations()
    {
        _chipDenominations = installer.GetChipDenominations();
        if (_chipDenominations == null || _chipDenominations.Length == 0)
        {
            _chipDenominations = new[] { 1 };
        }

        var selectedValueIsValid = false;
        for (var index = 0; index < _chipDenominations.Length; index++)
        {
            if (_chipDenominations[index] == _selectedChipValue)
            {
                selectedValueIsValid = true;
                break;
            }
        }

        if (!selectedValueIsValid)
        {
            _selectedChipValue = _chipDenominations[0];
        }
    }

    private void ConfigureChildControls()
    {
        for (var index = 0; index < chipButtons.Length; index++)
        {
            var chipButton = chipButtons[index];
            if (chipButton == null)
            {
                continue;
            }

            if (chipButton.ChipValue <= 0 && index < _chipDenominations.Length)
            {
                chipButton.SetChipValue(_chipDenominations[index]);
            }
        }
    }

    private void AddButtonListeners()
    {
        spinButton.onClick.AddListener(RequestSpin);
        undoButton.onClick.AddListener(RequestUndo);
        doubleBetButton.onClick.AddListener(RequestDoubleBet);
        repeatBetButton.onClick.AddListener(RequestRepeatBet);
        clearBetButton.onClick.AddListener(RequestClearBet);
    }

    private void RemoveButtonListeners()
    {
        spinButton.onClick.RemoveListener(RequestSpin);
        undoButton.onClick.RemoveListener(RequestUndo);
        doubleBetButton.onClick.RemoveListener(RequestDoubleBet);
        repeatBetButton.onClick.RemoveListener(RequestRepeatBet);
        clearBetButton.onClick.RemoveListener(RequestClearBet);
    }

    private void SubscribeChildControlEvents()
    {
        for (var index = 0; index < chipButtons.Length; index++)
        {
            var chipButton = chipButtons[index];
            if (chipButton == null)
            {
                continue;
            }

            chipButton.ChipSelected += HandleChipSelected;
        }

        for (var index = 0; index < betButtons.Length; index++)
        {
            var betButton = betButtons[index];
            if (betButton == null)
            {
                continue;
            }

            betButton.BetRequested += HandleBetRequested;
        }
    }

    private void UnsubscribeChildControlEvents()
    {
        for (var index = 0; index < chipButtons.Length; index++)
        {
            var chipButton = chipButtons[index];
            if (chipButton == null)
            {
                continue;
            }

            chipButton.ChipSelected -= HandleChipSelected;
        }

        for (var index = 0; index < betButtons.Length; index++)
        {
            var betButton = betButtons[index];
            if (betButton == null)
            {
                continue;
            }

            betButton.BetRequested -= HandleBetRequested;
        }
    }

    private void HandleChipSelected(int chipValue)
    {
        SelectChipValue(chipValue);
    }

    private void HandleBetRequested(string betId)
    {
        flowController.TryPlaceBet(betId, _selectedChipValue);
    }

    private void SubscribeToController()
    {
        UnsubscribeFromController();
        installer.Controller.BettingStateChanged += HandleBettingStateChanged;
        installer.Controller.RoundResolved += HandleRoundResolved;
    }

    private void UnsubscribeFromController()
    {
        installer.Controller.BettingStateChanged -= HandleBettingStateChanged;
        installer.Controller.RoundResolved -= HandleRoundResolved;
    }

    private void HandleBettingStateChanged()
    {
        RefreshAll(_screenState);
    }

    private void HandleRoundResolved(RoundResult roundResult)
    {
        RefreshAll(_screenState);
    }

    private void RefreshText()
    {
        var session = installer.Controller.SessionState;
        totalBalanceText.text = RouletteFormatUtility.FormatChips(session.CurrentBankroll);
        currentBetText.text = RouletteFormatUtility.FormatChips(session.CurrentRound.TotalStakeOnTable);
    }

    private void RefreshHistory()
    {
        var history = installer.Controller.SessionState.HistoryEntries;
        for (var viewIndex = 0; viewIndex < historyEntries.Length; viewIndex++)
        {
            var binding = historyEntries[viewIndex];
            if (binding == null)
            {
                continue;
            }

            var historyIndex = history.Count - 1 - viewIndex;
            if (historyIndex < 0)
            {
                binding.SetVisible(false);
                continue;
            }

            var entry = history[historyIndex];
            binding.SetVisible(true);
            if (binding.NumberText != null)
            {
                binding.NumberText.text = entry.WinningPocketLabel;
                binding.NumberText.color = UIConfig.HistoryTextColor;
            }

            if (binding.Background != null)
            {
                binding.Background.color = UIConfig.GetHistoryColor(entry.WinningColor);
            }
        }
    }

    private void RefreshChipStackViews()
    {
        for (var index = 0; index < chipStackBindings.Length; index++)
        {
            chipStackBindings[index]?.SetVisible(false);
        }
        
        var activeBets = installer.Controller.SessionState.CurrentRound.ActiveBets;
        for (var betIndex = 0; betIndex < activeBets.Count; betIndex++)
        {
            var activeBet = activeBets[betIndex];
            var binding = FindChipStackBinding(activeBet.Definition.Id);
            if (binding == null)
            {
                continue;
            }

            binding.SetVisible(true);
            if (binding.AmountText != null)
            {
                binding.AmountText.text = RouletteFormatUtility.FormatChips(activeBet.TotalStake);
            }
        }
    }

    private void RefreshChipButtons()
    {
        var canInteract = CanInteractWithBettingUi();
        for (var index = 0; index < chipButtons.Length; index++)
        {
            var chipButton = chipButtons[index];
            if (chipButton == null)
            {
                continue;
            }

            chipButton.SetInteractable(canInteract);
            chipButton.SetSelected(chipButton.ChipValue == _selectedChipValue);
        }
    }

    private void RefreshBetButtons()
    {
        var canInteract = CanInteractWithBettingUi();
        for (var index = 0; index < betButtons.Length; index++)
        {
            betButtons[index]?.SetInteractable(canInteract);
        }
    }

    private void RefreshButtonInteractability()
    {
        var controller = installer.Controller;
        var canInteract = CanInteractWithBettingUi();
        var hasActiveBets = controller.SessionState.CurrentRound.TotalStakeOnTable > 0;
        
        spinButton.interactable = canInteract && flowController != null && flowController.CanRequestSpin();
        undoButton.interactable = canInteract && controller.CanUndoLatestBet();
        doubleBetButton.interactable = canInteract && controller.CanDoubleActiveBets();
        repeatBetButton.interactable = canInteract && controller.CanRepeatPreviousBets();
        clearBetButton.interactable = canInteract && hasActiveBets;
    }

    private bool CanInteractWithBettingUi()
    {
        return !_controlsLocked
            && _screenState == RouletteScreenState.BettingView
            && installer != null
            && installer.Controller.SessionState.CurrentRound.Phase == GamePhase.BettingOpen;
    }

    private BetChipStackBinding FindChipStackBinding(string betId)
    {
        for (var index = 0; index < chipStackBindings.Length; index++)
        {
            var binding = chipStackBindings[index];
            if (binding != null && string.Equals(binding.BetId, betId, StringComparison.Ordinal))
            {
                return binding;
            }
        }

        return null;
    }
}
