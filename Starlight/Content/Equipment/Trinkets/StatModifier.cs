using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Starlight.Content.Characters.PlayerStats;

namespace Starlight.Content.Equipment.Trinkets
{
    public class StatModifier
    {
        public StatType stat;
        public int amount;

        public StatModifier(StatType stat, int amount)
        {
            this.stat = stat;
            this.amount = amount;
        }
    }
}
