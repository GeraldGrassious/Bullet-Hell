using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace BulletHell.Extensions;

public static class Vector2Extensions
{
    extension(Vector2 vector)
    {
        public Vector2 NormalizeMovement()
        {
            float angle = vector.ToAngle();
            var (sin, cos) = MathF.SinCos(angle);

            vector.X *= MathF.Abs(sin);
            vector.Y *= MathF.Abs(cos);

            return vector;
        }
    }
}