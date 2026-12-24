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

public sealed class DropletProjectile : AnimatedEntity, IProjectile, IDamageDealer
{
    public bool IsAlive { get; set; } = true;
    public float Damage { get; set; } = 10f;
    public float LifeTimer { get; set; } = 5f;
    public LayerNames TargetLayer { get; set; }

    public override required float Rotation 
    { 
        get => base.Rotation; 
        set 
        {
            base.Rotation = value;
            (float sin, float cos) = MathF.SinCos(base.Rotation);

            _sin = sin;
            _cos = cos;
        }
    }

    private float _sin;
    private float _cos;

    public DropletProjectile(TextureManager textureManager, Vector2 position)
        : base(textureManager.SpriteSheets[SpriteSheetNames.Droplet], position, null, 0, 100f, IDGenerator.NextID())
    {
        AnimatedSprite.SetAnimation("Drop");
    }

    [SetsRequiredMembers]
    public DropletProjectile(TextureManager textureManager, Vector2 position, float rotation)
        : this(textureManager, position)
    {
        Rotation = rotation;

        (float sin, float cos) = MathF.SinCos(rotation);

        _sin = sin;
        _cos = cos;
    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();
        float maxMoveDistance = MovementSpeed * deltaTime;

        Position += new Vector2(maxMoveDistance * _cos, maxMoveDistance * _sin);
        CollisionActor.Shape = RotatableCollisionActor.UpdateShape(Position, Size, Rotation);

        LifeTimer -= deltaTime;

        if (LifeTimer <= 0)
        {
            IsAlive = false;
        }

        AnimatedSprite.Update(gameTime);
    }

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1f)
    {
        base.Draw(spriteBatch, alpha);

        spriteBatch.DrawBoundingBox(CollisionActor.Shape.BoundingBox, Color.Red);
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