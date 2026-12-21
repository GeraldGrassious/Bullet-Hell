using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using MonoGame.Extended.Graphics;
using System.Collections.Generic;
using System;

namespace BulletHell.Systems;

public enum TextureNames
{
    Enemy
}

public enum SpriteSheetNames 
{ 
    Player,
    Spinny,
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

        // Texture Atlases (for SpriteSheets)
        var playerTextureAtlas = content.Load<Texture2DAtlas>("SpriteSheetDefinitions/SunnySpriteSheet");

        // SpriteSheets
        SpriteSheets.Add(SpriteSheetNames.Player, new("SpriteSheet/SunnySpriteSheet", playerTextureAtlas));
    }
}