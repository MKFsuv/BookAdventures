using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BookAdventures
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch spriteBatch;
        Player player;   // CHANGED: created in LoadContent instead
        StarterScreen starterScreen = new StarterScreen();

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1800;
            _graphics.PreferredBackBufferHeight = 1080;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            Texture2D texture = Content.Load<Texture2D>("Player Assets/PlayerChar");
            player = new Player(texture, new Vector2(100, 100));   // CHANGED
            starterScreen.LoadContent(Content, GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            player.Update(gameTime);   // CHANGED

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            starterScreen.DrawThis(spriteBatch);

            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            spriteBatch.Draw(player.texture, player.Rect, Color.White);   // CHANGED
            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}