using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Equipment.Trinkets
{
    public class StrenghtRing : TrinketBase
    {
        public StrenghtRing() { 
            Name = "Ring of Strength";

            modifiers.Add(new StatModifier(Characters.PlayerStats.StatType.Damage, 0));
        }
    }
}
