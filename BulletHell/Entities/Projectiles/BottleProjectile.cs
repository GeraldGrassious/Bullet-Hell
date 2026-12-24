using System;
using BulletHell.Entities.Core;
using BulletHell.Entities.Tools;
using BulletHell.Systems;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using MonoGame.Extended.ECS;
using MonoGame.Extended.Collisions.Layers;
using BulletHell.EntityComponents;

namespace BulletHell.Entities.Projectiles;

public sealed class BottleProjectile : AnimatedEntity, IProjectile, IDamageDealer
{
    public bool IsAlive { get; set; } = true;
    public float Damage { get; set; } = 50f;
    public float LifeTimer { get; set; } = 6.5f;
    public LayerNames TargetLayer { get; set; }

    public override required float Rotation 
    { 
        get => base.Rotation; 
        set 
        {
            base.Rotation = value;
            (float sin, float cos) = MathF.SinCos(base.Rotation);

            _sin = sin;
            _cos = cos;
        }
    }

    private const float AnglePerDroplet = MathF.PI / 6f;
    private const float InitialDropletAngle = MathF.PI / 3f;
    private TextureManager _textureManager;
    private CollisionWorld2D _world;
    private LayerNames _dropletLayer;
    private float _sin;
    private float _cos;
    private float _timeUntilSplit = 1.5f;
    private bool _hasSplit = false;
    private readonly List<DropletProjectile> _droplets = [];

    public BottleProjectile(TextureManager textureManager, Vector2 position, CollisionWorld2D world, LayerNames dropletLayer)
        : base(textureManager.SpriteSheets[SpriteSheetNames.Bottle], position, null, 0, 75f, IDGenerator.NextID())
    {
        AnimatedSprite.SetAnimation("Spray");

        _textureManager = textureManager;
        _world = world;
        _dropletLayer = dropletLayer;
    }

    [SetsRequiredMembers]
    public BottleProjectile(TextureManager textureManager, Vector2 position, CollisionWorld2D world, LayerNames dropletLayer, float rotation)
        : this(textureManager, position, world, dropletLayer)
    {
        Rotation = rotation;

        (float sin, float cos) = MathF.SinCos(rotation);

        _sin = sin;
        _cos = cos;
    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();

        if (!_hasSplit)
        {
            float maxMoveDistance = MovementSpeed * deltaTime;

            Position += new Vector2(maxMoveDistance * _cos, maxMoveDistance * _sin);
            CollisionActor.Shape = RotatableCollisionActor.UpdateShape(Position, Size, Rotation);
        }
        else
        {
            foreach (var droplet in _droplets)
            {
                droplet.Update(gameTime);
            }
        }

        _droplets.RemoveAll(x => !x.IsAlive);

        LifeTimer -= deltaTime;
        
        _timeUntilSplit -= deltaTime;

        if (LifeTimer <= 0)
        {
            IsAlive = false;
        }

        if (_timeUntilSplit <= 0 && !_hasSplit)
        {
            _hasSplit = true;

            for (int i = 0; i < 5; i++)
            {
                _droplets.Add(new(_textureManager, Position, Rotation + (InitialDropletAngle - AnglePerDroplet * i)));
                _droplets[i].AddToCollisionWorld(_world, _dropletLayer);
            }
        }

        AnimatedSprite.Update(gameTime);
    }

    public override void Draw(SpriteBatch spriteBatch, float alpha = 1f)
    {
        if (!_hasSplit)
        {
            base.Draw(spriteBatch, alpha);
            spriteBatch.DrawBoundingBox(CollisionActor.Shape.BoundingBox, Color.Red);
            return;
        }


        foreach (var droplet in _droplets)
        {
            droplet.Draw(spriteBatch, alpha);
        }
    }

    public override void ProcessCollisions(CollisionWorld2D world)
    {
        if (_hasSplit)
        {
            foreach (var droplet in _droplets)
            {
                droplet.ProcessCollisions(world);
            }

            return;
        }

        foreach (var actor in world.QueryCandidates(CollisionActor, TargetLayer.ToString()))
        {
            if (CollisionActor.Shape.Intersects(actor.Shape))
            {
                CollisionTools.TryProjectileDamageEffectTarget(this, actor, new(StatusEffects.Slowness, 1.5f, 3f));

                break;
            }
        }
    }
}