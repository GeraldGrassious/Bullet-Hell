using MonoGame.Extended.Graphics;
using System;
using System.Collections.Generic;

namespace BulletHell.Systems;

public static class AnimationDefiner
{
    public static void DefineAnimations(Dictionary<SpriteSheetNames, SpriteSheet> spriteSheets)
    {
        DefinePlayerAnimation(spriteSheets[SpriteSheetNames.Player]);
    }

    private static void DefinePlayerAnimation(SpriteSheet spriteSheet)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(0.2f);

        spriteSheet.DefineAnimation("Idle Left", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Left 0", timeSpan);
        });

        spriteSheet.DefineAnimation("Idle Right", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Right 0", timeSpan);
        });

        spriteSheet.DefineAnimation("Walk Left", builder =>
        {
            builder.IsLooping(true)
                .AddFrame("Left 1", timeSpan)
                .AddFrame("Left 0", timeSpan)
                .AddFrame("Left 2", timeSpan)
                .AddFrame("Left 0", timeSpan);
        });

        spriteSheet.DefineAnimation("Walk Right", builder =>
        {
            builder.IsLooping(true)
                .AddFrame("Right 1", timeSpan)
                .AddFrame("Right 0", timeSpan)
                .AddFrame("Right 2", timeSpan)
                .AddFrame("Right 0", timeSpan);
        });
    }
}