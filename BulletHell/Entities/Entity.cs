using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

namespace MonoGameLibrary.Entities;

public abstract class Entity(Texture2D texture, Vector2 position, Vector2 size, float rotation, float movementSpeed, int id)
    :EntityBase(position, size, rotation, movementSpeed, id)
{
    protected Texture2D Texture { get; } = texture;

    public override void Draw(SpriteBatch spriteBatch)
    {
        Vector2 origin = new(Size.X / 2, Size.Y / 2);  // origin in local space coordinates (texture bounds)
        Vector2 scale = new(Size.X / Texture.Bounds.Width, Size.Y / Texture.Bounds.Height);

        spriteBatch.Draw
        (
            Texture,
            Position, 
            null, 
            Color.White, 
            Rotation, 
            origin, 
            scale, 
            SpriteEffects.None, 
            1
        );
    }
}