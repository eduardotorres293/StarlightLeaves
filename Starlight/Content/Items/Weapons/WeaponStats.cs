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
        public float AttackSpeed { get; set; }
        public float Range { get; set; }
    }
}
