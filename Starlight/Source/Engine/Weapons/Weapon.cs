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
        protected Player player;

        private float stabDistance;

        private Vector2 weaponOriginOffset = new Vector2(0, 32);
        protected virtual bool followPlayer => false;

        private bool canDealDamage;
        //private HashSet<Enemy> hitEnemies = new();
        private List<Hitbox> attackTrail = new();
        private SpriteEffects spriteEffect = SpriteEffects.None;
        private Vector2 currentDirection;
        public WeaponStats Stats { get; } = new();
        public Vector2 pos;
        protected Vector2 playerPos;
        public float rot;

        /*** REMVOER LUEGO ES HITBOX***/
        private Rectangle attackBox;
        private bool showHitbox = true;
        private Texture2D pixel;
        private Rectangle rangeBox;
        private bool showRange = true;


        public float Scale;
        protected float HoldDistance = 24f;
        protected Vector2 playerHitbox;


        protected List<Enemy> enemies;

        //private float frames = 40f;
        //public bool IsVisible = true;

        protected AttackType attackType = AttackType.None;
        private float attackAngle;
        private float attackProgress;
        private Vector2 attackDirection;
        protected Texture2D texture;

        protected bool isAttacking = false;
        private float attackTimer = 0f;

        public bool IsVisible => isAttacking;

        protected float cooldown;

        public bool CanAttack => cooldown <= 0 && !isAttacking;

        public Weapon (string texturePath, Vector2 position, Vector2 direction, float scale, Player player)
        {
            texture = CharBasic.content.Load<Texture2D>(texturePath);
            pos = position;
            Scale = scale;

            rot = (float)System.Math.Atan2(direction.Y, direction.X);


            // HITBOX
            pixel = new Texture2D(CharBasic.graphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
            this.player = player;
        }

        public virtual void Update(GameTime gameTime, Vector2 playerPos, Vector2 playerHitbox)
        {
            this.playerPos = playerPos;
            this.playerHitbox = playerHitbox;

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            for (int i = attackTrail.Count - 1; i >= 0; i--)
            {
                attackTrail[i].Update(deltaTime);

                if (attackTrail[i].Expired)
                    attackTrail.RemoveAt(i);
            }

            if (!isAttacking || followPlayer)
                pos = GetWeaponOrigin();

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
                GetDrawOrigin(),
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
            foreach (Hitbox box in attackTrail)
            {
                float alpha = box.LifeTime / box.MaxLifeTime;
                DrawRectangle(
                    box.Box,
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
            if (!CanAttack || isAttacking)
                return;
            canDealDamage = false;
            //hitEnemies.Clear();
            attackTrail.Clear();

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
                        pos = GetWeaponOrigin();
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
                        bool vertical = Math.Abs(attackDirection.Y) > Math.Abs(attackDirection.X);

                        if (vertical)
                        {
                            rot = GetBaseRotation();

                            float t = 1f - MathF.Pow(1f - attackProgress, 3f);
                            float distance = MathHelper.Lerp(0f, 50f, t);

                            pos = GetWeaponOrigin() + attackDirection * distance;

                            canDealDamage = attackProgress >= 0.98f;
                        }
                        else
                        {
                            pos = GetWeaponOrigin();
                            if (attackProgress >= 0.95f)
                                canDealDamage = true;

                            if (attackDirection.X > 0)
                            {
                                rot = MathHelper.Lerp(
                                    -MathHelper.PiOver2,
                                    0f,
                                    attackProgress
                                );
                            }
                            else
                            {
                                rot = MathHelper.Lerp(
                                    -MathHelper.PiOver2,
                                    -MathHelper.Pi,
                                    attackProgress
                                );
                            }
                        }

                        break;
                    }
                case AttackType.Stab:
                    {
                        rot = GetBaseRotation();

                        float distance = MathHelper.Lerp(
                            0f,
                            Stats.Range,
                            attackProgress
                        );

                        stabDistance = distance;

                        pos = GetWeaponOrigin();

                        canDealDamage = true;

                        break;
                    }
            }
        }
        protected virtual Vector2 GetDrawOrigin()
        {
            return new Vector2(0, texture.Height);
        }
        public void SetDirection(Vector2 direction)
        {
            currentDirection = direction;

            if (isAttacking)
                return;

            rot = MathF.Atan2(direction.Y, direction.X);

            spriteEffect = SpriteEffects.None;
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
        protected virtual Vector2 GetWeaponOrigin()
        {
            Vector2 direction = isAttacking
                ? attackDirection
                : currentDirection;

            Vector2 offset = new Vector2(
                direction.X * (playerHitbox.X * 0.5f),
                direction.Y * (playerHitbox.Y * 0.5f)
            );

            return playerPos + offset + direction * HoldDistance;
        }
        protected Vector2 GetWeaponTipPosition()
        {
            Vector2 direction = new Vector2(
                MathF.Cos(rot),
                MathF.Sin(rot)
            );

            float bladeLength = texture.Width * Scale * 0.85f;

            return pos + direction * bladeLength;
        }
        // El debug de la hitbox
        private void UpdateHitbox()
        {
            attackBox = CreateAttackHitbox();
        }
        private void CheckHit()
        {
            if (enemies == null)
                return;

            Rectangle currentHitbox = CreateAttackHitbox();

            attackTrail.Add( new Hitbox(currentHitbox, Stats.TrailLifetime));

            foreach (Enemy enemy in enemies)
            {
                //if (hitEnemies.Contains(enemy))
                //    continue;


                foreach (Hitbox box in attackTrail)
                {
                    if (box.Box.Intersects(enemy.Hitbox))
                    {
                        enemy.TakePhysicalDamage(realDamage());

                        enemy.ApplyKnockback(attackDirection, Stats.Knockback * 300f);
                        //hitEnemies.Add(enemy);
                        break;
                    }
                }
            }
        }
        protected int realDamage()
        {
            int damage = Stats.Damage + (int)(Stats.Damage * (player.Stats.TotalStrength / 20f));

            if (player != null)
            {
                damage += player.Stats.Damage;
            }

            return damage;
        }
        private Rectangle CreateAttackHitbox()
        {
            const float innerDistance = 40f;

            Vector2 direction = new(
                MathF.Cos(rot),
                MathF.Sin(rot)
            );

            Vector2 center;

            int size;

            if (attackType == AttackType.Stab)
            {
                size = 32;

                Vector2 stabPosition = pos + direction * stabDistance;

                center = stabPosition;
            }
            else
            {
                Vector2 innerPoint = pos + direction * innerDistance;

                center = innerPoint + direction * (Stats.Range * 0.5f);

                size = (int)Stats.Range;
            }

            return new Rectangle(
                (int)(center.X - size / 2),
                (int)(center.Y - size / 2),
                size,
                size
            );
        }
        protected abstract void PerformAttack();
    }
}
