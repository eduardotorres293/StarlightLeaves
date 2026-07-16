using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Items.Weapons
{
    public class WeaponStats
    {
        public int Damage { get; set; }
        public float Knockback { get; set; }
        public float CriticalChance { get; set; }
        public float CriticalMultiplier { get; set; } = 2f;
        public float AttackSpeed { get; set; } // attacks per second
        // 1 ataque por segundo = 1f, 10f es 0.1 s
        public float Range { get; set; }

        public float AttackDuration { get; set; } = 0.15f;

        public float TrailLifetime { get; set; } = 0.08f;

        public int HitboxWidth = 50;
        public int HitboxHeight = 50;
    }
}
