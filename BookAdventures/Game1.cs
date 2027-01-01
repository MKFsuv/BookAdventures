using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BookAdventures
{
    public class Game1 : Game
    {
        Player player = new Player();
        StarterScreen starterScreen = new StarterScreen();
        private GraphicsDeviceManager _graphics;
        private SpriteBatch spriteBatch;

        Texture2D PlayerTexture;
        


        //Variables


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1800; 
            _graphics.PreferredBackBufferHeight = 1080; 
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            PlayerTexture = Content.Load<Texture2D>("Player Assets/PlayerChar");
            starterScreen.LoadContent(Content, GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            player.PlayerMovement();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            starterScreen.DrawThis(spriteBatch);

            player.playerDraw(this, spriteBatch, PlayerTexture);

            base.Draw(gameTime);
        }
    }
}
