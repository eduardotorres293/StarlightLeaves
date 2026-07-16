using Microsoft.Xna.Framework;
using Starlight.Source;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters.Mobs
{
    public class Monster1 : Enemy
    {
        public Monster1(Player player, Vector2 position, Vector2 dimension, ProjectileBasic projectileManager) : base("Items/Images/Bandit", position, dimension, player, projectileManager)
        {
            combatStyle = CombatStyle.Hybrid;

            hitboxSize = new Vector2(200, 200);

            attacks.Add(AttackType.Melee);
            attacks.Add(AttackType.Projectile);

            speed = 180f;
            health = 10000;

            meleeDamage = 25;
            projectileDamage = 10;

            meleeRange = 100f;

            meleeCooldown = 0.5f;

            secondaryAttackCooldown = 3f;
            projectileChance = 0.3f;
        }

        protected override void ProjectileAttack()
        {
            int amount = 12;

            for (int i = 0; i < amount; i++)
            {
                float angle = MathHelper.TwoPi * i / amount;

                Vector2 direction = new Vector2(
                    MathF.Cos(angle),
                    MathF.Sin(angle)
                );

                ShootProjectile(direction);
            }
        }
    }
}
