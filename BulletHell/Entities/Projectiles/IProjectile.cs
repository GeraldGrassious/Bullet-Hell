using BulletHell.Systems;

namespace BulletHell.Entities.Projectiles;

public interface IProjectile
{
    public bool IsAlive { get; set; }
    public float Damage { get; }
    public float LifeTimer { get; set; }
    public LayerNames TargetLayer { get; set; }
}