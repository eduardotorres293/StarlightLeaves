using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Content.Characters.Mobs;
using Starlight.Content.Items.Weapons;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Engine.Weapons
{
    public abstract class Weapon
    {
        public enum AttackType
        {
            None,
            Horizontal,
            Overhead,
            Stab
        }
        private bool canDealDamage;
        private HashSet<Enemy> hitEnemies = new();
        private List<Rectangle> attackTrail = new();
        private SpriteEffects spriteEffect = SpriteEffects.None;
        private Vector2 currentDirection;
        public WeaponStats Stats { get; } = new();
        public Vector2 pos;
        private Vector2 originalPos;
        public float rot;

        /*** REMVOER LUEGO ES HITBOX***/
        private Rectangle attackBox;
        private bool showHitbox = true;
        private Texture2D pixel;
        private Rectangle rangeBox;
        private bool showRange = true;


        public float Scale;

        protected List<Enemy> enemies;

        //private float frames = 40f;
        //public bool IsVisible = true;

        protected AttackType attackType = AttackType.None;
        private float attackAngle;
        private float attackProgress;
        private Vector2 attackDirection;
        Texture2D texture;

        protected bool isAttacking = false;
        private float attackTimer = 0f;

        public bool IsVisible => isAttacking;

        protected float cooldown;

        public bool CanAttack => cooldown <= 0;

        public Weapon (string texturePath, Vector2 position, Vector2 direction, float scale)
        {
            texture = CharBasic.content.Load<Texture2D>(texturePath);
            pos = position;
            Scale = scale;

            rot = (float)System.Math.Atan2(direction.Y, direction.X);


            // HITBOX
            pixel = new Texture2D(CharBasic.graphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
        }

        public virtual void Update(GameTime gameTime, Vector2 playerPos)
        {
            if (!isAttacking)
                pos = playerPos;

            if (cooldown > 0)
                cooldown -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (isAttacking)
            {
                attackTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

                attackProgress = 1f - (attackTimer / Stats.AttackDuration);


                AnimateAttack();
                UpdateHitbox();

                if (canDealDamage)
                {
                    CheckHit();
                }

                if (attackTimer <= 0)
                {
                    isAttacking = false;
                    rot = MathF.Atan2(
                        attackDirection.Y,
                        attackDirection.X
                    );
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
                new Vector2(texture.Width * 0.15f, texture.Height / 2f),
                Scale,
                spriteEffect,
                0f
            );

            // HITBOX
            if (showHitbox)
            {
                DrawRectangle(
                    attackBox,
                    Color.Red * 0.4f
                );

                DrawRectangle(
                    rangeBox,
                    Color.Yellow * 0.3f
                );
            }
            foreach (Rectangle box in attackTrail)
            {
                DrawRectangle(
                    box,
                    Color.Red * 0.25f
                );
            }
        }

        //*** REMOVER LUEGO ES HITBOX ***/
        private void DrawRectangle(Rectangle rectangle, Color color)
        {
            CharBasic.spriteBatch.Draw(
                pixel,
                rectangle,
                color
            );
        }

        public void Attack()
        {
            canDealDamage = false;
            hitEnemies.Clear();
            attackTrail.Clear();

            originalPos = pos;
            if (!CanAttack)
                return;

            isAttacking = true;
            attackTimer = Stats.AttackDuration;

            attackProgress = 0;

            attackDirection = new Vector2(
                MathF.Cos(rot),
                MathF.Sin(rot)
            );

            PerformAttack();

            cooldown = 1f / Stats.AttackSpeed;
        }
        public void AnimateAttack()
        {
            canDealDamage = false;
            if (attackType == AttackType.None)
                return;


            switch (attackType)
            {
                case AttackType.Horizontal:
                    {
                        canDealDamage = true;
                        float horizontalAngle =
                            MathHelper.Lerp(
                                -MathHelper.PiOver2,
                                MathHelper.PiOver2,
                                attackProgress
                            );

                        rot = GetBaseRotation() + horizontalAngle;

                        break;
                    }

                case AttackType.Overhead:
                    {
                        if (attackProgress >= 0.95f)
                        {
                            canDealDamage = true;
                        }

                        Vector2 baseDir = attackDirection;

                        if (Math.Abs(baseDir.Y) > Math.Abs(baseDir.X))
                        {
                            rot = GetBaseRotation();

                            float distance = MathHelper.Lerp(
                                -Stats.Range,
                                0,
                                attackProgress
                            );

                            pos = originalPos + attackDirection * distance;
                        }
                        else
                        {
                            float directionSign = attackDirection.X >= 0 ? 1f : -1f;

                            float overheadAngle = MathHelper.Lerp(
                                -MathHelper.PiOver2,
                                MathHelper.PiOver2,
                                attackProgress
                            ) * directionSign;

                            rot = GetBaseRotation() + overheadAngle;
                        }

                        break;
                    }
                case AttackType.Stab:
                    {
                        canDealDamage = true;
                        rot = GetBaseRotation();

                        float distance =
                            MathF.Sin(
                                attackProgress * MathF.PI
                            ) * 50f;


                        pos = originalPos +
                            attackDirection * distance;

                        break;
                    }
            }
        }
        private void UpdateHitbox()
        {
            Vector2 direction = new Vector2(
                MathF.Cos(rot),
                MathF.Sin(rot)
            );

            Vector2 hitPos = pos + direction * Stats.Range;


            // Hitbox real de daño
            attackBox = new Rectangle(
                (int)hitPos.X - 25,
                (int)hitPos.Y - 25,
                50,
                50
            );


            // Área máxima del rango
            rangeBox = new Rectangle(
                (int)(pos.X + direction.X * Stats.Range / 2) - 10,
                (int)(pos.Y + direction.Y * Stats.Range / 2) - 10,
                (int)Stats.Range,
                20
            );
        }

        public void SetDirection(Vector2 direction)
        {
            currentDirection = direction;
            rot = MathF.Atan2(direction.Y, direction.X);

            spriteEffect = direction.X < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
        }
        public void SetEnemies(List<Enemy> enemies)
        {
            this.enemies = enemies;
        }
        private float GetBaseRotation()
        {
            return MathF.Atan2(
                attackDirection.Y,
                attackDirection.X
            );
        }
        private void CheckHit()
        {
            if (enemies == null)
                return;


            Vector2 direction = new Vector2(
                MathF.Cos(rot),
                MathF.Sin(rot)
            );


            Vector2 hitPos = pos + direction * Stats.Range;


            Rectangle currentHitbox = new Rectangle(
                (int)hitPos.X - 25,
                (int)hitPos.Y - 25,
                50,
                50
            );


            attackTrail.Add(currentHitbox);


            foreach (Enemy enemy in enemies)
            {
                if (hitEnemies.Contains(enemy))
                    continue;


                foreach (Rectangle box in attackTrail)
                {
                    if (box.Intersects(enemy.Hitbox))
                    {
                        enemy.TakeDamage(Stats.Damage);
                        hitEnemies.Add(enemy);
                        break;
                    }
                }
            }
        }
        protected abstract void PerformAttack();
    }
}
