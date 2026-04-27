using UnityEditor;
using UnityEngine;

public static class RouletteDebugMenuTools
{
    [MenuItem("Tools/Joker Games/Roulette/Debug Spin/European Random")]
    public static void RunEuropeanRandomSpin()
    {
        RunDebugSpin(RouletteVariant.European, null);
    }

    [MenuItem("Tools/Joker Games/Roulette/Debug Spin/European Forced 17")]
    public static void RunEuropeanForcedSeventeen()
    {
        RunDebugSpin(RouletteVariant.European, RouletteNumber.Create(17));
    }

    [MenuItem("Tools/Joker Games/Roulette/Debug Spin/American Forced 00")]
    public static void RunAmericanForcedDoubleZero()
    {
        RunDebugSpin(RouletteVariant.American, RouletteNumber.DoubleZero);
    }

    private static void RunDebugSpin(RouletteVariant variant, RouletteNumber? forcedPocket)
    {
        var controller = new RouletteGameController(variant, 1000);
        if (forcedPocket.HasValue)
        {
            controller.QueueForcedPocket(forcedPocket.Value);
        }

        var winningPocket = controller.ResolveNextWinningPocket();
        var ruleset = controller.SessionState.Ruleset;
        var sourceLabel = controller.SessionState.CurrentRound.LastResolutionUsedForcedPocket ? "Forced" : "Random";

        Debug.Log(
            $"[Roulette Debug Menu] Variant={variant} Pocket={winningPocket} Color={ruleset.GetPocketColor(winningPocket)} " +
            $"WheelIndex={ruleset.GetWheelIndex(winningPocket)} Source={sourceLabel}");
    }

    [MenuItem("Tools/Joker Games/Roulette/Debug Round/European Mixed Bets Forced 17")]
    public static void RunEuropeanMixedBetRound()
    {
        var controller = new RouletteGameController(RouletteVariant.European, 250);
        controller.TryPlaceBet("outside:red", 10);
        controller.TryPlaceBet("straight:17", 5);
        controller.TryPlaceBet("split:17-20", 5);
        controller.QueueForcedPocket(RouletteNumber.Create(17));

        LogRoundResult("Mixed Bet Round", controller.ResolveRound());
    }

    [MenuItem("Tools/Joker Games/Roulette/Debug Round/American Straight 00 Forced 00")]
    public static void RunAmericanDoubleZeroRound()
    {
        var controller = new RouletteGameController(RouletteVariant.American, 100);
        controller.TryPlaceBet("straight:00", 5);
        controller.TryPlaceBet("outside:even", 10);
        controller.QueueForcedPocket(RouletteNumber.DoubleZero);

        LogRoundResult("American 00 Round", controller.ResolveRound());
    }

    private static void LogRoundResult(string label, RoundResult roundResult)
    {
        Debug.Log(
            $"[{label}] Variant={roundResult.SpinResult.Variant} Pocket={roundResult.SpinResult.WinningPocket} " +
            $"Color={roundResult.SpinResult.WinningColor} Forced={roundResult.SpinResult.WasForced} " +
            $"Staked={roundResult.TotalStaked} Returned={roundResult.TotalReturned} Net={roundResult.NetChange} " +
            $"BalanceBefore={roundResult.BalanceBeforeRound} BalanceAfter={roundResult.BalanceAfterRound}");

        for (var index = 0; index < roundResult.Settlements.Count; index++)
        {
            var settlement = roundResult.Settlements[index];
            Debug.Log(
                $"[{label}] Bet={settlement.DisplayName} Stake={settlement.Stake} Won={settlement.IsWinningBet} " +
                $"Profit={settlement.Profit} Return={settlement.TotalReturn}");
        }
    }
}
