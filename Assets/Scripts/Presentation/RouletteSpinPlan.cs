using System;
using System.Globalization;
using UnityEngine;
using Random = System.Random;

public readonly struct RouletteSpinPlan
{
    public RouletteSpinPlan(
        RoundResult roundResult,
        int pocketCount,
        float winningPocketLocalAngleDegrees,
        float targetPocketLocalAngleDegrees,
        float targetWheelLocalAngleDegrees,
        float baseLandingAngleDegrees,
        float finalLandingAngleDegrees,
        float pocketLocalOffsetDegrees,
        int wheelExtraRotations,
        int ballExtraRotations,
        float orbitDurationSeconds,
        float dropDurationSeconds,
        float settleDurationSeconds,
        float wheelDurationSeconds)
    {
        RoundResult = roundResult;
        PocketCount = pocketCount;
        WinningPocketLocalAngleDegrees = winningPocketLocalAngleDegrees;
        TargetPocketLocalAngleDegrees = targetPocketLocalAngleDegrees;
        TargetWheelLocalAngleDegrees = targetWheelLocalAngleDegrees;
        BaseLandingAngleDegrees = baseLandingAngleDegrees;
        FinalLandingAngleDegrees = finalLandingAngleDegrees;
        PocketLocalOffsetDegrees = pocketLocalOffsetDegrees;
        WheelExtraRotations = wheelExtraRotations;
        BallExtraRotations = ballExtraRotations;
        OrbitDurationSeconds = orbitDurationSeconds;
        DropDurationSeconds = dropDurationSeconds;
        SettleDurationSeconds = settleDurationSeconds;
        WheelDurationSeconds = wheelDurationSeconds;
    }

    public RoundResult RoundResult { get; }
    public SpinResult SpinResult => RoundResult.SpinResult;
    public RouletteNumber WinningPocket => RoundResult.SpinResult.WinningPocket;
    public int WinningWheelIndex => RoundResult.SpinResult.WheelIndex;
    public int PocketCount { get; }
    public float WinningPocketLocalAngleDegrees { get; }
    public float TargetPocketLocalAngleDegrees { get; }
    public float TargetWheelLocalAngleDegrees { get; }
    public float BaseLandingAngleDegrees { get; }
    public float FinalLandingAngleDegrees { get; }
    public float PocketLocalOffsetDegrees { get; }
    public float BallTargetWorldAngleDegrees => FinalLandingAngleDegrees;
    public int WheelExtraRotations { get; }
    public int BallExtraRotations { get; }
    public float OrbitDurationSeconds { get; }
    public float DropDurationSeconds { get; }
    public float SettleDurationSeconds { get; }
    public float WheelDurationSeconds { get; }
    public float BallDurationSeconds => OrbitDurationSeconds + DropDurationSeconds + SettleDurationSeconds;
    public float BallAfterWheelStopSeconds => Mathf.Max(0f, BallDurationSeconds - WheelDurationSeconds);
    public float TotalDurationSeconds => BallDurationSeconds;
    
    public static RouletteSpinPlan Create(
        RoundResult roundResult,
        RouletteRuleset ruleset,
        RouletteTableRig tableRig,
        Random random,
        float? previousFinalLandingAngleDegrees = null)
    {
        if (roundResult == null)
        {
            throw new ArgumentNullException(nameof(roundResult));
        }

        if (ruleset == null)
        {
            throw new ArgumentNullException(nameof(ruleset));
        }

        if (tableRig == null)
        {
            throw new ArgumentNullException(nameof(tableRig));
        }

        var resolvedRandom = random ?? new Random();
        var winningWheelIndex = roundResult.SpinResult.WheelIndex;
        var winningPocketLocalAngleDegrees = RouletteWheelMath.GetPocketLocalAngleDegrees(
            winningWheelIndex,
            ruleset.PocketCount,
            tableRig.ZeroPocketAngleDegrees,
            tableRig.PocketIndicesAdvanceClockwise);

        var pocketArcDegrees = RouletteWheelMath.GetPocketArcDegrees(ruleset.PocketCount);
        var maxSafePocketOffset = pocketArcDegrees * 0.35f;
        var pocketLocalOffsetDegrees = Mathf.Clamp(
            NextFloat(resolvedRandom, tableRig.PocketLocalOffsetRangeDegrees),
            -maxSafePocketOffset,
            maxSafePocketOffset);

        var finalLandingAngleDegrees = ResolveFinalLandingAngleDegrees(
            tableRig,
            resolvedRandom,
            previousFinalLandingAngleDegrees);

        var targetPocketLocalAngleDegrees = RouletteWheelMath.NormalizeDegrees(
            winningPocketLocalAngleDegrees + pocketLocalOffsetDegrees);

        var targetWheelLocalAngleDegrees = RouletteWheelMath.GetTargetWheelRotationDegrees(
            targetPocketLocalAngleDegrees,
            finalLandingAngleDegrees);
        var ballDurationScale = Mathf.Max(0.1f, tableRig.BallDurationScale);
        var orbitDurationSeconds = NextFloat(resolvedRandom, tableRig.OrbitDurationRangeSeconds) * ballDurationScale;
        var dropDurationSeconds = NextFloat(resolvedRandom, tableRig.DropDurationRangeSeconds) * ballDurationScale;
        var settleDurationSeconds = NextFloat(resolvedRandom, tableRig.SettleDurationRangeSeconds) * ballDurationScale;
        var ballDurationSeconds = orbitDurationSeconds + dropDurationSeconds + settleDurationSeconds;
        var wheelDurationSeconds = ResolveWheelDurationSeconds(tableRig, ballDurationSeconds);

        return new RouletteSpinPlan(
            roundResult,
            ruleset.PocketCount,
            winningPocketLocalAngleDegrees,
            targetPocketLocalAngleDegrees,
            targetWheelLocalAngleDegrees,
            tableRig.LandingAngleDegrees,
            finalLandingAngleDegrees,
            pocketLocalOffsetDegrees,
            NextIntInclusive(resolvedRandom, tableRig.WheelExtraRotationRange),
            NextIntInclusive(resolvedRandom, tableRig.BallExtraRotationRange),
            orbitDurationSeconds,
            dropDurationSeconds,
            settleDurationSeconds,
            wheelDurationSeconds);
    }

    private static float ResolveWheelDurationSeconds(RouletteTableRig tableRig, float ballDurationSeconds)
    {
        var durationByRatio = ballDurationSeconds * Mathf.Clamp(tableRig.WheelDurationRatioOfBall, 0.35f, 0.95f);
        var durationByLeadTime = ballDurationSeconds - Mathf.Max(0f, tableRig.MinimumBallAfterWheelStopSeconds);
        return Mathf.Clamp(Mathf.Min(durationByRatio, durationByLeadTime), 0.1f, ballDurationSeconds);
    }

    private static float ResolveFinalLandingAngleDegrees(
        RouletteTableRig tableRig,
        Random random,
        float? previousFinalLandingAngleDegrees)
    {
        // This is presentation-only variance. SpinResult has already locked the logical winner.
        if (!tableRig.UseVariableLandingAngles)
        {
            return RouletteWheelMath.NormalizeDegrees(tableRig.LandingAngleDegrees);
        }

        const int maxAttempts = 12;
        var minimumDelta = Mathf.Clamp(tableRig.MinimumLandingAngleDeltaDegrees, 0f, 180f);
        var bestCandidate = RouletteWheelMath.NormalizeDegrees(tableRig.LandingAngleDegrees);
        var bestDelta = -1f;

        for (var attemptIndex = 0; attemptIndex < maxAttempts; attemptIndex++)
        {
            var candidate = tableRig.UseFullWheelLandingAngleVariation
                ? NextFloat(random, new Vector2(0f, 360f))
                : tableRig.LandingAngleDegrees + NextFloat(random, tableRig.LandingAngleOffsetRangeDegrees);

            candidate = RouletteWheelMath.NormalizeDegrees(candidate);

            if (!previousFinalLandingAngleDegrees.HasValue || minimumDelta <= 0f)
            {
                return candidate;
            }

            var delta = RouletteWheelMath.GetUnsignedDeltaDegrees(previousFinalLandingAngleDegrees.Value, candidate);
            if (delta >= minimumDelta)
            {
                return candidate;
            }

            if (delta > bestDelta)
            {
                bestCandidate = candidate;
                bestDelta = delta;
            }
        }

        if (!previousFinalLandingAngleDegrees.HasValue || bestDelta >= minimumDelta)
        {
            return bestCandidate;
        }

        var fallbackDirection = random.Next(0, 2) == 0 ? -1f : 1f;
        var fallbackJitter = NextFloat(random, new Vector2(8f, 42f));
        return RouletteWheelMath.NormalizeDegrees(
            previousFinalLandingAngleDegrees.Value + (fallbackDirection * Mathf.Min(180f, minimumDelta + fallbackJitter)));
    }

    private static float NextFloat(Random random, Vector2 range)
    {
        if (Mathf.Approximately(range.x, range.y))
        {
            return range.x;
        }

        return Mathf.Lerp(range.x, range.y, (float)random.NextDouble());
    }

    private static int NextIntInclusive(Random random, Vector2Int range)
    {
        if (range.x >= range.y)
        {
            return range.x;
        }

        return random.Next(range.x, range.y + 1);
    }
}
