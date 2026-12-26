using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;
using BulletHell.Entities.Core;
using BulletHell.Entities.Enemies;
using BulletHell.Entities.Tools;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BulletHell.Systems;

public sealed class EnemyManager(EntityBase player, TextureManager textureManager, CollisionWorld2D world)
{
    public List<EntityBase> Enemies { get; private set; } = [];
    private const float SpawnTimer = 5f;
    private const float MinimumSpawnDistance = 225f;
    private const float MaximumSpawnDistance = 350f;
    private const int Offset = 300;
    private readonly EntityBase _player = player;
    private readonly TextureManager _textureManager = textureManager;
    private readonly CollisionWorld2D _world = world;
    private readonly Random _random = new();
    private float _timeSinceSpawn = 0f;

    public void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();

        _timeSinceSpawn += deltaTime;

        if (_timeSinceSpawn >= SpawnTimer)
        {
            _timeSinceSpawn = 0f;

            // var newEnemy = new Spinny
            // (
            //     _textureManager,
            //     _player.Center + new Vector2(TargetTools.MakeTeleportDistanceValid(_random.Next(-300, 300), 225f), TargetTools.MakeTeleportDistanceValid(_random.Next(-300, 300), 225f)),
            //     _world
            // ) 
            // { Target = _player };

            // var newEnemy = new Stopper(_textureManager, new(100, 100)) { Target = _player };

            var newEnemy = SpawnNewEnemy();

            newEnemy.AddToCollisionWorld(_world, LayerNames.Enemies);

            Enemies.Add(newEnemy);
        }

        Enemies.RemoveAll(x =>
        {
            if (x is IEnemy enemy)
            {
                return enemy.CanRemove();
            }

            return false;
        });

        foreach (var enemy in Enemies)
        {
            enemy.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (var enemy in Enemies)
        {
            enemy.Draw(spriteBatch);
        }
    }

    public void ProcessCollisions()
    {
        foreach (var enemy in Enemies)
        {
            enemy.ProcessCollisions(_world);
        }
    }

    private EntityBase SpawnNewEnemy()
    {
        Vector2 spawnLocation = TargetTools.GetRandomPosition(_player.Center, MinimumSpawnDistance, MaximumSpawnDistance);

        double percent = _random.NextDouble();

        if (percent < 0.2)
        {
            return new Stopper(_textureManager, spawnLocation) { Target = _player };
        }

        if (percent < 0.5)
        {
            return new VendingMachine(_textureManager, spawnLocation, _world) { Target = _player };
        }

        return new Spinny(_textureManager, spawnLocation, _world) { Target = _player };
    }
}