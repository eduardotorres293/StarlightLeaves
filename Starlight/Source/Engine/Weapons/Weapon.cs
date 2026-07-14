using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Starlight.Source.Engine;

namespace Starlight.Source.Engine.Weapons
{
    public class Weapon
    {
        public int damage { get; protected set;  }
        public Vector2 pos;
        public float rot;

        public float Scale;

        private int frames = 15;

        Texture2D texture;
        public bool IsVisible = true;

        public Weapon (string texturePath, Vector2 position, Vector2 direction, float scale)
        {
            texture = CharBasic.content.Load<Texture2D>(texturePath);
            pos = position;
            Scale = scale;

            rot = (float)System.Math.Atan2(direction.Y, direction.X);

            damage = 10;
        }

        public virtual void Update(Vector2 playerPos)
        {
            pos = playerPos;

            frames--;

            if (frames <= 0)
                IsVisible = false;
        }

        public virtual void Draw()
        {
            CharBasic.spriteBatch.Draw(
                texture,
                pos,
                null,
                Color.White,
                rot,
                new Vector2(texture.Width / 2f, texture.Height / 2f),
                Scale,
                SpriteEffects.None,
                0f
            );
        }

    }
}
