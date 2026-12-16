using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Collisions;
using BulletHell.Entities.Projectiles;
using BulletHell.Entities.Core;
using BulletHell.Systems;
using System;

namespace BulletHell.EntityComponents;

public sealed class CircularProjectileShooter<TProjectile, TDrawable> : ProjectileShooter<TProjectile, TDrawable>
    where TProjectile : EntityBase, IProjectile
    where TDrawable : class
{
    private readonly int _amountOfShots;
    private readonly float _rotationPerRound;

    public CircularProjectileShooter(TDrawable projectileDrawable, Vector2 size, float movementSpeed, float shootCooldown, int amountOfShots) 
        : base(projectileDrawable, size, movementSpeed, shootCooldown)
    {
        _amountOfShots = amountOfShots;

        _rotationPerRound = 2 * MathF.PI / amountOfShots;
    }

    public CircularProjectileShooter(TDrawable projectileDrawable, Vector2 size, float movementSpeed, float shootCooldown, int amountOfShots, CollisionWorld2D? world, LayerNames? layerName) 
        : base(projectileDrawable, size, movementSpeed, shootCooldown, world, layerName)
    {
        _amountOfShots = amountOfShots;

        _rotationPerRound = 2 * MathF.PI / amountOfShots; 
    }

    public override void TryShoot(Vector2 projectileTopleft, float rotation, LayerNames targetLayer)
    {
        if (TimeSinceShot < ShootCooldown)
        {
            return;
        }

        TProjectile[] newProjectiles = new TProjectile[_amountOfShots];

        switch (ProjectileDrawable)
        {
            case Texture2D projectileTexture:
                for (int i = 0; i < _amountOfShots; i++)
                { 
                    newProjectiles[i] = CreateProjectile(projectileTexture, projectileTopleft, _rotationPerRound * i);
                }
                break;

            case SpriteSheet projectileSpriteSheet:
                for (int i = 0; i < _amountOfShots; i++)
                { 
                    newProjectiles[i] = CreateProjectile(projectileSpriteSheet, projectileTopleft, _rotationPerRound * i);
                }
                break;
        }

        foreach (var newProjectile in newProjectiles)
        {
            ConfigureNewProjectile(newProjectile, targetLayer);
        }

        TimeSinceShot = 0;
    }
}