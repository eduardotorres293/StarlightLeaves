using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Starlight.Content.Equipment.Trinkets;

namespace Starlight.Content.Characters
{
    public class PlayerStats
    {
        public enum StatType
        {
            Health,
            Strenght,
            Damage,
            Dexterity,
            Constitution,
            Energy,
            AttackSpeed,
            MoveSpeed,
            CriticalChance,
            ProjectileDamage
        }
        public int BaseHealth { get; private set; } = 100;
        public int BaseStrength { get; private set; } = 20;
        public int BaseDexterity { get; private set; } = 10;
        public int BaseConstitution { get; private set; } = 10;
        public int BaseEnergy { get; private set; } = 10;

        private List<StatModifier> modifiers = new();

        public int TotalStrength =>
            BaseStrength + modifiers
            .Where(x => x.stat == StatType.Strenght)
            .Sum(x => x.amount);

        public int MaxHealth =>
        BaseHealth + modifiers
        .Where(x => x.stat == StatType.Health)
        .Sum(x => x.amount);


        public int Damage =>
            modifiers
            .Where(x => x.stat == StatType.Damage)
            .Sum(x => x.amount);


        public float AttackSpeed =>
            1f + modifiers
            .Where(x => x.stat == StatType.AttackSpeed)
            .Sum(x => x.amount);


        public void AddModifier(StatModifier modifier)
        {
            modifiers.Add(modifier);
        }


        public void RemoveModifier(StatModifier modifier)
        {
            modifiers.Remove(modifier);
        }
    }
}
