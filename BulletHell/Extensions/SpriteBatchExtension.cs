using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

public static class SpriteBatchExtensions
{
    extension(SpriteBatch spriteBatch)
    {
        public void DrawBoundingBox(BoundingBox2D boundingBox, Color colour, float thickness = 1)
        {
            spriteBatch.DrawRectangle(new(boundingBox.Min, new(boundingBox.Width, boundingBox.Height)), colour, thickness);
        }
    }
}