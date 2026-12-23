using Microsoft.Xna.Framework;
using BulletHell.Entities.Core;
using BulletHell.Systems;
using System;
using MonoGame.Extended;
using BulletHell.Extensions;
using System.Reflection.Metadata;
using Microsoft.Xna.Framework.Graphics;
using BulletHell.Entities.Tools;
using MonoGame.Extended.Collisions;
using System.Runtime.CompilerServices;
using BulletHell.EntityComponents;

namespace BulletHell.Entities.Enemies;

public sealed class Stopper : Entity, IEnemy, IDamageable, IDamageDealer
{
    public EntityBase? Target { get; set; }
    public bool CanRemove() => Health <= 0;
    public float Health { get; set; } = 20f;
    public float Damage { get; set; } = 30f;

    private const float MinimumTeleportTime = 10f;
    private const float MaximumTeleportTime = 20f;
    private const float TimeToReact = 0.75f;
    private const float ScaleRate = 128f;
    private readonly Random _random = new();
    private Vector2 _previousTargetPosition;
    private float _timeUntilTeleport;
    private bool _shouldTeleport = false;

    public Stopper(TextureManager textureManager, Vector2 position) 
        : base(textureManager.Textures[TextureNames.Stopper], position, null, 0, 0, IDGenerator.NextID())
    {
        _timeUntilTeleport = GenerateNextTeleportTime();
        Console.WriteLine(Texture.Dimensions);
    }

    public override void Update(GameTime gameTime)
    {
        if (Target is null)
        {
            return;
        }

        float deltaTime = gameTime.GetElapsedSeconds();

        _timeUntilTeleport -= deltaTime;

        if (_timeUntilTeleport > 0)
        {
            // Console.WriteLine(_timeUntilTeleport);
            _previousTargetPosition = Target.Center;
            return;
        }

        if (!_shouldTeleport)
        {
            var targetPositionDifference = Target.Center - _previousTargetPosition;

            if (targetPositionDifference == Vector2.Zero)
            {
                _timeUntilTeleport = GenerateNextTeleportTime();
                return;
            }

            var targetOffset = targetPositionDifference / deltaTime * TimeToReact;

            Position = Target.Center + targetOffset - Size / 2f;
            Position += new Vector2(0, Texture.Height);

            CollisionActor.Shape = RotatableCollisionActor.UpdateShape(Position, Size, Rotation);

            _shouldTeleport = true;
            Size = new(Texture.Width, 0f);

            return;
        }

        Vector2 scaleChange = new(0, ScaleRate * deltaTime);

        Size += scaleChange;
        Position -= scaleChange;

        CollisionActor.Shape = RotatableCollisionActor.UpdateShape(Position, Size, Rotation);

        if (Size.Y >= Texture.Height)
        {
            Size = Texture.Dimensions;
            _shouldTeleport = false;
            _timeUntilTeleport = GenerateNextTeleportTime();
        }
    }

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1)
    {
        base.Draw(spriteBatch, alpha);

        spriteBatch.DrawBoundingBox(CollisionActor.Shape.BoundingBox, Color.Red);
    }

    public override void ProcessCollisions(CollisionWorld2D world)
    {
        if (!world.Contains(CollisionActor))
        {
            return;
        }

        if (Health <= 0)
        {
            world.Remove(CollisionActor);
            return;
        }

        foreach (CollisionEvent2D collision in world.QueryCollisions(CollisionActor, nameof(LayerNames.Players)))
        {
            Health = 0;

            if (collision.Other is not RotatableCollisionActor otherCollisionActor)
            {
                continue;
            }

            if (otherCollisionActor.Entity is IDamageable damageable)
            {
                damageable.Health -= Damage;
            }

            if (otherCollisionActor.Entity is IStatusEffects statusEffectable)
            {
                statusEffectable.StatusEffectManager.AddStatusEffect(StatusEffects.Slowness, 3f, 5f);
            }
        }
    }

    private float GenerateNextTeleportTime()
    {
        // return _random.NextSingle() * (MaximumTeleportTime - MinimumTeleportTime) + MinimumTeleportTime;
        return 2f;
    }
}