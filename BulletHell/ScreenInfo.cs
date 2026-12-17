using MonoGame.Extended;

namespace BulletHell;

public static class ScreenInfo
{
    public const int Width = 800;
    public const int Height = 600;
    public static OrthographicCamera Camera { get; set; } = null!;
}