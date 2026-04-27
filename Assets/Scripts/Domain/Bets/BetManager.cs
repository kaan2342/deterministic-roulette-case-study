public sealed class BetManager
{
    public BetPlacementResult TryPlaceBet(GameSessionState sessionState, BetPlacementRequest request)
    {
        if (sessionState.CurrentRound.Phase != GamePhase.BettingOpen)
        {
            return BetPlacementResult.CreateFailure(
                BetPlacementFailureReason.InvalidPhase,
                request.BetId,
                request.ChipValue,
                sessionState.CurrentBankroll,
                $"Cannot place bets while the game phase is '{sessionState.CurrentRound.Phase}'.");
        }

        if (request.ChipValue <= 0)
        {
            return BetPlacementResult.CreateFailure(
                BetPlacementFailureReason.InvalidChipValue,
                request.BetId,
                request.ChipValue,
                sessionState.CurrentBankroll,
                "Chip value must be greater than zero.");
        }

        if (!sessionState.Ruleset.BetCatalog.TryGetDefinition(request.BetId, out var definition))
        {
            return BetPlacementResult.CreateFailure(
                BetPlacementFailureReason.UnknownBet,
                request.BetId,
                request.ChipValue,
                sessionState.CurrentBankroll,
                $"Unknown bet id '{request.BetId}'.");
        }

        if (sessionState.CurrentBankroll < request.ChipValue)
        {
            return BetPlacementResult.CreateFailure(
                BetPlacementFailureReason.InsufficientFunds,
                request.BetId,
                request.ChipValue,
                sessionState.CurrentBankroll,
                $"Insufficient bankroll for chip value {request.ChipValue}.");
        }

        var activeBet = sessionState.CurrentRound.FindActiveBet(definition.Id);
        if (activeBet == null)
        {
            activeBet = sessionState.CurrentRound.AddActiveBet(definition, request.ChipValue);
        }
        else
        {
            activeBet.AddStake(request.ChipValue);
        }

        sessionState.CurrentRound.RecordBetAction(definition.Id, request.ChipValue);
        sessionState.CurrentBankroll -= request.ChipValue;

        return BetPlacementResult.CreateSuccess(definition.Id, request.ChipValue, activeBet.TotalStake, sessionState.CurrentBankroll);
    }

    public bool TryUndoLatestBet(GameSessionState sessionState)
    {
        if (sessionState.CurrentRound.Phase != GamePhase.BettingOpen)
        {
            return false;
        }

        if (!sessionState.CurrentRound.TryUndoLatestBetAction(out int refundedAmount))
        {;
            return false;
        }

        sessionState.CurrentBankroll += refundedAmount;
        return true;
    }

    public int RefundAndClearAll(GameSessionState sessionState)
    {
        var refundedAmount = sessionState.CurrentRound.RefundAndClearActiveBets();
        sessionState.CurrentBankroll += refundedAmount;
        sessionState.CurrentRound.PrepareForNextRound(sessionState.CurrentBankroll);
        return refundedAmount;
    }
}
