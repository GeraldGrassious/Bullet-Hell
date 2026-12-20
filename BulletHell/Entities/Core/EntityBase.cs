using System;
using BulletHell.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

namespace BulletHell.Entities.Core;

public abstract class EntityBase
{
    public Vector2 Position { get; set; }
    public Vector2 Center => new(Position.X + Size.X / 2, Position.Y + Size.Y / 2);
    // public bool OutOfScreen 
    //     => Position.X + Size.X < 0
    //     || Position.X >= ScreenInfo.Width
    //     || Position.Y + Size.Y < 0
    //     || Position.Y >= ScreenInfo.Height;
    protected float Rotation { get; set; }
    protected Vector2 Size { get; set; }
    protected float MovementSpeed { get; }
    protected RotatableCollisionActor CollisionActor { get; set; }

    public EntityBase(Vector2 position, Vector2 size, float rotation, float movementSpeed, int id)
    {
        Position = position;
        Size = size;
        MovementSpeed = movementSpeed;

        CollisionActor = new(this, id, position, size, rotation);
    }

    public abstract void Update(GameTime gameTime);

    public abstract void Draw(SpriteBatch spriteBatch, float alpha = 1f);

    public virtual void ProcessCollisions(CollisionWorld2D world) { }

    public void AddToCollisionWorld(CollisionWorld2D world, LayerNames layerName)
    {
        world.Insert(CollisionActor, layerName.ToString());
    }

}