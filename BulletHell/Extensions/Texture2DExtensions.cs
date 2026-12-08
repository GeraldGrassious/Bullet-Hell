using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BulletHell.Extensions;

public static class Texture2DExtensions
{
    extension(Texture2D texture)
    {
        public Vector2 Dimensions => new(texture.Width, texture.Height);
        public Vector2 Origin => new(texture.Width / 2, texture.Height / 2);
    }
}