using BulletHell.Extensions;
using BulletHell.Systems;
using BulletHell.Entities.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Input;
using Microsoft.Xna.Framework.Graphics;
using BulletHell.Entities.Projectiles;
using System;
using BulletHell.EntityComponents;
using MonoGame.Extended.Collisions;

namespace BulletHell.Entities.Player;

public sealed class Player : AnimatedEntity, IDamageable, IStatusEffectable
{
    public float Health { get; set; } = 100f;
    public StatusEffectManager StatusEffectManager { get; } = new();
    private bool _facing_left = true;
    private bool _was_facing_left = true;
    private bool _was_moving = false;
    private readonly ProjectileShooter<Projectile> _projectileShooter;

    public Player(SpriteSheet spriteSheet, Vector2 position, Vector2? size, float movementSpeed, CollisionWorld2D? world)
        : base(spriteSheet, position, size, 0, movementSpeed, IDGenerator.NextID())
    {
        _projectileShooter = new(0.25f, world, LayerNames.Projectiles);
        AnimatedSprite.SetAnimation("Idle Left");
    }

    public override void Update(GameTime gameTime)
    {
        // if (Health <= 0)
        // {
        //     throw new NullReferenceException($"Player has died. Current Health: { Health }");
        // }

        float deltaTime = gameTime.GetElapsedSeconds();

        StatusEffectManager.Update(gameTime);

        float moveDistance = MovementSpeed * deltaTime;
        Vector2 amountToMove = Vector2.Zero;
        var keyState = KeyboardExtended.GetState();

        if (keyState.IsKeyDown(Keys.A) || keyState.IsKeyDown(Keys.Left))
        {
            _facing_left = true;
            amountToMove.X -= moveDistance;
        }

        if (keyState.IsKeyDown(Keys.D) || keyState.IsKeyDown(Keys.Right))
        {
            _facing_left = false;
            amountToMove.X += moveDistance;
        }

        if (keyState.IsKeyDown(Keys.W) || keyState.IsKeyDown(Keys.Up))
        {
            amountToMove.Y -= moveDistance;
        }

        if (keyState.IsKeyDown(Keys.S) || keyState.IsKeyDown(Keys.Down))
        {
            amountToMove.Y += moveDistance;
        }

        if (amountToMove == Vector2.Zero)
        {
            SetIdleAnimation();
        }
        else if (amountToMove != Vector2.Zero && !_was_moving || _facing_left != _was_facing_left)
        {
            SetWalkingAnimation();
        }

        amountToMove = amountToMove.NormalizeMovement();
        
        Position += amountToMove * StatusEffectManager.GetMovementMultiplier();

        _was_facing_left = _facing_left;
        _was_moving = amountToMove != Vector2.Zero;

        AnimatedSprite.Update(gameTime);

        CollisionActor.Shape = RotatableCollisionActor.UpdateShape(Position, Size, Rotation);

        _projectileShooter.Update(gameTime);

        if (MouseExtended.GetState().IsButtonDown(MouseButton.Left))
        {
            if (!_projectileShooter.CanShoot)
            {
                return;
            }

            Vector2 difference = ScreenInfo.Camera.ScreenToWorld(MouseExtended.GetState().Position.ToVector2()) - Center;
            float angle = MathF.Atan2(difference.Y, difference.X);

            _projectileShooter.TryShoot(LayerNames.Enemies, SpriteSheet.TextureAtlas[0].Texture, Center - new Vector2(15, 15), new Vector2(30, 30), angle, 150f);
        }
    }

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1f)
    {
        base.Draw(spriteBatch, alpha);

        _projectileShooter.Draw(spriteBatch);

        spriteBatch.DrawBoundingBox(CollisionActor.Shape.BoundingBox, Color.Red);
    }

    public override void ProcessCollisions(CollisionWorld2D world)
    {
        _projectileShooter.ProcessCollisions(world);
    }

    private void SetIdleAnimation()
    {
        if (_facing_left)
        {
            AnimatedSprite.SetAnimation("Idle Left");
        }
        else
        {
            AnimatedSprite.SetAnimation("Idle Right");
        }
    }

    private void SetWalkingAnimation()
    {
        if (_facing_left)
        {
            AnimatedSprite.SetAnimation("Walk Left");
        }
        else
        {
            AnimatedSprite.SetAnimation("Walk Right");
        }
    }
}