using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using BulletHell.Extensions;
using MonoGame.Extended.Graphics;

namespace BulletHell.Entities.Tools;

public static class DrawTools
{
    public static void DrawTexture(SpriteBatch spriteBatch, Texture2D texture, Vector2 position, Vector2 size, float rotation, float alpha)
    {
        Vector2 origin = texture.Origin;  // origin in local space coordinates (texture bounds)
        Vector2 scale = new(size.X / texture.Bounds.Width, size.Y / texture.Bounds.Height);

        spriteBatch.Draw
        (
            texture,
            position + (origin * scale), 
            null, 
            Color.White * alpha, 
            rotation, 
            origin, 
            scale, 
            SpriteEffects.None, 
            1
        );
    }

    public static void DrawAnimatedSprite(SpriteBatch spriteBatch, AnimatedSprite animatedSprite, Vector2 position, Vector2 size, float rotation, float alpha)
    {
        Vector2 scale = new(size.X / animatedSprite.TextureRegion.Width, size.Y / animatedSprite.TextureRegion.Height);

        animatedSprite.Alpha = alpha;

        spriteBatch.Draw(animatedSprite, position + (animatedSprite.Origin * scale), rotation, scale);
    }
}