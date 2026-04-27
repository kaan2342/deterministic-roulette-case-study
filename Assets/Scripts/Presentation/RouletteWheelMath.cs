using UnityEngine;

public static class RouletteWheelMath
{
    public static float GetPocketArcDegrees(int pocketCount)
    {
        return pocketCount > 0 ? 360f / pocketCount : 0f;
    }

    public static float NormalizeDegrees(float angleDegrees)
    {
        angleDegrees %= 360f;
        if (angleDegrees < 0f)
        {
            angleDegrees += 360f;
        }

        return angleDegrees;
    }

    public static float GetUnsignedDeltaDegrees(float fromDegrees, float toDegrees)
    {
        return Mathf.Abs(Mathf.DeltaAngle(fromDegrees, toDegrees));
    }

    public static float GetPocketLocalAngleDegrees(
        int wheelIndex,
        int pocketCount,
        float zeroPocketAngleDegrees,
        bool pocketIndicesAdvanceClockwise)
    {
        var direction = pocketIndicesAdvanceClockwise ? -1f : 1f;
        var pocketAngle = zeroPocketAngleDegrees + (GetPocketArcDegrees(pocketCount) * wheelIndex * direction);
        return NormalizeDegrees(pocketAngle);
    }

    public static float GetTargetWheelRotationDegrees(
        int wheelIndex,
        int pocketCount,
        float zeroPocketAngleDegrees,
        bool pocketIndicesAdvanceClockwise,
        float landingAngleDegrees)
    {
        var pocketAngle = GetPocketLocalAngleDegrees(
            wheelIndex,
            pocketCount,
            zeroPocketAngleDegrees,
            pocketIndicesAdvanceClockwise);

        return NormalizeDegrees(landingAngleDegrees - pocketAngle);
    }

    public static float GetTargetWheelRotationDegrees(float pocketLocalAngleDegrees, float landingAngleDegrees)
    {
        return NormalizeDegrees(landingAngleDegrees - pocketLocalAngleDegrees);
    }

    public static Vector3 GetLocalPointOnCircle(float angleDegrees, float radius, float height)
    {
        var offset = Quaternion.Euler(0f, angleDegrees, 0f) * (Vector3.forward * radius);
        return new Vector3(offset.x, height, offset.z);
    }
}
