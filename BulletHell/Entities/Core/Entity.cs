using BulletHell.Extensions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BulletHell.Entities.Core;

public abstract class Entity(Texture2D texture, Vector2 position, Vector2? size, float rotation, float movementSpeed, int id)
    : EntityBase(position, size ?? texture.Dimensions, rotation, movementSpeed, id)
{
    protected Texture2D Texture { get; } = texture;

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1)
    {
        Vector2 origin = Texture.Origin;  // origin in local space coordinates (texture bounds)
        Vector2 scale = new(Size.X / Texture.Bounds.Width, Size.Y / Texture.Bounds.Height);

        spriteBatch.Draw
        (
            Texture,
            Position + (origin * scale), 
            null, 
            Color.White * alpha, 
            Rotation, 
            origin, 
            scale, 
            SpriteEffects.None, 
            1
        );
    }
}