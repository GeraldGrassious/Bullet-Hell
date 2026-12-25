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
    public DropletProjectile(TextureManager textureManager, Vector2 position)
        : base(textureManager.SpriteSheets[SpriteSheetNames.Droplet], position, null, 100f, IDGenerator.NextID(), 10f, 5f)
    {
        AnimatedSprite.SetAnimation("Drop");
    }

    [SetsRequiredMembers]
    public DropletProjectile(TextureManager textureManager, Vector2 position, float rotation)
        : base(textureManager.SpriteSheets[SpriteSheetNames.Droplet], position, null, rotation, 100f, IDGenerator.NextID(), 10f, 5f)
    {
        AnimatedSprite.SetAnimation("Drop");
    }

    public override void ProcessCollisions(CollisionWorld2D world)
    {
        foreach (var actor in world.QueryCandidates(CollisionActor, TargetLayer.ToString()))
        {
            if (CollisionActor.Shape.Intersects(actor.Shape))
            {
                CollisionTools.TryProjectileDamageEffectTarget(this, actor, new(StatusEffects.Slowness, 1.1f, 3f));

                break;
            }
        }
    }
}