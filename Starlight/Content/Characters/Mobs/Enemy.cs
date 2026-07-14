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

namespace Starlight.Content.Characters.Mobs
{
    public abstract class Enemy : Character
    {
        protected Player player;
        protected float attackCooldown = 1f;
        private float currentAttackCooldown = 0f;

        protected float attackRange = 50f;
        protected int attackDamage = 10;
        public bool isAlive { get; protected set; } = true;
        public Enemy(string path, Vector2 position, Vector2 dimension, Player player) : base(path, position, dimension)
        {
            this.player = player;
            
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

            if(currentAttackCooldown > 0f)
            {
                currentAttackCooldown -= deltaTime;
            }

            Vector2 direction = player.pos - pos;

            float distance = direction.Length();

            if (distance < attackRange)
            {
                Attack();
            }
            else if (distance < 1000f)
            {
                direction.Normalize();

                pos += direction * speed * deltaTime;
            }
            UpdateDamageFlash(deltaTime);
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
        protected virtual void Attack()
        {
            if (currentAttackCooldown > 0)
                return;

            player.TakeDamage(attackDamage);

            currentAttackCooldown = attackCooldown;
        }
    }
}
