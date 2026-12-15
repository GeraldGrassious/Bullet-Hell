using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

namespace BulletHell.Entities.Core;

public sealed class RotatableCollisionActor(EntityBase entity, int id, Vector2 position, Vector2 size, float rotation) 
    : ICollisionActor
{

    public EntityBase Entity { get; } = entity;
    public int Id { get; } = id;
    public CollisionShape2D Shape { get; set; } = UpdateShape(position, size, rotation);

    public static CollisionShape2D UpdateShape(Vector2 position, Vector2 size, float rotation)
    {
        OrientedBoundingBox2D boundingBox = OrientedBoundingBox2D.CreateFromRotation(
            new Vector2(position.X + size.X / 2, position.Y + size.Y / 2),
            rotation,
            new Vector2(size.X / 2, size.Y / 2)
        );

        return new CollisionShape2D(boundingBox);
    }
}