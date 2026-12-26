using System;
using BulletHell.Entities.Core;
using BulletHell.Entities.Tools;
using BulletHell.Systems;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;
using System.Diagnostics.CodeAnalysis;
using BulletHell.EntityComponents;

namespace BulletHell.Entities.Projectiles;

public sealed class DropletProjectile : StaticProjectile, IProjectile, IDamageDealer
{
    // [SetsRequiredMembers]
    public DropletProjectile(TextureManager textureManager, Vector2 position, float rotation)
        : base(textureManager.SpriteSheets[SpriteSheetNames.Droplet], position, null, rotation, 100f, IDGenerator.NextID(), 10f, 5f)
    {
        AnimatedSprite.SetAnimation("Drop");
    }

    protected override void ProcessIntersection(ICollisionActor actor)
    {
        CollisionTools.TryProjectileDamageEffectTarget(this, actor, new(StatusEffects.Slowness, 1.1f, 3f));
    }
}