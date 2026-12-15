namespace BulletHell.Entities.Projectiles;

public interface IProjectile
{
    public bool IsAlive { get; set; }
    public float Damage { get; }
}