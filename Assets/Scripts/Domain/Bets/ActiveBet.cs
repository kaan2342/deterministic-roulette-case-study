using System;

public sealed class ActiveBet
{
    public ActiveBet(BetDefinition definition, int initialStake)
    {
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));
        if (initialStake <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialStake), initialStake, "Initial stake must be greater than zero.");
        }

        TotalStake = initialStake;
    }

    public BetDefinition Definition { get; }

    public int TotalStake { get; private set; }

    public void AddStake(int stake)
    {
        if (stake <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stake), stake, "Stake must be greater than zero.");
        }

        TotalStake += stake;
    }

    public void RemoveStake(int stake)
    {
        if (stake <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stake), stake, "Stake must be greater than zero.");
        }

        if (stake > TotalStake)
        {
            throw new ArgumentOutOfRangeException(nameof(stake), stake, "Stake cannot exceed the active bet total.");
        }

        TotalStake -= stake;
    }
}
