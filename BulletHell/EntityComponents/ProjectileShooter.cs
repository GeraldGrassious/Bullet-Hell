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
    public Vector2 Size { get; }
    public int ProjectileAmount => Projectiles.Count;
    public bool CanShoot => TimeSinceShot >= ShootCooldown;
    protected readonly TDrawable ProjectileDrawable;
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

    public virtual void TryShoot(Vector2 projectileTopleft, float rotation, LayerNames targetLayer)
    {
        if (TimeSinceShot < ShootCooldown)
        {
            return;
        }

        TProjectile? newProjectile = null;

        switch (ProjectileDrawable)
        {
            case Texture2D projectileTexture:
                newProjectile = CreateProjectile(projectileTexture, projectileTopleft, rotation);
                break;

            case SpriteSheet projectileSpriteSheet:
                newProjectile = CreateProjectile(projectileSpriteSheet, projectileTopleft, rotation);
                break;
        }

        ConfigureNewProjectile(newProjectile, targetLayer);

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
            float alpha = projectile.LifeTimer <= 1 ? projectile.LifeTimer : 1f;

            projectile.Draw(spriteBatch, alpha);
        }
    }

    public void ProcessCollisions(CollisionWorld2D world)
    {
        foreach (var projectile in Projectiles)
        {
            projectile.ProcessCollisions(world);

            // if (projectile.OutOfScreen)
            // {
            //     projectile.IsAlive = false;
            // }
        }

        Projectiles.RemoveAll(x => !x.IsAlive);
    }

    protected TProjectile CreateProjectile(Texture2D drawable, Vector2 projectileTopleft, float rotation)
    {
        var projectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), drawable, projectileTopleft, Size, rotation, MovementSpeed)!;

        return projectile; 
    }

    protected TProjectile CreateProjectile(SpriteSheet drawable, Vector2 projectileTopleft, float rotation)
    {
        var projectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), drawable, projectileTopleft, Size, rotation, MovementSpeed)!;

        return projectile; 
    }

    protected void ConfigureNewProjectile(TProjectile? newProjectile, LayerNames targetLayer)
    {
        if (newProjectile is null)
        {
            Console.WriteLine("Projectile is null");
            return;
        }

        newProjectile.TargetLayer = targetLayer;

        Projectiles.Add(newProjectile);

        if (World is null || LayerName is null)
        {
            Console.WriteLine("World or Layer is null");
            return;
        }

        newProjectile.AddToCollisionWorld(World, LayerName.Value); 
    }
}