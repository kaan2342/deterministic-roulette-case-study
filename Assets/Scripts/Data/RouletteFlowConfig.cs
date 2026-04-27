using UnityEngine;

[CreateAssetMenu(fileName = "RouletteFlowConfig", menuName = "Joker Games/Deterministic Roulette/Flow Config")]
public sealed class RouletteFlowConfig : ScriptableObject
{
    [Header("Rules")]
    [SerializeField] private bool allowFreeSpin;
    [SerializeField] private bool flowOwnsNextRoundOpening = true;

    [Header("Timing")]
    [SerializeField] [Min(0f)] private float resultRevealDelay = 0.15f;
    [SerializeField] [Min(0f)] private float resultRevealDuration = 1.5f;

    [Header("Initial State")]
    [SerializeField] private bool snapCameraToBettingViewOnStart = true;

    public bool AllowFreeSpin => allowFreeSpin;
    public bool FlowOwnsNextRoundOpening => flowOwnsNextRoundOpening;
    public float ResultRevealDelay => resultRevealDelay;
    public float ResultRevealDuration => resultRevealDuration;
    public bool SnapCameraToBettingViewOnStart => snapCameraToBettingViewOnStart;
}
