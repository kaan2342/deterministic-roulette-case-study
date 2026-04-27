using System.Collections.Generic;

public sealed class SessionStatistics
{
    public int CompletedRounds { get; private set; }
    public int ProfitableRounds { get; private set; }
    public int LosingRounds { get; private set; }
    public int BreakEvenRounds { get; private set; }
    public int ForcedRounds { get; private set; }
    public int RandomRounds { get; private set; }
    public int TotalStaked { get; private set; }
    public int TotalReturned { get; private set; }
    public int LargestProfit { get; private set; }
    public int LargestLoss { get; private set; }
    public int NetProfit => TotalReturned - TotalStaked;

    public void Reset()
    {
        CompletedRounds = 0;
        ProfitableRounds = 0;
        LosingRounds = 0;
        BreakEvenRounds = 0;
        ForcedRounds = 0;
        RandomRounds = 0;
        TotalStaked = 0;
        TotalReturned = 0;
        LargestProfit = 0;
        LargestLoss = 0;
    }

    public void RecordRound(RoundResult roundResult)
    {
        CompletedRounds++;
        TotalStaked += roundResult.TotalStaked;
        TotalReturned += roundResult.TotalReturned;

        if (roundResult.SpinResult.WasForced)
        {
            ForcedRounds++;
        }
        else
        {
            RandomRounds++;
        }

        RecordNetChange(roundResult.NetChange);
    }

    public void Rebuild(IReadOnlyList<RoundHistoryEntry> historyEntries)
    {
        Reset();
        if (historyEntries == null)
        {
            return;
        }

        for (var index = 0; index < historyEntries.Count; index++)
        {
            var historyEntry = historyEntries[index];
            if (historyEntry == null)
            {
                continue;
            }

            CompletedRounds++;
            TotalStaked += historyEntry.TotalStaked;
            TotalReturned += historyEntry.TotalReturned;

            if (historyEntry.WasForced)
            {
                ForcedRounds++;
            }
            else
            {
                RandomRounds++;
            }

            RecordNetChange(historyEntry.NetChange);
        }
    }

    private void RecordNetChange(int netChange)
    {
        if (netChange > 0)
        {
            ProfitableRounds++;
            if (netChange > LargestProfit)
            {
                LargestProfit = netChange;
            }
        }
        else if (netChange < 0)
        {
            LosingRounds++;
            if (netChange < LargestLoss)
            {
                LargestLoss = netChange;
            }
        }
        else
        {
            BreakEvenRounds++;
        }
    }
}
