using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Starlight.Content.Characters.Mobs;
using Starlight.Content.Items.Weapons;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Items.Tools
{
    public abstract class Tool
    {
        protected Texture2D texture;

        public Vector2 pos;
        public float rot;
        public float Scale;

        public ToolStats Stats { get; } = new();

        protected bool isUsing = false;
        private float useTimer = 0f;
        private float useProgress;

        protected float HoldDistance = 24f;

        private Vector2 currentDirection = Vector2.UnitY;
        private Vector2 useDirection;

        protected Vector2 playerPos;
        protected Vector2 playerHitbox;

        public bool IsVisible => isUsing;
        public bool IsUsing => isUsing;
        public bool CanUse => cooldown <= 0 && !isUsing;

        protected float cooldown;

        public Tool(string texturePath, float scale)
        {
            texture = CharBasic.content.Load<Texture2D>(texturePath);
            Scale = scale;
        }

        public virtual void Update(GameTime gameTime, Vector2 playerPosition, Vector2 playerHitbox)
        {
            this.playerPos = playerPosition;
            this.playerHitbox = playerHitbox;

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (cooldown > 0)
                cooldown -= deltaTime;

            if (!isUsing)
                pos = GetToolOrigin();

            if (isUsing)
            {
                useTimer -= deltaTime;
                useProgress = 1f - (useTimer / GetUseDuration());

                AnimateUse();

                if (useTimer <= 0)
                {
                    isUsing = false;
                    rot = MathF.Atan2(useDirection.Y, useDirection.X);
                }
            }

            if (cooldown < 0)
                cooldown = 0;
        }

        public virtual void Draw()
        {
            if (!IsVisible)
                return;

            CharBasic.spriteBatch.Draw(
                texture,
                pos,
                null,
                Color.White,
                rot,
                new Vector2(texture.Width / 2, texture.Height),
                Scale,
                SpriteEffects.None,
                0f
            );
        }

        public void Use()
        {
            if (!CanUse)
                return;

            isUsing = true;
            useTimer = GetUseDuration();
            useProgress = 0;

            useDirection = currentDirection;

            PerformUse();

            cooldown = GetUseDuration();
        }
        private void AnimateUse()
        {
            bool vertical = Math.Abs(useDirection.Y) > Math.Abs(useDirection.X);

            if (vertical)
            {
                rot = MathF.Atan2(useDirection.Y, useDirection.X);

                float t = 1f - MathF.Pow(1f - useProgress, 3f);
                float distance = MathHelper.Lerp(0f, 50f, t);

                pos = GetToolOrigin() + useDirection * distance;
            }
            else
            {
                pos = GetToolOrigin();

                if (useDirection.X > 0)
                {
                    rot = MathHelper.Lerp(-MathHelper.PiOver2, 0f, useProgress);
                }
                else
                {
                    rot = MathHelper.Lerp(-MathHelper.PiOver2, -MathHelper.Pi, useProgress);
                }
            }
        }

        private float GetUseDuration()
        {
            return 1f / Stats.Speed;
        }

        public void SetDirection(Vector2 direction)
        {
            currentDirection = direction;

            if (isUsing)
                return;

            rot = MathF.Atan2(direction.Y, direction.X);
        }

        protected virtual Vector2 GetToolOrigin()
        {
            Vector2 direction = isUsing ? useDirection : currentDirection;

            Vector2 offset = new Vector2(
                direction.X * (playerHitbox.X * 0.5f),
                direction.Y * (playerHitbox.Y * 0.5f)
            );

            return playerPos + offset + direction * HoldDistance;
        }

        protected abstract void PerformUse();
    }
}
