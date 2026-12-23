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
        var collisionWorld = new CollisionWorld2D();

        collisionWorld.AddLayer(nameof(LayerNames.Players), CreateLayer());
        collisionWorld.AddLayer(nameof(LayerNames.Enemies), CreateLayer());
        collisionWorld.AddLayer(nameof(LayerNames.Projectiles), CreateLayer());

        collisionWorld.EnableCollisionBetweenLayers(nameof(LayerNames.Players), nameof(LayerNames.Enemies));
        collisionWorld.EnableCollisionBetweenLayers(nameof(LayerNames.Players), nameof(LayerNames.Projectiles));
        collisionWorld.EnableCollisionBetweenLayers(nameof(LayerNames.Enemies), nameof(LayerNames.Projectiles));

        return collisionWorld;
    }

    public static Layer CreateLayer()
    {
        return new(new SpatialHash(new(64f, 64f)));
    }
}