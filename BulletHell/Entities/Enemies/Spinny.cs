using System;
using BulletHell.Entities.Core;
using BulletHell.Entities.Projectiles;
using BulletHell.EntityComponents;
using BulletHell.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Collisions;
using MonoGame.Extended;
using BulletHell.Entities.Tools;

namespace BulletHell.Entities.Enemies;

public sealed class Spinny : AnimatedEntity, IEnemy, IDamageable
{
    public EntityBase? Target { get; set; }
    public bool CanRemove() => Health <= 0 && _projectileShooter.ProjectileAmount == 0;
    public float Health { get; set; } = 30f;


    private readonly TextureManager _textureManager;
    private readonly CircularProjectileShooter<OrbProjectile> _projectileShooter;
    private readonly AnimatedSprite _ring;
    private readonly Random _random = new();
    private const float RotationRate = MathF.PI / 1.5f;
    private const float TeleportDistance = 150f;
    private const float MinimumTeleportDistance = 225f;
    private bool _teleporting = false;
    private float _teleportingTimer = 0f;
    private float _ringRotation = 0f;

    public Spinny(TextureManager textureManager, Vector2 position, CollisionWorld2D world)
        : base(textureManager.SpriteSheets[SpriteSheetNames.SpinnyBody], position, null, 0, 0, IDGenerator.NextID())
    {
        _textureManager = textureManager;
        _projectileShooter = new(1f, 8, world, LayerNames.Projectiles);
        _ring = new(_textureManager.SpriteSheets[SpriteSheetNames.SpinnyRing]) { Origin = Size / 2 };

        AnimatedSprite.SetAnimation("Idle");
        _ring.SetAnimation("Idle");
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

        if (!_teleporting)
        {
            Vector2 difference = new(Target.Center.X - Center.X, Target.Center.Y -  Center.Y);

            if (difference.Length() <= TeleportDistance)
            {
                _teleporting = true;
                AnimatedSprite.SetAnimation("Brighten");
                _ring.SetAnimation("Brighten");
            }
        }
        else
        {
            _teleportingTimer += deltaTime;

            if (AnimatedSprite.CurrentAnimation == "Brighten")
            {
                TryTeleport();

                _ringRotation += MathF.PI * 2 * MathF.Pow(2, _teleportingTimer - 1);
            }

            if (AnimatedSprite.CurrentAnimation == "Unbrighten")
            {
                _ringRotation += MathF.PI * 2 * MathF.Pow(3.2f, -_teleportingTimer - 2);
            }

            if (_teleportingTimer >= 2f)
            {
                _teleporting = false;
                _teleportingTimer = 0f;

                AnimatedSprite.SetAnimation("Idle");
                _ring.SetAnimation("Idle");
            }

        }

        AnimatedSprite.Update(gameTime);
        _ring.Update(gameTime);

        _projectileShooter.Update(gameTime);

        if (!_teleporting)
        {
            _projectileShooter.TryShoot(LayerNames.Players, _textureManager, Center - new Vector2(8f, 8f), _ringRotation);
            _ringRotation += RotationRate * deltaTime;
        }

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

        DrawTools.DrawAnimatedSprite(spriteBatch, _ring, Position, Size, _ringRotation, alpha);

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

    private void TryTeleport()
    {
        if (_teleportingTimer >= 1f)
        {
            float teleportX = TargetTools.MakeTeleportDistanceValid(_random.Next(-300, 300), MinimumTeleportDistance);
            float teleportY = TargetTools.MakeTeleportDistanceValid(_random.Next(-300, 300), MinimumTeleportDistance);
            AnimatedSprite.SetAnimation("Unbrighten");
            _ring.SetAnimation("Unbrighten");

            Position += new Vector2(teleportX, teleportY);
        }
    }
}