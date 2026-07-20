using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Source;
using Starlight.Source.Engine;
using Starlight.Source.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters
{

    public enum CharacterState
    {
        Idle,
        Walk,
        Attack,
        Dodge,
        Dead
    }
    public abstract class Character
    {
        public enum Facing
        {
            Down,
            Left,
            Right,
            Up
        }

        // ** HITBOX**/
        private Texture2D pixel;
        public bool showHitbox = true;

        protected Vector2 kbVelocity = Vector2.Zero;
        protected float kbFriction = 10f;

        protected float knockbackResistance = 1f;

        public bool isStunned = false;
        protected float stunTimer;

        protected float damageFlashDuration = 0.15f;
        protected float damageFlashTimer;
        public Vector2 pos { get; protected set; }
        public Vector2 dim { get; protected set; }
        public Vector2 hitboxSize { get; protected set; }

        public float speed { get; protected set; }
        public int health { get; protected set; }

        protected float physicalDamageCooldown = 0f;

        public float PhysicalInvulnerabilityTime = 0.08f;

        protected Vector2 facingDirection = Vector2.UnitY;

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
            //if (animationPlayer.CurrentFrame == null)
            //    return;

            //TextureRegion frame = animationPlayer.CurrentFrame;

            //Rectangle destination = new Rectangle(
            //    (int)(pos.X - dim.X / 2),
            //    (int)(pos.Y - dim.Y / 2),
            //    (int)dim.X,
            //    (int)dim.Y);

            //CharBasic.spriteBatch.Draw(
            //    frame.Texture,
            //    destination,
            //    frame.sourceRect,
            //    Color.White);

            //if (damageFlashTimer > 0)
            //{
            //    CharBasic.spriteBatch.Draw(
            //        frame.Texture,
            //        destination,
            //        frame.sourceRect,
            //        Color.Red * 0.6f);
            //}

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
        protected void UpdatePhysicalInvulnerability(float deltaTime)
        {
            if (physicalDamageCooldown > 0)
                physicalDamageCooldown -= deltaTime;
        }
        public virtual void TakeDamage(int damage)
        {
            if (health <= 0)
                return;

            System.Diagnostics.Debug.WriteLine($"Daño recibido: {damage}");
            System.Diagnostics.Debug.WriteLine($"Vida restante: {health}");
            health -= damage;
            damageFlashTimer = damageFlashDuration;


            if (health <= 0)
            {
                health = 0;
                Die();
            }
        }
        public virtual void TakePhysicalDamage(int damage)
        {
            if (health <= 0)
                return;


            if (physicalDamageCooldown > 0)
                return;

            physicalDamageCooldown = PhysicalInvulnerabilityTime;
            System.Diagnostics.Debug.WriteLine($"Daño físico recibido: {damage}");
            System.Diagnostics.Debug.WriteLine($"Vida restante: {health - damage}");
            health -= damage;

            damageFlashTimer = damageFlashDuration;


            if (health <= 0)
            {
                health = 0;
                Die();
            }
        }
        public virtual void ApplyKnockback(Vector2 direction, float force)
        {
            if(direction != Vector2.Zero)
                direction.Normalize();

            kbVelocity += direction * (force / knockbackResistance);

            const float maxKnockbackSpeed = 1200f;

            if (kbVelocity.LengthSquared() > maxKnockbackSpeed * maxKnockbackSpeed)
            {
                kbVelocity.Normalize();
                kbVelocity *= maxKnockbackSpeed;
            }

            stunTimer = MathF.Max(stunTimer, 0.15f);
        }
        protected void UpdateKnockback(float deltaTime)
        {
            if (kbVelocity.LengthSquared() > 0.01f)
            {
                pos += kbVelocity * deltaTime;

                kbVelocity = Vector2.Lerp(
                    kbVelocity,
                    Vector2.Zero,
                    kbFriction * deltaTime);
            }
            else
            {
                kbVelocity = Vector2.Zero;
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
