using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace BookAdventures
{
    internal class Player : ScaledSprite
    {
        // NEW: variables that need to be remembered between frames
        Vector2 velocity;
        bool isGrounded;

        // NEW: settings you can tweak
        const float MoveSpeed = 600f;
        const float Gravity = 2000f;
        const float JumpSpeed = 800f;
        const float GroundY = 900f;
        const float Friction = 1000f;
        const float Acceleration = 1000f;
        const float TurnAcceleration = 1200f;



        public Player(Texture2D texture, Vector2 position) : base(texture, position) { }

        // CHANGED: runs once per frame
        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            KeyboardState keys = Keyboard.GetState();

            // Left/right

            float direction = 0;
            if (keys.IsKeyDown(Keys.A) && isGrounded) direction -= 1;
            if (keys.IsKeyDown(Keys.D) && isGrounded) direction += 1;
            if (direction != 0)
            {
                // Turning = pressing the opposite way to how we're moving
                bool isTurning = direction * velocity.X < 0;
                float accel;

                if (isTurning)
                {
                    accel = TurnAcceleration;
                }
                else
                {
                    accel = Acceleration;
                }

                velocity.X += direction * accel * dt;
                velocity.X = MathHelper.Clamp(velocity.X, -MoveSpeed, MoveSpeed);
            }
            else if (isGrounded && velocity.X > 0)
            {
                velocity.X = Math.Max(0, velocity.X - Friction * dt);
            }
            else if (isGrounded && velocity.X < 0)
            {
                velocity.X = Math.Min(0, velocity.X + Friction * dt);
            }


            // Jump
            if (keys.IsKeyDown(Keys.Space) && isGrounded)
                velocity.Y = -JumpSpeed;

            // Gravity, then move
            velocity.Y += Gravity * dt;
            position += velocity * dt;

            // Land on the floor
            isGrounded = false;
            if (position.Y + Rect.Height >= GroundY)
            {
                position.Y = GroundY - Rect.Height;
                velocity.Y = 0;
                isGrounded = true;
            }
        }
    }
}