using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAdventures
{
    public class Player
    {

        public int Playerx = 50;
        public int Playery = 50;

        public void PlayerMovement()
        {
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
        }

        public void playerDraw(Game1 game, SpriteBatch spriteBatch, Texture2D PlayerTexture)
        {
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            spriteBatch.Draw(PlayerTexture, new Rectangle(Playerx, Playery, 50, 50), Color.Red);

            spriteBatch.End();
        }



    }
}
