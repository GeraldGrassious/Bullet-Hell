using MonoGame.Extended.Graphics;
using System;
using System.Collections.Generic;

namespace BulletHell.Systems;

public static class AnimationDefiner
{
    public static void DefineAnimations(Dictionary<SpriteSheetNames, SpriteSheet> spriteSheets)
    {
        DefinePlayerAnimation(spriteSheets[SpriteSheetNames.Player]);
        DefineSpinnyAnimation(spriteSheets[SpriteSheetNames.Spinny]);
        DefineOrbAnimation(spriteSheets[SpriteSheetNames.Orb]);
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

    private static void DefineSpinnyAnimation(SpriteSheet spriteSheet)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(0.1f);
        spriteSheet.DefineAnimation("Idle", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Teleport 0", timeSpan); 
        });

        spriteSheet.DefineAnimation("Teleport Away", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Teleport 0", timeSpan)
                .AddFrame("Teleport 1", timeSpan)
                .AddFrame("Teleport 2", timeSpan)
                .AddFrame("Teleport 3", timeSpan)
                .AddFrame("Teleport 4", timeSpan)
                .AddFrame("Teleport 5", timeSpan)
                .AddFrame("Teleport 6", timeSpan)
                .AddFrame("Teleport 7", timeSpan)
                .AddFrame("Teleport 8", timeSpan);
        });

        spriteSheet.DefineAnimation("Teleport In", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Teleport 9", timeSpan)
                .AddFrame("Teleport 10", timeSpan)
                .AddFrame("Teleport 11", timeSpan)
                .AddFrame("Teleport 12", timeSpan)
                .AddFrame("Teleport 13", timeSpan)
                .AddFrame("Teleport 14", timeSpan)
                .AddFrame("Teleport 15", timeSpan)
                .AddFrame("Teleport 16", timeSpan)
                .AddFrame("Teleport 17", timeSpan);
        });
    }

    private static void DefineOrbAnimation(SpriteSheet spriteSheet)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(0.1f);
        spriteSheet.DefineAnimation("Pulse", builder =>
        {
            builder.IsLooping(true)
                .AddFrame("Pulse 0", timeSpan)
                .AddFrame("Pulse 1", timeSpan) 
                .AddFrame("Pulse 2", timeSpan) 
                .AddFrame("Pulse 3", timeSpan) 
                .AddFrame("Pulse 4", timeSpan) 
                .AddFrame("Pulse 5", timeSpan) 
                .AddFrame("Pulse 6", timeSpan) 
                .AddFrame("Pulse 7", timeSpan);
        });
    }
}