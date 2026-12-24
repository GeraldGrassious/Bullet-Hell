using MonoGame.Extended.Collisions;
using BulletHell.Entities.Core;
using BulletHell.Entities.Projectiles;
using BulletHell.EntityComponents;

namespace BulletHell.Entities.Tools;

public static class CollisionTools
{
    /// <summary>
    /// Projectile implementing IProjectile will attempt to damage a target implementing IDamageable
    /// </summary>
    /// <remarks>
    /// Only use if collision is confirmed, as this method assumes it is
    /// </remarks>
    /// <param name="projectile"></param>
    /// <param name="target"></param>
    public static void TryProjectileDamageTarget(IProjectile projectile, ICollisionActor target)
    {
        projectile.IsAlive = false;

        if (projectile is not IDamageDealer projectileDamageDealer)
        {
            return;
        }

        if (target is not RotatableCollisionActor targetActor)
        {
            return;
        }

        if (targetActor.Entity is IDamageable targetDamageable)
        {
            targetDamageable.Health -= projectileDamageDealer.Damage;
        }
    }

    public static void TryProjectileDamageEffectTarget(IProjectile projectile, ICollisionActor target, StatusEffectInfo effectInfo)
    {
        projectile.IsAlive = false;

        if (projectile is not IDamageDealer projectileDamageDealer)
        {
            return;
        }

        if (target is not RotatableCollisionActor targetActor)
        {
            return;
        }

        if (targetActor.Entity is IDamageable targetDamageable)
        {
            targetDamageable.Health -= projectileDamageDealer.Damage;
        }

        if (targetActor.Entity is IStatusEffectable targetEffectable)
        {
            targetEffectable.StatusEffectManager.AddStatusEffect(effectInfo);
        }
    }
}