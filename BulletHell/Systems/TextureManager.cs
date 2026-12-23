using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using MonoGame.Extended.Graphics;
using System.Collections.Generic;
using System;

namespace BulletHell.Systems;

public enum TextureNames
{
    Enemy,
    Stopper
}

public enum SpriteSheetNames 
{ 
    Player,
    SpinnyRing,
    SpinnyBody,
    Orb
}

public sealed class TextureManager
{
    public Dictionary<TextureNames, Texture2D> Textures { get; } = [];
    public Dictionary<SpriteSheetNames, SpriteSheet> SpriteSheets { get; } = [];

    public void LoadContent(ContentManager content)
    {
        SetUpDictionaries(content);
        AnimationDefiner.DefineAnimations(SpriteSheets);
    }

    private void SetUpDictionaries(ContentManager content)
    {
        // Textures
        Textures.Add(TextureNames.Enemy, content.Load<Texture2D>("Textures/OntarioInternetCoverage"));
        Textures.Add(TextureNames.Stopper, content.Load<Texture2D>("Textures/Stopper"));

        // Texture Atlases (for SpriteSheets)
        var playerTextureAtlas = content.Load<Texture2DAtlas>("SpriteSheetDefinitions/SunnySpriteSheet");
        var spinnyRingTextureAtlas = content.Load<Texture2DAtlas>("SpriteSheetDefinitions/SpinnyRingSpriteSheet");
        var spinnyBodyTextureAtlas = content.Load<Texture2DAtlas>("SpriteSheetDefinitions/SpinnyBodySpriteSheet");
        var orbTextureAtlas = content.Load<Texture2DAtlas>("SpriteSheetDefinitions/OrbSpriteSheet");

        // SpriteSheets
        SpriteSheets.Add(SpriteSheetNames.Player, new("SpriteSheets/SunnySpriteSheet", playerTextureAtlas));
        SpriteSheets.Add(SpriteSheetNames.SpinnyRing, new("SpriteSheets/SpinnyRingSpriteSheet", spinnyRingTextureAtlas));
        SpriteSheets.Add(SpriteSheetNames.SpinnyBody, new("SpriteSheets/SpinnyBodySpriteSheet", spinnyBodyTextureAtlas));
        SpriteSheets.Add(SpriteSheetNames.Orb, new("SpriteSheets/OrbSpriteSheet", orbTextureAtlas));
    }
}