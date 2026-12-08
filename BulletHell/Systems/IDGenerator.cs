namespace BulletHell.Systems;

public static class IDGenerator
{
    private static int _nextID = 0;

    public static int NextID() => _nextID++;
}