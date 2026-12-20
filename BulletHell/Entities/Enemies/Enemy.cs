using System;
using System.Collections.Generic;
using BulletHell.Systems;
using BulletHell.Entities.Core;
using BulletHell.Entities.Projectiles;
using BulletHell.EntityComponents;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

namespace BulletHell.Entities.Enemies;

/// <summary>
/// TEST ENEMY
/// </summary>
/// <param name="texture"></param>
/// <param name="position"></param>
/// <param name="size"></param>
/// <param name="rotation"></param>
/// <param name="movementSpeed"></param>
public class Enemy(Texture2D texture, Texture2D? projectileTexture, Vector2 position, Vector2? size, float rotation, float movementSpeed, CollisionWorld2D? world)
    : Entity(texture, position, size, rotation, movementSpeed, IDGenerator.NextID()), IDamageable, IEnemy
{
    public float Health { get; set; } = 30f;
    public bool CanRemove() => Health <= 0 && _projectileShooter.ProjectileAmount == 0;
    public EntityBase? Target { get; set; }
    private readonly Texture2D _projectileTexture = projectileTexture ?? texture;
    private readonly CircularProjectileShooter<Projectile> _projectileShooter
        = new(2f, 8, 3, world, LayerNames.Projectiles);

    public override void Update(GameTime gameTime)
    {
        if (Health <= 0)
        {
            _projectileShooter.Update(gameTime);
            return;
        }

        if (Target is null)
        {
            return;
        }

        float deltaTime = gameTime.GetElapsedSeconds();
        float maxMoveDistance = MovementSpeed * deltaTime;

        float xDifference = Target.Center.X - Center.X;
        float yDifference = Target.Center.Y - Center.Y;
        float distance = MathF.Sqrt(xDifference * xDifference + yDifference * yDifference);

        float angle = MathF.Atan2(yDifference, xDifference);
        
        float distanceToMove = Math.Clamp(distance, -maxMoveDistance, maxMoveDistance);

        (float sin, float cos) = MathF.SinCos(angle);

        Position += new Vector2(distanceToMove * cos, distanceToMove * sin);

        Rotation = angle;

        _projectileShooter.Update(gameTime);
        _projectileShooter.TryShoot(LayerNames.Players, _projectileTexture, Center - new Vector2(15, 15), new Vector2(30, 30), angle, 150f);

        CollisionActor.Shape = RotatableCollisionActor.UpdateShape(Position, Size, Rotation);
    }

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1f)
    {
        if (Health <= 0)
        {
            _projectileShooter.Draw(spriteBatch);
            return;
        }

        base.Draw(spriteBatch, alpha);

        _projectileShooter.Draw(spriteBatch);
        spriteBatch.DrawBoundingBox(CollisionActor.Shape.BoundingBox, Color.Red);
    }

    public override void ProcessCollisions(CollisionWorld2D world)
    {
        _projectileShooter.ProcessCollisions(world);

        if (!world.Contains(CollisionActor))
        {
            return;
        }

        if (Health <= 0)
        {
            world.Remove(CollisionActor);
            return;
        }

        foreach (CollisionEvent2D collision in world.QueryCollisions(CollisionActor, nameof(LayerNames.Enemies)))
        {
            Position += collision.Result.MinimumTranslationVector;
        }
    }
}