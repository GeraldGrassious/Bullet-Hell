using Microsoft.Xna.Framework;

namespace BulletHell.Extensions;

public static class RectangleExtensions
{
    extension(Rectangle rectangle)
    {
        public Vector2 Dimensions => new(rectangle.Width, rectangle.Height);
    }
}