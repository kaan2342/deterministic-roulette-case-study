using System;

[Serializable]
public sealed class ActiveBetSaveData
{
    public string BetId;
    public int TotalStake;

    public static ActiveBetSaveData FromActiveBet(ActiveBet activeBet)
    {
        return new ActiveBetSaveData
        {
            BetId = activeBet.Definition.Id,
            TotalStake = activeBet.TotalStake,
        };
    }
}
