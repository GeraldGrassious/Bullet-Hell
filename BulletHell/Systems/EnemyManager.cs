using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;
using BulletHell.Entities.Core;
using BulletHell.Entities.Enemies;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Dynamic;

namespace BulletHell.Systems;

public sealed class EnemyManager(EntityBase player, TextureManager textureManager, CollisionWorld2D world)
{
    public List<EntityBase> Enemies { get; private set; } = [];
    private const float SpawnTimer = 2f;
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

            var newEnemy = new Enemy
            (
                _textureManager.Textures[TextureNames.Enemy], 
                null, 
                new(_player.Center.X + _random.Next(-Offset, Offset), _player.Center.Y + _random.Next(-Offset, Offset)), 
                new(30, 30), 
                0, 
                50, 
                _world
            ) 
            { Target = _player };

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
}