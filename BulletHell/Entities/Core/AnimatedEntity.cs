using BulletHell.Extensions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using BulletHell.Entities.Tools;

namespace BulletHell.Entities.Core;

public abstract class AnimatedEntity : EntityBase
{
    protected SpriteSheet SpriteSheet { get; }
    protected AnimatedSprite AnimatedSprite { get; }

    public AnimatedEntity(SpriteSheet spriteSheet, Vector2 position, Vector2? size, float rotation, float movementSpeed, int id)
        : base(position, size ?? spriteSheet.TextureAtlas.GetRegion(0).Bounds.Dimensions, rotation, movementSpeed, id)
    {
        SpriteSheet = spriteSheet;
        AnimatedSprite = new(spriteSheet) { Origin = Size / 2f };
    }

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1f)
    {
        DrawTools.DrawAnimatedSprite(spriteBatch, AnimatedSprite, Position, Size, Rotation, alpha);
    }
}