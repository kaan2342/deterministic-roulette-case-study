using UnityEngine;

[CreateAssetMenu(fileName = "RouletteUIConfig", menuName = "Joker Games/Deterministic Roulette/UI Config")]
public sealed class RouletteUIConfig : ScriptableObject
{
    [Header("History")]
    [SerializeField] private Color redHistoryColor;
    [SerializeField] private Color blackHistoryColor;
    [SerializeField] private Color greenHistoryColor;
    [SerializeField] private Color historyTextColor = Color.white;

    [Header("Result Reveal")]
    [SerializeField] private Color redResultBackground;
    [SerializeField] private Color blackResultBackground;
    [SerializeField] private Color greenResultBackground;
    [SerializeField] private Color resultNumberColor = Color.white;
    [SerializeField] [Min(0f)] private float resultFadeDuration = 0.18f;
    [SerializeField] private Vector2 resultScaleRange = new(0.92f, 1f);
    [SerializeField] private AnimationCurve resultEaseCurve;

    public Color HistoryTextColor => historyTextColor;

    public Color ResultNumberColor => resultNumberColor;

    public float ResultFadeDuration => resultFadeDuration;

    public Vector2 ResultScaleRange => resultScaleRange;

    public AnimationCurve ResultEaseCurve => resultEaseCurve;

    public Color GetHistoryColor(RouletteColor color)
    {
        return color switch
        {
            RouletteColor.Red => redHistoryColor,
            RouletteColor.Black => blackHistoryColor,
            _ => greenHistoryColor,
        };
    }

    public Color GetResultBackground(RouletteColor color)
    {
        return color switch
        {
            RouletteColor.Red => redResultBackground,
            RouletteColor.Black => blackResultBackground,
            _ => greenResultBackground,
        };
    }

    private void OnValidate()
    {
        resultFadeDuration = Mathf.Max(0f, resultFadeDuration);
        if (resultScaleRange.x <= 0f)
        {
            resultScaleRange.x = 0.01f;
        }

        if (resultScaleRange.y <= 0f)
        {
            resultScaleRange.y = 0.01f;
        }
    }
}
