using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Joker Games/Deterministic Roulette/Game Config")]
public sealed class GameConfig : GenericConfig<GameConfig>
{
    [Header("Case Study Config")]
    [SerializeField] private RouletteFlowConfig flowConfig;
    [SerializeField] private RouletteUIConfig uiConfig;
    [SerializeField] private RoulettePresentationConfig presentationConfig;
    [SerializeField] private RouletteOperatorPanelConfig operatorPanelConfig;
    [SerializeField] private RouletteTextCatalog textCatalog;

    [Header("Session")]
    [SerializeField] private RouletteVariant startingVariant = RouletteVariant.European;
    [SerializeField] [Min(0)] private int startingBankroll = 1000;
    [SerializeField] private int[] chipDenominations = { 1, 5, 10, 25, 100 };

    [Header("Persistence")]
    [SerializeField] private bool autoLoadSavedSessionOnPlay = true;
    [SerializeField] private bool autoSaveAfterRound = true;
    [SerializeField] private bool autoSaveOnApplicationPause = true;
    [SerializeField] private bool autoSaveOnApplicationQuit = true;
    [SerializeField] private string saveFileName = "deterministic-roulette-session.json";

    [Header("Debug")]
    [SerializeField] private bool autoRunDebugSpinOnPlay;
    [SerializeField] private bool useForcedDebugOutcome;
    [SerializeField] private string forcedDebugPocketLabel = "17";
    [SerializeField] private bool useFixedDebugSeed = true;
    [SerializeField] private int fixedDebugSeed = 12345;
    [SerializeField] private bool autoInstallOperatorPanelInPlayMode = true;
    [SerializeField] private bool autoInstallSpinPresentationInPlayMode = true;

    public RouletteFlowConfig FlowConfig => flowConfig;
    public RouletteUIConfig UIConfig => uiConfig;
    public RoulettePresentationConfig PresentationConfig => presentationConfig;
    public RouletteOperatorPanelConfig OperatorPanelConfig => operatorPanelConfig;
    public RouletteTextCatalog TextCatalog => textCatalog;
    public RouletteVariant StartingVariant => startingVariant;
    public int StartingBankroll => startingBankroll;
    public bool AutoLoadSavedSessionOnPlay => autoLoadSavedSessionOnPlay;
    public bool AutoSaveAfterRound => autoSaveAfterRound;
    public bool AutoSaveOnApplicationPause => autoSaveOnApplicationPause;
    public bool AutoSaveOnApplicationQuit => autoSaveOnApplicationQuit;
    public string SaveFileName => saveFileName;
    public bool AutoRunDebugSpinOnPlay => autoRunDebugSpinOnPlay;
    public bool UseForcedDebugOutcome => useForcedDebugOutcome;
    public string ForcedDebugPocketLabel => forcedDebugPocketLabel;
    public bool UseFixedDebugSeed => useFixedDebugSeed;
    public int FixedDebugSeed => fixedDebugSeed;
    public bool AutoInstallOperatorPanelInPlayMode => autoInstallOperatorPanelInPlayMode;
    public bool AutoInstallSpinPresentationInPlayMode => autoInstallSpinPresentationInPlayMode;

    public int[] GetChipDenominations()
    {
        return (int[])chipDenominations.Clone();
    }
}
