using BulletHell.Extensions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BulletHell.Entities.Tools;

namespace BulletHell.Entities.Core;

public abstract class Entity(Texture2D texture, Vector2 position, Vector2? size, float rotation, float movementSpeed, int id)
    : EntityBase(position, size ?? texture.Dimensions, rotation, movementSpeed, id)
{
    protected Texture2D Texture { get; } = texture;

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1)
    {
        DrawTools.DrawTexture(spriteBatch, Texture, Position, Size, Rotation, alpha);
    }
}