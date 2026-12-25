using System;
using BulletHell.Entities.Core;
using BulletHell.Entities.Tools;
using BulletHell.Systems;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Collisions;

namespace BulletHell.Entities.Projectiles;

public abstract class StaticProjectile : AnimatedEntity, IProjectile, IDamageDealer
{
    public bool IsAlive { get; set; } = true;
    public float Damage { get; set; } = 10f;
    public float LifeTimer { get; set; } = 10f;
    public LayerNames TargetLayer { get; set; }

    public override required float Rotation 
    { 
        get => base.Rotation; 
        set 
        {
            base.Rotation = value;
            (float sin, float cos) = MathF.SinCos(base.Rotation);

            Sin = sin;
            Cos = cos;
        }
    }

    protected float Sin;
    protected float Cos;

    public StaticProjectile(SpriteSheet spriteSheet, Vector2 position, Vector2? size, float movementSpeed, int id, float damage, float lifeTimer)
        : base(spriteSheet, position, size, 0, movementSpeed, id)
    {
        Damage = damage;
        LifeTimer = lifeTimer;
    }

    public StaticProjectile(SpriteSheet spriteSheet, Vector2 position, Vector2? size, float rotation, float movementSpeed, int id, float damage, float lifeTimer)
        : this(spriteSheet, position, size, movementSpeed, id, damage, lifeTimer)
    {
        Rotation = rotation;
    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();
        float maxMoveDistance = MovementSpeed * deltaTime;

        Position += new Vector2(maxMoveDistance * Cos, maxMoveDistance * Sin);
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
                CollisionTools.TryProjectileDamageTarget(this, actor);

                break;
            }
        }
    }
}