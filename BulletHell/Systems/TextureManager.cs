using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using MonoGame.Extended.Graphics;
using System.Collections.Generic;

namespace BulletHell.Systems;

public enum TextureNames
{
    
}

public enum SpriteSheetNames 
{ 
    Player
}

public sealed class TextureManager
{
    private Texture2DAtlas _playerTextureAtlas;

    public Dictionary<TextureNames, Texture2D> Textures { get; } = [];
    public Dictionary<SpriteSheetNames, SpriteSheet> SpriteSheets { get; } = [];

    public void LoadContent(ContentManager content)
    {
       _playerTextureAtlas = content.Load<Texture2DAtlas>("SpriteSheetDefinitions/SunnySpriteSheet");

       SetUpDictionaries();
    }

    private void SetUpDictionaries()
    {
        SpriteSheets.Add(SpriteSheetNames.Player, new("SpriteSheet/SunnySpriteSheet", _playerTextureAtlas));
    }
}