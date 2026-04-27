using UnityEngine;

[CreateAssetMenu(fileName = "RouletteOperatorPanelConfig", menuName = "Joker Games/Deterministic Roulette/Operator Panel Config")]
public sealed class RouletteOperatorPanelConfig : ScriptableObject
{
    [SerializeField] private KeyCode toggleKey = KeyCode.F1;
    [SerializeField] [Min(380f)] private float panelWidth = 560f;
    [SerializeField] [Min(8f)] private float panelMargin = 16f;
    [SerializeField] [Min(320f)] private float minimumPanelHeight = 420f;
    [SerializeField] [Min(64f)] private float collapsedButtonWidth = 112f;
    [SerializeField] [Min(24f)] private float collapsedButtonHeight = 32f;
    [SerializeField] private string defaultForcedPocketLabel = "17";

    public KeyCode ToggleKey => toggleKey;
    public float PanelWidth => panelWidth;
    public float PanelMargin => panelMargin;
    public float MinimumPanelHeight => minimumPanelHeight;
    public float CollapsedButtonWidth => collapsedButtonWidth;
    public float CollapsedButtonHeight => collapsedButtonHeight;
    public string DefaultForcedPocketLabel => defaultForcedPocketLabel;
}
