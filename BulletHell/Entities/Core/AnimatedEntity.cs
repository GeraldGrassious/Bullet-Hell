using BulletHell.Extensions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;

namespace BulletHell.Entities.Core;

public abstract class AnimatedEntity(SpriteSheet spriteSheet, Vector2 position, Vector2? size, float rotation, float movementSpeed, int id) 
    : EntityBase(position, size ?? spriteSheet.TextureAtlas.GetRegion(0).Bounds.Dimensions, rotation, movementSpeed, id)
{
    protected SpriteSheet SpriteSheet { get; } = spriteSheet;
    protected AnimatedSprite AnimatedSprite { get; } = new(spriteSheet) {};

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1f)
    {
        Vector2 scale = new(Size.X / AnimatedSprite.TextureRegion.Width, Size.Y / AnimatedSprite.TextureRegion.Height);

        AnimatedSprite.Alpha = alpha;

        spriteBatch.Draw(AnimatedSprite, Position + (AnimatedSprite.Origin * scale), Rotation, scale);
    }
}