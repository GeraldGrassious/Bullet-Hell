using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Animations;
using MonoGame.Extended.Graphics;

namespace MonoGameLibrary.Entities;

public abstract class AnimatedEntity(SpriteSheet spriteSheet, Vector2 position, Vector2 size, float rotation, float movementSpeed, int id) 
    : EntityBase(position, size, rotation, movementSpeed, id)
{
    protected SpriteSheet SpriteSheet { get; } = spriteSheet;
    protected AnimatedSprite AnimatedSprite { get; } = new(spriteSheet);

    public override void Draw(SpriteBatch _spriteBatch)
    {
        Vector2 scale = new(Size.X / AnimatedSprite.TextureRegion.Width, Size.Y / AnimatedSprite.TextureRegion.Height);

        _spriteBatch.Draw(AnimatedSprite, AnimatedSprite.Origin * scale, Rotation, scale);

    }
}