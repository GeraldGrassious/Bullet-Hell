using System;
using BulletHell.Entities.Core;
using BulletHell.Entities.Tools;
using BulletHell.Systems;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Collisions;

namespace BulletHell.Entities.Projectiles;

public abstract class StaticProjectile : AnimatedEntity
{
    public override required float Rotation 
    { 
        get => base.Rotation; 
        set 
        {
            base.Rotation = value;
            (float sin, float cos) = MathF.SinCos(base.Rotation);

            Sin = sin;
            Cos = cos;
        }
    }

    protected float Sin;
    protected float Cos;

    public StaticProjectile(SpriteSheet spriteSheet, Vector2 position, Vector2? size, float rotation, float movementSpeed, int id)
        : base(spriteSheet, position, size, rotation, movementSpeed, id) {}
}