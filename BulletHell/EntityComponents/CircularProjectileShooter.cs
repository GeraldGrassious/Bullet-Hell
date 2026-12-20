using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Collisions;
using BulletHell.Entities.Projectiles;
using BulletHell.Entities.Core;
using BulletHell.Systems;
using System;
using MonoGame.Extended.Particles.Modifiers.Interpolators;

namespace BulletHell.EntityComponents;

public sealed class CircularProjectileShooter<TProjectile> : ProjectileShooter<TProjectile>
    where TProjectile : EntityBase, IProjectile
{
    private readonly int _amountOfShots;
    private readonly float _rotationPerRound;
    private readonly int _rotationArgumentIndex;

    public CircularProjectileShooter(float shootCooldown, int amountOfShots, int rotationArgumentIndex, CollisionWorld2D? world, LayerNames? layerName) 
        : base(shootCooldown, world, layerName)
    {
        _amountOfShots = amountOfShots;

        _rotationPerRound = 2 * MathF.PI / amountOfShots; 

        _rotationArgumentIndex = rotationArgumentIndex;
    }

    public CircularProjectileShooter(float shootCooldown, int amountOfShots, int rotationArgumentIndex) 
        : this(shootCooldown, amountOfShots, rotationArgumentIndex, null, null) {}


    public override void TryShoot(LayerNames targetLayer, params object[] arguments)
    {
        if (TimeSinceShot < ShootCooldown)
        {
            return;
        }

        // TProjectile[] newProjectiles = new TProjectile[_amountOfShots];

        // switch (ProjectileDrawable)
        // {
        //     case Texture2D projectileTexture:
        //         for (int i = 0; i < _amountOfShots; i++)
        //         { 
        //             newProjectiles[i] = CreateProjectile(projectileTexture, projectileTopleft, _rotationPerRound * i);
        //         }
        //         break;

        //     case SpriteSheet projectileSpriteSheet:
        //         for (int i = 0; i < _amountOfShots; i++)
        //         { 
        //             newProjectiles[i] = CreateProjectile(projectileSpriteSheet, projectileTopleft, _rotationPerRound * i);
        //         }
        //         break;
        // }

        for (int i = 0; i < _amountOfShots; i++)
        {
            arguments[_rotationArgumentIndex] = i * _rotationPerRound;
            var newProjectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), arguments)!;
            ConfigureNewProjectile(newProjectile, targetLayer);

            Projectiles.Add(newProjectile);
        }

        TimeSinceShot = 0;
    }
}