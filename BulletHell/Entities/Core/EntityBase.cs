using System;
using BulletHell.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

namespace BulletHell.Entities.Core;

public abstract class EntityBase(Vector2 position, Vector2 size, float rotation, float movementSpeed, int id)
{
    // Collision Interface
    protected sealed class RotatableCollisionActor(int id, Vector2 position, Vector2 size, float rotation) 
        : ICollisionActor
    {
        // Set to null here cuz 
        // it's given a value when added to the CollisionWorld
        // The CollisionActor would never even be accessed
        // Before it is added to the CollisionWorld
        public EntityBase Entity { get; set; } = null!;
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

    public Vector2 Position { get; set; } = position;
    public Vector2 Center => new(Position.X + Size.X / 2, Position.Y + Size.Y / 2);
    public bool OutOfScreen 
        => Position.X + Size.X < 0
        || Position.X >= Constants.ScreenWidth
        || Position.Y + Size.Y < 0
        || Position.Y >= Constants.ScreenHeight;
    protected Vector2 Size { get; set; } = size;
    protected float Rotation { get; set; } = rotation;
    protected float MovementSpeed { get; } = movementSpeed;
    protected RotatableCollisionActor CollisionActor { get; set; } = new(id, position, size, rotation);

    public abstract void Update(GameTime gameTime);

    public abstract void Draw(SpriteBatch spriteBatch);

    public virtual void ProcessCollisions(CollisionWorld2D world) { }

    public void AddToCollisionWorld(CollisionWorld2D world, LayerNames layerName)
    {
        CollisionActor.Entity = this;
        world.Insert(CollisionActor, layerName.ToString());
    }

}