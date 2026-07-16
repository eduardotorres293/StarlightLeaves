using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Source;
using Starlight.Source.Engine;
using Starlight.Source.Engine.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Starlight.Source.Projectiles;

namespace Starlight.Content.Characters.Mobs
{
    public abstract class Enemy : Character
    {
        public enum AttackType
        {
            Melee,
            Projectile
        }
        public enum CombatStyle
        {
            Melee,
            Ranged,
            Hybrid
        }
        protected CombatStyle combatStyle = CombatStyle.Melee;
        protected ProjectileBasic projectileManager;
        protected Player player;

        protected float meleeCooldown = 1f;
        protected float projectileCooldown = 2f;

        private float meleeCooldownTimer = 0f;
        private float projectileCooldownTimer = 0f;

        protected float secondaryAttackCooldown = 5f;
        private float secondaryAttackTimer = 0f;

        protected float projectileChance = 0.3f;

        protected float attackCooldown = 1f;
        private float currentAttackCooldown = 0f;
        protected List<AttackType> attacks = new();

        protected float fleeRange = 100f;
        protected bool canFlee = false;

        protected float meleeRange = 80f;
        protected float projectileRange = 600f;

        protected int meleeDamage = 10;
        protected int projectileDamage = 5;
        public bool isAlive { get; protected set; } = true;
        public Enemy(string path, Vector2 position, Vector2 dimension, Player player, ProjectileBasic projectileManager) : base(path, position, dimension)
        {
            this.player = player;
            this.projectileManager = projectileManager;

            speed = 100f;
            health = 100;
        }
        public override void Update(GameTime gameTime)
        {
            if (!player.isAlive)
                return;
            if (!isAlive)
                return;

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (meleeCooldownTimer > 0)
            {
                meleeCooldownTimer -= deltaTime;
            }

            if (secondaryAttackTimer > 0)
            {
                secondaryAttackTimer -= deltaTime;
            }

            if (projectileCooldownTimer > 0)
            {
                projectileCooldownTimer -= deltaTime;
            }

            if (stunTimer > 0)
            {
                stunTimer -= deltaTime;
            }
            else
            {
                Vector2 direction = player.pos - pos;

                float distance = direction.Length();

                if (canFlee && distance < fleeRange)
                {
                    FleeFromPlayer(direction, deltaTime);
                }
                else if (distance < meleeRange && attacks.Contains(AttackType.Melee))
                {
                    TryAttack(AttackType.Melee);

                    if (combatStyle == CombatStyle.Hybrid)
                    {
                        TrySecondaryAttack();
                    }
                }
                else
                {
                    switch (combatStyle)
                    {
                        case CombatStyle.Melee:

                            MoveTowardsPlayer(direction, deltaTime);
                            break;


                        case CombatStyle.Ranged:

                            if (distance < fleeRange)
                            {
                                FleeFromPlayer(direction, deltaTime);
                            }
                            else if (distance < projectileRange)
                            {
                                TryAttack(AttackType.Projectile);
                            }
                            else
                            {
                                MoveTowardsPlayer(direction, deltaTime);
                            }

                            break;


                        case CombatStyle.Hybrid:

                            MoveTowardsPlayer(direction, deltaTime);
                            break;
                    }
                }
            }
            UpdateKnockback(deltaTime);
            UpdateDamageFlash(deltaTime);
            UpdatePhysicalInvulnerability(deltaTime);
        }
        protected virtual void TrySecondaryAttack()
        {
            if (!attacks.Contains(AttackType.Projectile))
                return;

            if (secondaryAttackTimer > 0)
                return;

            if (Random.Shared.NextDouble() <= projectileChance)
            {
                ProjectileAttack();
                secondaryAttackTimer = secondaryAttackCooldown;
            }
        }
        private void MoveTowardsPlayer(Vector2 direction, float deltaTime)
        {
            if (direction != Vector2.Zero)
            {
                direction.Normalize();
                pos += direction * speed * deltaTime;
            }
        }
        private void FleeFromPlayer(Vector2 direction, float deltaTime)
        {
            if (direction != Vector2.Zero)
            {
                direction.Normalize();

                pos -= direction * speed * deltaTime;
            }
        }
        protected override void Die()
        {
            isAlive = false;
        }

        public override void Draw()
        {
            if (!isAlive)
                return;

            base.Draw();
        }
        protected void TryAttack(AttackType type)
        {
            if (!attacks.Contains(type))
                return;

            switch (type)
            {
                case AttackType.Melee:

                    if (meleeCooldownTimer > 0)
                        return;

                    MeleeAttack();

                    meleeCooldownTimer = meleeCooldown;
                    break;


                case AttackType.Projectile:

                    if (projectileCooldownTimer > 0)
                        return;

                    ProjectileAttack();

                    projectileCooldownTimer = projectileCooldown;
                    break;
            }
        }
        //protected virtual void Attack()
        //{
        //    if (currentAttackCooldown > 0)
        //        return;

        //    if (attacks.Contains(AttackType.Melee))
        //    {
        //        MeleeAttack();
        //    }


        //    if (attacks.Contains(AttackType.Projectile))
        //    {
        //        ProjectileAttack();
        //    }

        //    currentAttackCooldown = attackCooldown;
        //}
        protected virtual void MeleeAttack()
        {
            player.TakeDamage(meleeDamage);

            Vector2 dir = player.pos - pos;
            player.ApplyKnockback(dir, 400f);
        }

        protected string projectileSprite = "Sprites/bullet";
        protected float projectileScale = 1f;
        protected bool projectileDir = true;
        protected virtual void ProjectileAttack()
        {
            Vector2 dir = player.pos - pos;

            ShootProjectile(dir);
        }

        protected void ShootProjectile(Vector2 direction)
        {
            projectileManager.Add(
                new Projectiles(
                    projectileSprite,
                    pos,
                    direction,
                    projectileScale,
                    projectileDamage,
                    Projectiles.ProjectileOwner.Enemy,
                    projectileDir
                )
            );
        }
    }
}
