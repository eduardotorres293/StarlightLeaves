using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Content.Characters.Mobs;
using Starlight.Source;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters
{


    public abstract class Character
    {
        // ** HITBOX**/
        private Texture2D pixel;
        public bool showHitbox = true;


        protected float damageFlashTimer;
        public Vector2 pos { get; protected set; }
        public Vector2 dim { get; protected set; }
        public Vector2 hitboxSize { get; protected set; }

        public float speed { get; protected set; }
        public int health { get; protected set; }

        protected Texture2D Texture;
        protected Character(string path, Vector2 position, Vector2 dimension) 
        {
            pos = position;
            dim = dimension;

            hitboxSize = dimension;

            Texture = CharBasic.content.Load<Texture2D>(path);

            // HJITBOCX
            pixel = new Texture2D(CharBasic.graphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
        }

        public abstract void Update(GameTime gameTime);

        public virtual void Draw()
        {
            Rectangle rectangle = new Rectangle(
                (int)pos.X,
                (int)pos.Y,
                (int)dim.X,
                (int)dim.Y);

            Vector2 origin = new Vector2(
                Texture.Width / 2f,
                Texture.Height / 2f);

            CharBasic.spriteBatch.Draw(
                Texture,
                rectangle,
                null,
                Color.White,
                0f,
                origin,
                SpriteEffects.None,
                0);

            if (damageFlashTimer > 0)
            {
                CharBasic.spriteBatch.Draw(
                    Texture,
                    rectangle,
                    null,
                    Color.Red * 1.5f,
                    0f,
                    origin,
                    SpriteEffects.None,
                    0);
            }

            // HITBOX
            if (showHitbox)
            {
                CharBasic.spriteBatch.Draw(
                    pixel,
                    Hitbox,
                    Color.Red * 0.35f
                );
            }
        }
        public virtual void UpdateDamageFlash(float deltaTime)
        {
            if (damageFlashTimer > 0)
                damageFlashTimer -= deltaTime;
        }
        public virtual void TakeDamage(int damage)
        {
            if (health <= 0)
                return;

            System.Diagnostics.Debug.WriteLine($"Daño recibido: {damage}");
            System.Diagnostics.Debug.WriteLine($"Vida restante: {health}");
            health -= damage;
            damageFlashTimer = 1f;


            if (health <= 0)
            {
                health = 0;
                Die();
            }
        }

        protected virtual void Die()
        {

        }
        public Rectangle Hitbox
        {
            get
            {
                return new Rectangle(
                    (int)(pos.X - hitboxSize.X / 2),
                    (int)(pos.Y - hitboxSize.Y / 2),
                    (int)hitboxSize.X,
                    (int)hitboxSize.Y
                );
            }
        }
    }
}
