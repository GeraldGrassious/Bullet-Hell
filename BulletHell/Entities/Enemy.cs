using System;
using BulletHell.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace BulletHell.Entities;

public class Enemy(Texture2D texture, Vector2 position, Vector2? size, float rotation, float movementSpeed)
    : Entity(texture, position, size, rotation, movementSpeed, IDGenerator.NextID())
{
    public EntityBase? Target { get; set; }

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

        Console.WriteLine($"Position: {Position}    Center: {Center}");

    }
}