using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight
{
    public class Player
    {
        public Vector2 pos, dim;
        public Texture2D character;
        public Player(string path, Vector2 position, Vector2 dimension)
        {
            pos = position;
            dim = dimension;

            character = CharBasic.content.Load<Texture2D>(path);
        }

        // Variable para almacenar el estado anterior del teclado
        private KeyboardState prevKeyboardState;

        // Ultima direccion en donde se estaba mirando
        private Vector2 facingDirection = Vector2.UnitY;

        private bool isDodging = false;
        private Vector2 dodgeDirection;
        private int dodgeFrames = 0;

        const float walkSpeed = 5f;
        const float runSpeed = 10f;
        const float dodgeSpeed = 15f;
        const int dodgeDuration = 10; // Duración del esquive en frames
        public virtual void Update()
        {
            // Constructor del KeyboardState
            KeyboardState keyboardState = Keyboard.GetState();

            Vector2 direction = Vector2.Zero;
            if (keyboardState.IsKeyDown(Keys.W))
            {
                direction.Y--; //up
            }
            if (keyboardState.IsKeyDown(Keys.S))
            {
                direction.Y++; //down
            }
            if (keyboardState.IsKeyDown(Keys.A)) 
            { 
                direction.X--; 
            }
            if (keyboardState.IsKeyDown(Keys.D))
            {
                direction.X++;
            }
            
            if(direction != Vector2.Zero)
            {
                direction.Normalize();
                facingDirection = direction;
            }

            // Detectar si la tecla de esquivar (LeftControl) fue presionada
            bool dodgePressed = keyboardState.IsKeyDown(Keys.LeftControl) && prevKeyboardState.IsKeyUp(Keys.LeftControl);

            if (dodgePressed && !isDodging)
            {
                isDodging = true;
                dodgeFrames = dodgeDuration;

                // Si esta quieto, esquiva hacia donde mira
                dodgeDirection = direction != Vector2.Zero
                    ? direction
                    : facingDirection;
            }

            if (isDodging)
            {
                pos += dodgeDirection * dodgeSpeed;
                dodgeFrames--;
                if (dodgeFrames <= 0)
                {
                    isDodging = false;
                }
            }
            else
            {
                float speed = keyboardState.IsKeyDown(Keys.LeftShift)
                    ? runSpeed
                    : walkSpeed;

                pos += direction * speed;
            }

            prevKeyboardState = keyboardState;
        }

        public virtual void Draw()
        {
            if (character != null)
            { 
                CharBasic.spriteBatch.Draw(character, new Rectangle((int)pos.X, (int)pos.Y, (int)dim.X, (int)dim.Y), null, Color.White, 0.0f, new Vector2(character.Bounds.Width/2, character.Bounds.Height/2), new SpriteEffects(), 0);
            }
        }
    }
}
