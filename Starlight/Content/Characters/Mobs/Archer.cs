using Microsoft.Xna.Framework;
using Starlight.Source;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters.Mobs
{
    public class Archer : Enemy
    {
        public Archer(Player player, Vector2 position, Vector2 dimension, ProjectileBasic projectileManager) : base("Items/Images/Bandit", position, dimension, player, projectileManager)
        {
            attacks.Add(AttackType.Projectile);

            canFlee = true;

            speed = 180f;
            health = 1000;

            meleeDamage = 25;
            projectileDamage = 10;

            meleeRange = 100f;
            projectileRange = 800f;

            meleeCooldown = 0.5f;
            projectileCooldown = 2f;
        }
    }
}
