using UnityEngine;

[CreateAssetMenu(fileName = "RouletteTextCatalog", menuName = "Joker Games/Deterministic Roulette/Text Catalog")]
public sealed class RouletteTextCatalog : ScriptableObject
{
    [Header("Status")]
    [SerializeField] private string ready;
    [SerializeField] private string noBetsPlaced;
    [SerializeField] private string spinPresentationStarted;
    [SerializeField] private string clearedForcedPocket;
    [SerializeField] private string roundCompletionSaveTrigger;
    [SerializeField] private string flowRoundCompletionSaveTrigger;

    [Header("Templates")]
    [SerializeField] private string invalidScreenStateBetTemplate;
    [SerializeField] private string refundedActiveBetsTemplate;
    [SerializeField] private string selectedChipTemplate;
    [SerializeField] private string invalidPocketTemplate;
    [SerializeField] private string queuedForcedPocketTemplate;
    [SerializeField] private string placedBetTemplate;
    [SerializeField] private string variantAlreadySelectedTemplate;
    [SerializeField] private string variantSwitchedTemplate;
    [SerializeField] private string winBannerTemplate;
    [SerializeField] private string freshSessionTemplate;
    [SerializeField] private string autoSaveFailureTemplate;
    [SerializeField] private string autoLoadFailureTemplate;
    [SerializeField] private string invalidDebugPocketTemplate;
    [SerializeField] private string unsupportedForcedPocketTemplate;

    [Header("Spin Presentation")]
    [SerializeField] private string spinAlreadyActive;
    [SerializeField] private string invalidSpinPhaseTemplate;

    public string Ready => ready;
    public string NoBetsPlaced => noBetsPlaced;
    public string SpinPresentationStarted => spinPresentationStarted;
    public string ClearedForcedPocket => clearedForcedPocket;
    public string RoundCompletionSaveTrigger => roundCompletionSaveTrigger;
    public string FlowRoundCompletionSaveTrigger => flowRoundCompletionSaveTrigger;
    public string SpinAlreadyActive => spinAlreadyActive;
    
    public string FormatInvalidScreenStateBet(RouletteScreenState state) => string.Format(invalidScreenStateBetTemplate, state);
    public string FormatRefundedActiveBets(int amount) => string.Format(refundedActiveBetsTemplate, RouletteFormatUtility.FormatChips(amount));
    public string FormatSelectedChip(int amount) => string.Format(selectedChipTemplate, RouletteFormatUtility.FormatChips(amount));
    public string FormatInvalidPocket(string pocketLabel) => string.Format(invalidPocketTemplate, pocketLabel);
    public string FormatQueuedForcedPocket(RouletteNumber pocket) => string.Format(queuedForcedPocketTemplate, pocket.Label);
    public string FormatPlacedBet(int chipValue, string displayName, int stakeOnBet, int bankroll) =>
        string.Format(
            placedBetTemplate,
            RouletteFormatUtility.FormatChips(chipValue),
            displayName,
            RouletteFormatUtility.FormatChips(stakeOnBet),
            RouletteFormatUtility.FormatChips(bankroll));

    public string FormatVariantAlreadySelected(RouletteVariant variant) =>
        string.Format(variantAlreadySelectedTemplate, RouletteFormatUtility.FormatVariant(variant));

    public string FormatVariantSwitched(RouletteVariant variant) =>
        string.Format(variantSwitchedTemplate, RouletteFormatUtility.FormatVariant(variant));

    public string FormatWinBanner(int amount) => string.Format(winBannerTemplate, RouletteFormatUtility.FormatChips(amount));
    public string FormatFreshSession(RouletteVariant variant) => string.Format(freshSessionTemplate, variant);
    public string FormatAutoSaveFailure(string triggerLabel, string message) => string.Format(autoSaveFailureTemplate, triggerLabel, message);
    public string FormatAutoLoadFailure(string message) => string.Format(autoLoadFailureTemplate, message);
    public string FormatInvalidDebugPocket(string pocketLabel) => string.Format(invalidDebugPocketTemplate, pocketLabel);
    public string FormatUnsupportedForcedPocket(RouletteNumber pocket, RouletteVariant variant, string message) =>
        string.Format(unsupportedForcedPocketTemplate, pocket, variant, message);

    public string FormatInvalidSpinPhase(GamePhase phase) => string.Format(invalidSpinPhaseTemplate, phase);
}
