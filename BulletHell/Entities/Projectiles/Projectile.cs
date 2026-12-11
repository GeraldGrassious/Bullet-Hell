using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BulletHell.Entities.Core;
using BulletHell.Systems;
using System;
using MonoGame.Extended.Collisions;
using MonoGame.Extended;

namespace BulletHell.Entities.Projectiles;

public sealed class Projectile : Entity
{
    private readonly float _sin;
    private readonly float _cos;

    public Projectile(Texture2D texture, Vector2 position, Vector2? size, float rotation, float movementSpeed)
        : base(texture, position, size, rotation, movementSpeed, IDGenerator.NextID())
    {
        (float sin, float cos) = MathF.SinCos(rotation);

        _sin = sin;
        _cos = cos;

        Rotation = -rotation;
    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();
        float maxMoveDistance = MovementSpeed * deltaTime;

        Position += new Vector2(maxMoveDistance * _sin, maxMoveDistance * _cos);
    }

    public override void ProcessCollisions(CollisionWorld2D world)
    {
        base.ProcessCollisions(world);
    }
}
