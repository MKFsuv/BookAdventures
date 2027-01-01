using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAdventures
{
    public class StarterScreen
    {

        private Texture2D background;
        private Texture2D Platforms;

        public void LoadContent(ContentManager content, GraphicsDevice graphicsDevice)
        {
            background = content.Load<Texture2D>("Levels//First Page Level//First Screen");

            Platforms = new Texture2D(graphicsDevice, 1, 1);
            Platforms.SetData(new[] { Color.White });

        }

        public void DrawThis(SpriteBatch spriteBatch)
        {
            
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            spriteBatch.Draw(background, new Rectangle(0, 0, 1800, 1080), Color.White);

            spriteBatch.End();
        }

    }
}
