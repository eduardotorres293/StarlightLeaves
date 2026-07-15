using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Content.Characters.Mobs;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source
{
    public class Projectiles
    {
        public float rot;
        public bool rotateToDir;
        public int Damage { get; private set; }
        public Vector2 pos, dir;

        public float Scale;

        public float Speed = 600f;
        public bool isThere = true;

        Texture2D texture;

        public Projectiles(string texturePath, Vector2 position, Vector2 direction, float scale, int damage, bool rotateToDir = false)
        {
            texture = CharBasic.content.Load<Texture2D>(texturePath);

            pos = position;
            dir = direction;
            Scale = scale;

            this.rotateToDir = rotateToDir;

            Damage = damage;

            if (dir != Vector2.Zero)
                dir.Normalize();

            if (rotateToDir)
                rot = MathF.Atan2(dir.Y, dir.X);
        }

        public virtual void Update(GameTime gameTime, Rectangle cameraBounds)
        {
            Rectangle area = cameraBounds;
            pos += dir * Speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
            area.Inflate(200, 200);

            Rectangle projectileRect = new Rectangle(
                (int)(pos.X - texture.Width * Scale / 2),
                (int)(pos.Y - texture.Height * Scale / 2),
                (int)(texture.Width * Scale),
                (int)(texture.Height * Scale)
            );

            if (!area.Intersects(Hitbox))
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
                rot,
                new Vector2(texture.Width /2f, texture.Height /2f),
                Scale,
                SpriteEffects.None,
                0f
            );
        }
        public Rectangle Hitbox
        {
            get
            {
                return new Rectangle(
                    (int)(pos.X - (texture.Width * Scale) / 2),
                    (int)(pos.Y - (texture.Height * Scale) / 2),
                    (int)(texture.Width * Scale),
                    (int)(texture.Height * Scale)
                );
            }
        }
    }
}
