using MonoGame.Extended.Collisions;
using MonoGame.Extended.Collisions.Layers;

namespace BulletHell.Systems;

public enum LayerNames
{
    Players,
    Enemies,
    Projectiles
}

public static class CollisionWorldTools
{
    public static CollisionWorld2D CreateWorld()
    {
        var _collisionWorld = new CollisionWorld2D();

        _collisionWorld.AddLayer(nameof(LayerNames.Players), new(new SpatialHash(new(64f, 64f))));
        _collisionWorld.AddLayer(nameof(LayerNames.Enemies), new(new SpatialHash(new(64f, 64f))));

        return _collisionWorld;
    }

    public static Layer CreateLayer()
    {
        return new(new SpatialHash(new(64f, 64f)));
    }
}