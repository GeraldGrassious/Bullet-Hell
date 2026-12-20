using BulletHell.Entities.Core;

namespace BulletHell.Entities.Enemies;

public interface IEnemy
{
    public EntityBase? Target { get; set; }
    public bool CanRemove();
}