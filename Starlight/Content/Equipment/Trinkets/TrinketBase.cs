using Starlight.Content.Characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Equipment.Trinkets
{
    public class TrinketBase
    {
        public string Name { get; protected set; }

        protected List<StatModifier> modifiers = new();

        public virtual void Equip(PlayerStats stats)
        {
            foreach (var modifier in modifiers)
            {
                stats.AddModifier(modifier);
            }
        }


        public virtual void Unequip(PlayerStats stats)
        {
            foreach (var modifier in modifiers)
            {
                stats.RemoveModifier(modifier);
            }
        }
    }
}
