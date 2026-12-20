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
    // private readonly int _rotationArgumentIndex;

    public CircularProjectileShooter(float shootCooldown, int amountOfShots, CollisionWorld2D? world, LayerNames? layerName) 
        : base(shootCooldown, world, layerName)
    {
        _amountOfShots = amountOfShots;

        _rotationPerRound = 2 * MathF.PI / amountOfShots; 
    }

    public CircularProjectileShooter(float shootCooldown, int amountOfShots) 
        : this(shootCooldown, amountOfShots, null, null) {}


    public override void TryShoot(LayerNames targetLayer, params object[] arguments)
    {
        if (TimeSinceShot < ShootCooldown)
        {
            return;
        }

        for (int i = 0; i < _amountOfShots; i++)
        {
            var newProjectile = (TProjectile)Activator.CreateInstance(typeof(TProjectile), arguments)!;

            newProjectile.Rotation = i * _rotationPerRound;

            ConfigureNewProjectile(newProjectile, targetLayer);

            Projectiles.Add(newProjectile);
        }

        TimeSinceShot = 0;
    }
}