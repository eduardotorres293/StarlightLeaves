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
    public abstract class Enemy : AnimatedCharacter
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
        private bool attacking;
        private float attackTimer;
        private float attackDuration = 0.4f;
        private bool damageDone;

        // EXPERIMENTO
        private bool isDodging = false;
        private bool canDodge = true;
        private float dodgeCooldown = 2f;
        private float currDodgeCooldown = 0f;
        private float dodgeTimer = 0f;
        private Vector2 dashDirection;
        const float dodgeSpeed = 1000f;
        const float dodgeDuration = 0.45f;
        protected float dodgeChance = 0.2f;
        protected bool canUseDodge = false;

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
        protected List<AttackType> attacks = new();

        protected float fleeRange = 100f;
        protected bool canFlee = false;

        protected float meleeRange = 80f;
        protected float projectileRange = 600f;

        protected int meleeDamage = 10;
        protected int projectileDamage = 5;
        public bool isAlive { get; protected set; } = true;
        public Enemy(string path, Vector2 position, Vector2 dimension, Player player, ProjectileBasic projectileManager) : base(path, position, dimension, 16, 16)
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


            //EXPERIMENTO
            if (canUseDodge && !canDodge)
            {
                currDodgeCooldown -= deltaTime;

                if (currDodgeCooldown <= 0)
                    canDodge = true;
            }

            Vector2 direction = player.pos - pos;

            //if (direction != Vector2.Zero)
            //{
            //    Vector2 dir = direction;
            //    dir.Normalize();

            //    if (Math.Abs(dir.X) > Math.Abs(dir.Y))
            //    {
            //        facing = dir.X > 0
            //            ? Facing.Right
            //            : Facing.Left;
            //    }
            //    else
            //    {
            //        facing = dir.Y > 0
            //            ? Facing.Down
            //            : Facing.Up;
            //    }
            //}

            if (attacking)
            {
                attackTimer -= deltaTime;


                if (!damageDone && attackTimer <= attackDuration / 2)
                {
                    player.TakeDamage(meleeDamage);

                    Vector2 dir = player.pos - pos;
                    player.ApplyKnockback(dir, 400f);

                    damageDone = true;
                }

                animationPlayer.Update(gameTime);

                if (animationPlayer.IsFinished)
                {
                    attacking = false;
                    ChangeState(CharacterState.Idle);
                }

                UpdateKnockback(deltaTime);
                UpdateDamageFlash(deltaTime);
                UpdatePhysicalInvulnerability(deltaTime);
                return;
            }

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

            if (canUseDodge && !isDodging && canDodge)
            {
                TryDodge();
            }

            if (isDodging)
            {
                float dashProgress = 1f - (dodgeTimer / dodgeDuration);

                float multiplier = MathF.Sin(MathF.PI * dashProgress);

                pos += dashDirection * dodgeSpeed * multiplier * deltaTime;

                dodgeTimer -= deltaTime;

                if (dodgeTimer <= 0)
                {
                    isDodging = false;
                }
            }





            if (stunTimer > 0)
            {
                stunTimer -= deltaTime;
            }
            else
            {


                float distance = direction.Length();

                //if (distance > meleeRange)
                //{
                    
                //    MoveTowardsPlayer(direction, deltaTime);
                //}
                //else
                //{
                    
                //    TryAttack(AttackType.Melee);
                //}

                if (canFlee && distance < fleeRange)
                {
                    ChangeState(CharacterState.Walk);
                    FleeFromPlayer(direction, deltaTime);
                }
                else if (distance < meleeRange && attacks.Contains(AttackType.Melee))
                {
                    if (meleeCooldownTimer <= 0)
                    {
                        TryAttack(AttackType.Melee);
                    }
                    else
                    {
                        ChangeState(CharacterState.Idle);
                    }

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
                            ChangeState(CharacterState.Walk);
                            MoveTowardsPlayer(direction, deltaTime);
                            break;


                        case CombatStyle.Ranged:

                            if (distance < fleeRange)
                            {
                                ChangeState(CharacterState.Walk);
                                FleeFromPlayer(direction, deltaTime);
                            }
                            else if (distance < projectileRange)
                            {
                                ChangeState(CharacterState.Idle);
                                TryAttack(AttackType.Projectile);
                            }
                            else
                            {
                                ChangeState(CharacterState.Walk);
                                MoveTowardsPlayer(direction, deltaTime);
                            }

                            break;


                        case CombatStyle.Hybrid:
                            ChangeState(CharacterState.Walk);
                            MoveTowardsPlayer(direction, deltaTime);
                            break;
                    }
                }
            }
            PlayAnimation();
            animationPlayer.Update(gameTime);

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
        protected virtual void TryDodge()
        {
            if (Random.Shared.NextDouble() <= dodgeChance)
            {
                if (!canDodge)
                    return;
                isDodging = true;
                canDodge = false;
                currDodgeCooldown = dodgeCooldown;
                Vector2 direction = player.pos - pos;
                dashDirection = direction != Vector2.Zero
                    ? direction
                    : facingDirection;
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
        protected virtual void MeleeAttack()
        {
            attacking = true;
            attackTimer = attackDuration;
            damageDone = false;

            ChangeState(CharacterState.Attack);

            //player.TakeDamage(meleeDamage);

            //Vector2 dir = player.pos - pos;
            //player.ApplyKnockback(dir, 400f);
            //PlayAnimation();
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
