using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BookAdventures
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch spriteBatch;

        Texture2D PlayerTexture;


        //Variables//

        public int Playerx = 50;
        public int Playery = 50; 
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

            PlayerTexture = new Texture2D(GraphicsDevice, 1, 1);
            PlayerTexture.SetData(new Color[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            KeyboardState keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Keys.D))
                {
                Playerx = Playerx + 10; 
                }
            if (keyboardState.IsKeyDown(Keys.A))
            {
                Playerx = Playerx - 10;
            }
            if (keyboardState.IsKeyDown(Keys.W))
            {
                Playery = Playery - 10;
            }
            if (keyboardState.IsKeyDown(Keys.S))
            {
                Playery = Playery + 10;
            }


            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin();

            spriteBatch.Draw(PlayerTexture, new Rectangle(Playerx, Playery, 50, 50), Color.Red);

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
