using Microsoft.Xna.Framework.Graphics;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters.NPC
{
    public class NoPlayableCharacter : AnimatedCharacter
    {
        public string DialogueID { get; }
        protected Player player;
        protected float seeToPlayer = 100f;
        public NoPlayableCharacter(string path, Vector2 position, Vector2 dimension, Player player) : base(path, position, dimension, 16, 16)
        {
            this.player = player;

            speed = 100f;
        }
        public override void Update(GameTime gameTime)
        {
            Vector2 direction = player.pos - pos;


            if (direction != Vector2.Zero)
            {
                Vector2 dir = direction;
                dir.Normalize();

                if (Math.Abs(dir.X) > Math.Abs(dir.Y))
                {
                    facing = dir.X > 0
                        ? Facing.Right
                        : Facing.Left;
                }
                else
                {
                    facing = dir.Y > 0
                        ? Facing.Down
                        : Facing.Up;
                }
            }

            PlayAnimation();
            animationPlayer.Update(gameTime);
        }
        public override void Draw()
        {
            base.Draw();
        }
        private void MoveRandomly(Vector2 direction, float deltaTime)
        {
            if (direction != Vector2.Zero)
            {
                direction.Normalize();
                pos += direction * speed * deltaTime;
            }
        }
        protected void Interact()
        {

        }
    }
}
