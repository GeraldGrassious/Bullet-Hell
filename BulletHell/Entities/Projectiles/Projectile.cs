using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BulletHell.Entities.Core;
using BulletHell.Systems;
using System;
using MonoGame.Extended.Collisions;
using MonoGame.Extended;
using BulletHell.Entities.Tools;
using BulletHell.Extensions;

namespace BulletHell.Entities.Projectiles;

public sealed class Projectile : Entity, IProjectile
{
    public bool IsAlive { get; set; } = true;
    public float Damage { get; } = 10f;
    public float LifeTimer { get; set; } = 10f;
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
    // private float _alpha;

    public Projectile(Texture2D texture, Vector2 position, Vector2? size, float rotation, float movementSpeed)
        : base(texture, position, size, rotation, movementSpeed, IDGenerator.NextID())
    {
        (float sin, float cos) = MathF.SinCos(rotation);

        _sin = sin;
        _cos = cos;
    }

    public Projectile(Texture2D texture, Vector2 position, Vector2? size, float movementSpeed)
        : base(texture, position, size, 0, movementSpeed, IDGenerator.NextID()) {}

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
                CollisionTools.TryProjectileDamageTarget(this, actor);

                break;
            }
        }
    }
}
