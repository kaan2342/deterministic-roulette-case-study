using System;
using System.Collections.Generic;

public sealed class BetDefinition
{
    private readonly RouletteNumber[] _coveredPockets;

    public BetDefinition(string id, BetKind kind, string displayName, int payoutOdds, IReadOnlyList<RouletteNumber> coveredPockets)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Bet definition id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Bet definition display name is required.", nameof(displayName));
        }

        if (payoutOdds < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(payoutOdds), payoutOdds, "Payout odds must be at least 1.");
        }

        if (coveredPockets == null || coveredPockets.Count == 0)
        {
            throw new ArgumentException("Bet definitions must cover at least one roulette pocket.", nameof(coveredPockets));
        }

        Id = id;
        Kind = kind;
        DisplayName = displayName;
        PayoutOdds = payoutOdds;
        _coveredPockets = new RouletteNumber[coveredPockets.Count];

        var seenPockets = new HashSet<RouletteNumber>();
        for (var index = 0; index < coveredPockets.Count; index++)
        {
            var pocket = coveredPockets[index];
            if (!seenPockets.Add(pocket))
            {
                throw new ArgumentException($"Bet definition '{id}' contains duplicate pocket '{pocket}'.", nameof(coveredPockets));
            }

            _coveredPockets[index] = pocket;
        }
    }

    public string Id { get; }

    public BetKind Kind { get; }

    public string DisplayName { get; }

    public int PayoutOdds { get; }

    public IReadOnlyList<RouletteNumber> CoveredPockets => _coveredPockets;

    public bool CoversPocket(RouletteNumber pocket)
    {
        for (var index = 0; index < _coveredPockets.Length; index++)
        {
            if (_coveredPockets[index] == pocket)
            {
                return true;
            }
        }

        return false;
    }
}
