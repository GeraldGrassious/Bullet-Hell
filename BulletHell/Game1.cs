using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Input;
using MonoGame.Extended;
using BulletHell.Systems;
using BulletHell.Entities.Enemies;
using BulletHell.Entities.Player;
using MonoGame.Extended.ViewportAdapters;
using MonoGame.Extended.Collisions;
using System;

namespace BulletHell;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private TextureManager _textureManager = null!;
    private CollisionWorld2D _collisionWorld = null!;
    private BoxingViewportAdapter _viewportAdapter = null!;
    private OrthographicCamera _camera = null!;
    private Player _player = null!;
    private Enemy _enemy = null!;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = ScreenInfo.Width;
        _graphics.PreferredBackBufferHeight = ScreenInfo.Height;

        Window.AllowUserResizing = true;
        // Window.ClientSizeChanged += OnResize;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _textureManager = new();
        _collisionWorld = CollisionWorldTools.CreateWorld();

        _viewportAdapter = new(Window, GraphicsDevice, ScreenInfo.Width, ScreenInfo.Height);
        _camera = new OrthographicCamera(_viewportAdapter);

        ScreenInfo.Camera = _camera;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _textureManager.LoadContent(Content);

        _player = new(_textureManager.SpriteSheets[SpriteSheetNames.Player], new(200, 200), null, 200, _collisionWorld);
        _enemy = new(_textureManager.Textures[TextureNames.Enemy], null, new(500, 500), new(30, 30), 0, 50, _collisionWorld) { Target = _player };

        _player.AddToCollisionWorld(_collisionWorld, LayerNames.Players);
        _enemy.AddToCollisionWorld(_collisionWorld, LayerNames.Enemies);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        MouseExtended.Update();
        KeyboardExtended.Update();

        // TODO: Add your update logic here
        _player.Update(gameTime);
        _enemy.Update(gameTime);

        _collisionWorld.RebuildDynamicLayers();

        _player.ProcessCollisions(_collisionWorld);
        _enemy.ProcessCollisions(_collisionWorld);

        float t = 1 - MathF.Exp(-5f * gameTime.GetElapsedSeconds());  // Creates an easing effect
        _camera.Position = Vector2.Lerp(
            _camera.Position, 
            _player.Center - new Vector2(ScreenInfo.Width, ScreenInfo.Height) / 2, 
            t
        );

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: _camera.GetViewMatrix());

        _player.Draw(_spriteBatch);
        _enemy.Draw(_spriteBatch);

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
