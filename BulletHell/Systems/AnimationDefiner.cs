using MonoGame.Extended.Graphics;
using System;
using System.Collections.Generic;

namespace BulletHell.Systems;

public static class AnimationDefiner
{
    public static void DefineAnimations(Dictionary<SpriteSheetNames, SpriteSheet> spriteSheets)
    {
        DefinePlayerAnimation(spriteSheets[SpriteSheetNames.Player]);
        DefineSpinnyAnimation(spriteSheets[SpriteSheetNames.SpinnyRing]);
        DefineSpinnyAnimation(spriteSheets[SpriteSheetNames.SpinnyBody]);
        DefineOrbAnimation(spriteSheets[SpriteSheetNames.Orb]);
        DefineVendingMachineAnimation(spriteSheets[SpriteSheetNames.VendingMachine]);
        DefineBottleAnimation(spriteSheets[SpriteSheetNames.Bottle]);
        DefineDropletAnimation(spriteSheets[SpriteSheetNames.Droplet]);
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
                .AddFrame("Brightness 0", timeSpan); 
        });

        spriteSheet.DefineAnimation("Brighten", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Brightness 0", timeSpan)
                .AddFrame("Brightness 1", timeSpan)
                .AddFrame("Brightness 2", timeSpan)
                .AddFrame("Brightness 3", timeSpan)
                .AddFrame("Brightness 4", timeSpan)
                .AddFrame("Brightness 5", timeSpan)
                .AddFrame("Brightness 6", timeSpan)
                .AddFrame("Brightness 7", timeSpan)
                .AddFrame("Brightness 8", timeSpan)
                .AddFrame("Brightness 9", timeSpan);
        });

        spriteSheet.DefineAnimation("Unbrighten", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Brightness 9", timeSpan)
                .AddFrame("Brightness 8", timeSpan)
                .AddFrame("Brightness 7", timeSpan)
                .AddFrame("Brightness 6", timeSpan)
                .AddFrame("Brightness 5", timeSpan)
                .AddFrame("Brightness 4", timeSpan)
                .AddFrame("Brightness 3", timeSpan)
                .AddFrame("Brightness 2", timeSpan)
                .AddFrame("Brightness 1", timeSpan)
                .AddFrame("Brightness 0", timeSpan);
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

    private static void DefineVendingMachineAnimation(SpriteSheet spriteSheet)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(0.1f);
        spriteSheet.DefineAnimation("Idle", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Pay 0", timeSpan);
        });

        spriteSheet.DefineAnimation("Pay", builder =>
        {
            builder.IsLooping(false)
                .AddFrame("Pay 0", timeSpan)
                .AddFrame("Pay 1", timeSpan) 
                .AddFrame("Pay 2", timeSpan) 
                .AddFrame("Pay 3", timeSpan) 
                .AddFrame("Pay 4", timeSpan) 
                .AddFrame("Pay 5", timeSpan) 
                .AddFrame("Pay 6", timeSpan) 
                .AddFrame("Pay 7", timeSpan)
                .AddFrame("Pay 8", timeSpan)
                .AddFrame("Pay 0", timeSpan);
        });
    }

    private static void DefineBottleAnimation(SpriteSheet spriteSheet)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(0.1f);
        spriteSheet.DefineAnimation("Spray", builder =>
        {
            builder.IsLooping(true)
                .AddFrame("Spray 0", timeSpan)
                .AddFrame("Spray 1", timeSpan)
                .AddFrame("Spray 2", timeSpan)
                .AddFrame("Spray 3", timeSpan)
                .AddFrame("Spray 4", timeSpan)
                .AddFrame("Spray 5", timeSpan)
                .AddFrame("Spray 4", timeSpan)
                .AddFrame("Spray 3", timeSpan)
                .AddFrame("Spray 2", timeSpan)
                .AddFrame("Spray 1", timeSpan);
        });
    }

    private static void DefineDropletAnimation(SpriteSheet spriteSheet)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(0.1f);
        spriteSheet.DefineAnimation("Drop", builder =>
        {
            builder.IsLooping(true)
                .AddFrame("Drop 0", timeSpan)
                .AddFrame("Drop 1", timeSpan)
                .AddFrame("Drop 2", timeSpan)
                .AddFrame("Drop 3", timeSpan)
                .AddFrame("Drop 4", timeSpan)
                .AddFrame("Drop 3", timeSpan)
                .AddFrame("Drop 2", timeSpan)
                .AddFrame("Drop 1", timeSpan);
        });
    }
}