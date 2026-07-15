using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Content.Items.Weapons;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Engine.Weapons
{
    public abstract class Weapon
    {
        public WeaponStats Stats { get; } = new();
        public Vector2 pos;
        public float rot;

        public float Scale;

        private float frames = 40f;

        Texture2D texture;
        public bool IsVisible = true;

        protected float cooldown;

        public bool CanAttack => cooldown <= 0;

        public Weapon (string texturePath, Vector2 position, Vector2 direction, float scale)
        {
            texture = CharBasic.content.Load<Texture2D>(texturePath);
            pos = position;
            Scale = scale;

            rot = (float)System.Math.Atan2(direction.Y, direction.X);

        }

        public virtual void Update(GameTime gameTime, Vector2 playerPos)
        {
            pos = playerPos;

            if (cooldown > 0)
                cooldown -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            frames--;

            if (frames <= 0)
                IsVisible = false;

            if (cooldown < 0)
                cooldown = 0;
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
        public void Attack()
        {
            if (!CanAttack)
                return;

            PerformAttack();

            cooldown = 1f / Stats.AttackSpeed;
        }
        public void SetDirection(Vector2 direction)
        {
            rot = MathF.Atan2(direction.Y, direction.X);
        }
        protected abstract void PerformAttack();
    }
}
