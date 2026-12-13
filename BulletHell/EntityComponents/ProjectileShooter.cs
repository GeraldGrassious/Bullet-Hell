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
    private readonly TDrawable _projectileDrawable;
    private readonly Vector2 _size;
    private readonly float _movementSpeed;
    private readonly float _shootCooldown;
    private readonly List<TProjectile> _projectiles = [];
    private readonly CollisionWorld2D? _world;
    private readonly LayerNames? _layerName;
    private float _timeSinceShot = 0f;

    public ProjectileShooter(TDrawable projectileDrawable, Vector2 size, float movementSpeed, float shootCooldown)
    {
        _projectileDrawable = projectileDrawable;
        _size = size;
        _movementSpeed = movementSpeed;
        _shootCooldown = shootCooldown;
        _world = null;
        _layerName = null;
    }

    public ProjectileShooter(TDrawable projectileDrawable, Vector2 size, float movementSpeed, float shootCooldown, CollisionWorld2D? world, LayerNames? layerName) 
        : this(projectileDrawable, size, movementSpeed, shootCooldown)
    {
        _world = world;
        _layerName = layerName;
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();

        _timeSinceShot += deltaTime;

        foreach (var projectile in _projectiles)
        {
            projectile.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var projectile in _projectiles)
        {
            projectile.Draw(spriteBatch);
        }
    }

    public void ProcessCollisions(CollisionWorld2D world)
    {
        foreach (var projectile in _projectiles)
        {
            projectile.ProcessCollisions(world);
        }

        _projectiles.RemoveAll(x => !x.IsAlive);
    }

    public void TryShoot(Vector2 projectileTopleft, float rotation)
    {
        if (_timeSinceShot < _shootCooldown)
        {
            return;
        }

        switch (_projectileDrawable)
        {
            case Texture2D projectileTexture:
                AddToProjectiles(projectileTexture, projectileTopleft, rotation);
                break;

            case SpriteSheet projectileSpriteSheet:
                AddToProjectiles(projectileSpriteSheet, projectileTopleft, rotation);
                break;
        }

        _timeSinceShot = 0;
    }

    private void AddToProjectiles(Texture2D drawable, Vector2 projectileTopleft, float rotation)
    {
        var projectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), drawable, projectileTopleft, _size, rotation, _movementSpeed)!;
        _projectiles.Add(projectile!);

        if (_world is null || _layerName is null)
        {
            return;
        }

        projectile.AddToCollisionWorld(_world, _layerName.Value); 
    }

    private void AddToProjectiles(SpriteSheet drawable, Vector2 projectileTopleft, float rotation)
    {
        var projectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), drawable, projectileTopleft, _size, rotation, _movementSpeed)!;
        _projectiles.Add(projectile!);

        if (_world is null || _layerName is null)
        {
            return;
        }

        projectile.AddToCollisionWorld(_world, _layerName.Value); 
    }
}