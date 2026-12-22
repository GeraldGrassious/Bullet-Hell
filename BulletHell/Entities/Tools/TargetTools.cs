namespace BulletHell.Entities.Tools;

public static class TargetTools
{
    public static float MakeTeleportDistanceValid(float teleportDistance, float minimumTeleportDistance)
    {
        if (teleportDistance < 0 && teleportDistance > -minimumTeleportDistance)
        {
            teleportDistance = -minimumTeleportDistance;
        }

        if (teleportDistance > 0 && teleportDistance < minimumTeleportDistance)
        {
            teleportDistance = minimumTeleportDistance;
        }

        return teleportDistance;
    }
}