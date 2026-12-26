using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace BulletHell.Entities.Tools;

public static class TargetTools
{
    private static readonly Random _random = new();

    public static Vector2 GetRandomPosition(float minimumDistance, float maximumDistance)
    {
        float angle = _random.NextAngle();
        
        float distance = _random.NextSingle(minimumDistance, maximumDistance);

        (float sin, float cos) = MathF.SinCos(angle);

        return new Vector2(cos * distance, sin * distance);
    }

    public static Vector2 GetRandomPosition(Vector2 center, float minimumDistance, float maximumDistance)
    {
        return GetRandomPosition(minimumDistance, maximumDistance) + center;
    }
}