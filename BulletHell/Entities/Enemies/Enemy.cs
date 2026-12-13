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
    : Entity(texture, position, size, rotation, movementSpeed, IDGenerator.NextID())
{
    public EntityBase? Target { get; set; }
    private readonly ProjectileShooter<Projectile, Texture2D> _projectileShooter = new(projectileTexture ?? texture, new(20, 20), 100, 2f, world, LayerNames.Projectiles);
    // private readonly Texture2D _projectileTexture = projectileTexture;
    // private const float ShootCooldown = 2f;
    // private float _timeSinceShoot = 0f;
    // private readonly List<EntityBase> _projectiles = [];
    // private readonly CollisionWorld2D? _world = world;

    public override void Update(GameTime gameTime)
    {
        if (Target is null)
        {
            return;
        }

        float deltaTime = gameTime.GetElapsedSeconds();
        float maxMoveDistance = MovementSpeed * deltaTime;

        float xDifference = Target.Center.X - Center.X;
        float yDifference = Target.Center.Y - Center.Y;
        float distance = MathF.Sqrt(xDifference * xDifference + yDifference * yDifference);

        float angle = MathF.Atan2(xDifference, yDifference);
        
        float distanceToMove = Math.Clamp(distance, -maxMoveDistance, maxMoveDistance);

        (float sin, float cos) = MathF.SinCos(angle);

        Position += new Vector2(distanceToMove * sin, distanceToMove * cos);

        Rotation = -angle;

        _projectileShooter.Update(gameTime);
        _projectileShooter.TryShoot(Center - new Vector2(10, 10), angle);

        CollisionActor.Shape = RotatableCollisionActor.UpdateShape(Position, Size, Rotation);


        // _timeSinceShoot += deltaTime;

        // if (_timeSinceShoot >= ShootCooldown)
        // {
        //     _timeSinceShoot = 0;

        //     var projectile = new Projectile(_projectileTexture, Center - new Vector2(10, 10), new(20, 20), angle, 100);

        //     if (_world is not null)
        //     {
        //         projectile.AddToCollisionWorld(_world, LayerNames.Projectiles);
        //     }

        //     _projectiles.Add(projectile);
        // }

        // foreach (var projectile in _projectiles)
        // {
        //     projectile.Update(gameTime);
        // }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);

        _projectileShooter.Draw(spriteBatch);
    }

    public override void ProcessCollisions(CollisionWorld2D world)
    {
        _projectileShooter.ProcessCollisions(world);
    }
}