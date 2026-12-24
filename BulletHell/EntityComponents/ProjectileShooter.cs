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

public class ProjectileShooter<TProjectile> 
    where TProjectile : EntityBase, IProjectile
{
    public int ProjectileAmount => Projectiles.Count;
    public bool CanShoot => TimeSinceShot >= ShootCooldown;
    public float TimeSinceShot { get; protected set; } = 0f;
    public float ShootCooldown { get; }
    protected readonly List<TProjectile> Projectiles = [];
    protected readonly CollisionWorld2D? World;
    protected readonly LayerNames? LayerName;

    public ProjectileShooter(float shootCooldown)
    {
        ShootCooldown = shootCooldown;
        World = null;
        LayerName = null;
    }

    public ProjectileShooter(float shootCooldown, CollisionWorld2D? world, LayerNames? layerName) 
        : this(shootCooldown)
    {
        World = world;
        LayerName = layerName;
    }

    public virtual void TryShoot(LayerNames targetLayer, params object[] arguments)
    {
        if (TimeSinceShot < ShootCooldown)
        {
            return;
        }

        var newProjectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), arguments)!;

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
        }

        Projectiles.RemoveAll(x => !x.IsAlive);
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