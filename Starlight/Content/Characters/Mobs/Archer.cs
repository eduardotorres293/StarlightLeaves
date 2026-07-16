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
            combatStyle = CombatStyle.Ranged;
            attacks.Add(AttackType.Projectile);

            canFlee = true;

            speed = 180f;
            health = 1000;

            projectileDamage = 10;
            projectileRange = 800f;
            projectileCooldown = 2f;

            projectileSprite = "Sprites/arrow";
    }
    }
}
