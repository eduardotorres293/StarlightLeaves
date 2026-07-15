using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters.Mobs
{
    public class Bandit : Enemy
    {
        public Bandit(Player player, Vector2 position, Vector2 dimension) : base("Items/Images/Bandit", position, dimension, player)
        {
            speed = 100f;
            health = 1000;
            attackDamage = 10;
            attackRange = 150f;
            attackCooldown = 1.5f;
        }
    }
}
