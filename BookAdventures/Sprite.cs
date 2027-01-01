using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BookAdventures
{
    internal class Sprite
    {
        public Texture2D texture;
        public Vector2 position;

        public Sprite(Texture2D texture, Vector2 position)
        {
            this.texture = texture;
            this.position = position;
        }

        // NEW: lets Player override it
        public virtual void Update(GameTime gameTime) { }
    }
}