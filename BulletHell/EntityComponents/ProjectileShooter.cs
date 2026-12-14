using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Collisions;
using BulletHell.Entities.Core;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using System;
using BulletHell.Systems;
using MonoGame.Extended.Graphics;
using BulletHell.Entities.Projectiles;

namespace BulletHell.EntityComponents;

public class ProjectileShooter<TProjectile, TDrawable> 
    where TProjectile : EntityBase, IProjectile
    where TDrawable : class
{
    public bool CanShoot => TimeSinceShot >= ShootCooldown;
    protected readonly TDrawable ProjectileDrawable;
    protected readonly Vector2 Size;
    protected readonly float MovementSpeed;
    protected readonly float ShootCooldown;
    protected readonly List<TProjectile> Projectiles = [];
    protected readonly CollisionWorld2D? World;
    protected readonly LayerNames? LayerName;
    protected float TimeSinceShot = 0f;

    public ProjectileShooter(TDrawable projectileDrawable, Vector2 size, float movementSpeed, float shootCooldown)
    {
        ProjectileDrawable = projectileDrawable;
        Size = size;
        MovementSpeed = movementSpeed;
        ShootCooldown = shootCooldown;
        World = null;
        LayerName = null;
    }

    public ProjectileShooter(TDrawable projectileDrawable, Vector2 size, float movementSpeed, float shootCooldown, CollisionWorld2D? world, LayerNames? layerName) 
        : this(projectileDrawable, size, movementSpeed, shootCooldown)
    {
        World = world;
        LayerName = layerName;
    }

    public virtual void TryShoot(Vector2 projectileTopleft, float rotation)
    {
        if (TimeSinceShot < ShootCooldown)
        {
            return;
        }

        switch (ProjectileDrawable)
        {
            case Texture2D projectileTexture:
                AddToProjectiles(projectileTexture, projectileTopleft, rotation);
                break;

            case SpriteSheet projectileSpriteSheet:
                AddToProjectiles(projectileSpriteSheet, projectileTopleft, rotation);
                break;
        }

        TimeSinceShot = 0;
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();

        TimeSinceShot += deltaTime;

        foreach (var projectile in Projectiles)
        {
            projectile.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var projectile in Projectiles)
        {
            projectile.Draw(spriteBatch);
        }
    }

    public void ProcessCollisions(CollisionWorld2D world)
    {
        foreach (var projectile in Projectiles)
        {
            projectile.ProcessCollisions(world);

            if (projectile.OutOfScreen)
            {
                projectile.IsAlive = false;
            }
        }

        Projectiles.RemoveAll(x => !x.IsAlive);
    }

    protected void AddToProjectiles(Texture2D drawable, Vector2 projectileTopleft, float rotation)
    {
        var projectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), drawable, projectileTopleft, Size, rotation, MovementSpeed)!;
        Projectiles.Add(projectile!);

        if (World is null || LayerName is null)
        {
            return;
        }

        projectile.AddToCollisionWorld(World, LayerName.Value); 
    }

    protected void AddToProjectiles(SpriteSheet drawable, Vector2 projectileTopleft, float rotation)
    {
        var projectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), drawable, projectileTopleft, Size, rotation, MovementSpeed)!;
        Projectiles.Add(projectile!);

        if (World is null || LayerName is null)
        {
            return;
        }

        projectile.AddToCollisionWorld(World, LayerName.Value); 
    }
}