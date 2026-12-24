using System;
using BulletHell.Entities.Core;
using BulletHell.Entities.Projectiles;
using BulletHell.EntityComponents;
using BulletHell.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Collisions;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Animations;

namespace BulletHell.Entities.Enemies;

public sealed class VendingMachine : AnimatedEntity, IEnemy, IDamageable
{
    public EntityBase? Target { get; set; }
    public bool CanRemove() => Health <= 0 && _projectileShooter.ProjectileAmount == 0;
    public float Health { get; set; } = 50f;

    private readonly TextureManager _textureManager;
    private readonly CollisionWorld2D _world;
    private readonly ProjectileShooter<BottleProjectile> _projectileShooter;
    private bool _payStarted = false;

    public VendingMachine(TextureManager textureManager, Vector2 position, CollisionWorld2D world)
        : base(textureManager.SpriteSheets[SpriteSheetNames.VendingMachine], position, null, 0, 25f, IDGenerator.NextID())
    {
        _textureManager = textureManager;
        _world = world;

        _projectileShooter = new(2f, world, LayerNames.Projectiles);

        AnimatedSprite.SetAnimation("Idle");
        // AnimatedSprite.Controller.OnAnimationEvent += OnPayEnd;
    }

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

        _projectileShooter.Update(gameTime);

        if (_projectileShooter.TimeSinceShot >= _projectileShooter.ShootCooldown - 0.7f && !_payStarted)
        {
            AnimatedSprite.SetAnimation("Pay");
            _payStarted = true;
        }

        if (_projectileShooter.CanShoot)
        {
            _payStarted = false;
        }

        _projectileShooter.TryShoot(LayerNames.Players, _textureManager, Center - new Vector2(8, -10), _world, LayerNames.Projectiles, angle);

        AnimatedSprite.Update(gameTime);
    }

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1)
    {
        if (Health <= 0)
        {
            _projectileShooter.Draw(spriteBatch);
            return;
        }

        base.Draw(spriteBatch, alpha);

        _projectileShooter.Draw(spriteBatch);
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

    private void OnPayEnd(IAnimationController sender, AnimationEventTrigger trigger)
    {
        if (trigger != AnimationEventTrigger.AnimationCompleted)
        {
            return;
        }

        AnimatedSprite.SetAnimation("Idle");
    }
}