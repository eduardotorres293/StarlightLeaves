using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Source.Engine;

namespace Starlight.Source
{
    public class Projectiles
    {
        public Vector2 pos, dir;

        public float Scale;

        public float Speed = 20f;
        public bool isThere = true;

        Texture2D texture;

        public Projectiles(string texturePath, Vector2 position, Vector2 direction, float scale)
        {
            texture = CharBasic.content.Load<Texture2D>(texturePath);

            pos = position;
            dir = direction;
            Scale = scale;

            if (dir != Vector2.Zero)
                dir.Normalize();
        }

        public virtual void Update()
        {
            pos += dir * Speed;

            if (pos.X < -100 ||
                pos.X > 1400 ||
                pos.Y < -100 ||
                pos.Y > 900)
            {
                isThere = false;
            }
        }

        public virtual void Draw()
        {
            CharBasic.spriteBatch.Draw(
                texture,
                pos,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                Scale,
                SpriteEffects.None,
                0f
            );
        }
    }
}
