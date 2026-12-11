using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Collisions;
using BulletHell.Entities.Core;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using System;
using BulletHell.Systems;

namespace BulletHell.EntityComponents;

public class ProjectileShooter<T> where T : Entity
{
    private readonly Texture2D _projectileTexture;
    private readonly Vector2 _size;
    private readonly float _movementSpeed;
    private readonly float _shootCooldown;
    private readonly List<T> _projectiles = [];
    private readonly CollisionWorld2D? _world;
    private readonly LayerNames? _layerName;
    private float _timeSinceShot = 0f;

    public ProjectileShooter(Texture2D projectileTexture, Vector2 size, float movementSpeed, float shootCooldown)
    {
        _projectileTexture = projectileTexture;
        _size = size;
        _movementSpeed = movementSpeed;
        _shootCooldown = shootCooldown;
        _world = null;
        _layerName = null;
    }

    public ProjectileShooter(Texture2D projectileTexture, Vector2 size, float movementSpeed, float shootCooldown, CollisionWorld2D world, LayerNames layerName) 
        : this(projectileTexture, size, movementSpeed, shootCooldown)
    {
        _world = world;
        _layerName = layerName;
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();

        _timeSinceShot += deltaTime;
    }

    public void TryShoot(Vector2 projectileTopleft, float rotation)
    {
        if (_timeSinceShot < _shootCooldown)
        {
            return;
        }

        var projectile = (T)Activator.CreateInstance(typeof(T), _projectileTexture, projectileTopleft, _size, rotation, _movementSpeed, IDGenerator.NextID())!;
        _projectiles.Add(projectile!);

        if (_world is null || _layerName is null)
        {
            return;
        }

        projectile.AddToCollisionWorld(_world, _layerName.Value);
    }
}