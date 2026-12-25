using System;
using BulletHell.Entities.Core;
using BulletHell.Entities.Tools;
using BulletHell.Systems;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

namespace BulletHell.Entities.Projectiles;

public sealed class OrbProjectile : StaticProjectile, IProjectile, IDamageDealer
{
    public OrbProjectile(TextureManager textureManager, Vector2 position)
        : base(textureManager.SpriteSheets[SpriteSheetNames.Orb], position, null, 200f, IDGenerator.NextID(), 10f, 10f)
    {
        AnimatedSprite.SetAnimation("Pulse");
    }

    public OrbProjectile(TextureManager textureManager, Vector2 position, float rotation)
        : base(textureManager.SpriteSheets[SpriteSheetNames.Orb], position, null, rotation, 200f, IDGenerator.NextID(), 10f, 10f)
    {
        AnimatedSprite.SetAnimation("Pulse");
    }

}