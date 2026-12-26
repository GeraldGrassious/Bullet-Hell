using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace BulletHell.EntityComponents;

public enum StatusEffects
{
    Slowness,
    ReversedControls
}

public record StatusEffectInfo
{
    public StatusEffects Effect { get; }
    public float Strength { get; }
    public float Duration { get; set; }

    public StatusEffectInfo(StatusEffects statusEffect, float strength, float duration)
    {
        Effect = statusEffect;
        Strength = strength;
        Duration = duration;
    }
}

public sealed class StatusEffectManager
{
    // private readonly HashSet<StatusEffects> _currentStatusEffects = [];
    private readonly List<StatusEffectInfo> _currentStatusEffectsInfo = [];

    public void Update(GameTime gameTime)
    {
        float deltaTime = gameTime.GetElapsedSeconds();

        foreach (var statusEffect in _currentStatusEffectsInfo)
        {
            statusEffect.Duration -= deltaTime;

            // if (statusEffect.Duration <= 0f)
            // {
            //     _currentStatusEffects.Remove(statusEffect.StatusEffect);
            // }
        }

        _currentStatusEffectsInfo.RemoveAll(x => x.Duration <= 0f);

    }

    public void AddStatusEffect(StatusEffects statusEffect, float strength, float duration)
    {
        StatusEffectInfo newStatusEffect = new(statusEffect, strength, duration);

        // _currentStatusEffects.Add(statusEffect);
        _currentStatusEffectsInfo.Add(newStatusEffect);
    }

    public void AddStatusEffect(StatusEffectInfo statusEffectInfo)
    {
        _currentStatusEffectsInfo.Add(statusEffectInfo);
    }

    public float GetMovementMultiplier()
    {
        float multiplier = 1f;

        foreach (var statusEffect in _currentStatusEffectsInfo)
        {
            switch (statusEffect.Effect)
            {
                case StatusEffects.Slowness:
                    multiplier /= statusEffect.Strength;
                    break;

                case StatusEffects.ReversedControls:
                    multiplier *= -1;
                    break;
            }
        }

        return multiplier;
    }
}