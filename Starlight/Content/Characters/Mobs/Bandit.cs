using Microsoft.Xna.Framework;
using Starlight.Source;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters.Mobs
{
    public class Bandit : Enemy
    {
        public Bandit(Player player, Vector2 position, Vector2 dimension, ProjectileBasic projectileManager) : base("Items/Images/Bandit", position, dimension, player, projectileManager)
        {
            combatStyle = CombatStyle.Melee;
            attacks.Add(AttackType.Melee);

            speed = 100f;
            health = 1000;

            meleeDamage = 25;
            projectileDamage = 10;

            meleeRange = 32f;
            projectileRange = 800f;

            meleeCooldown = 0.1f;
            projectileCooldown = 2f;
        }
    }
}
