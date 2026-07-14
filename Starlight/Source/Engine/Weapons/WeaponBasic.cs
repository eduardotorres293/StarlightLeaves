using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Engine.Weapons
{
    public class WeaponBasic
    {
        public List<Weapon> Weapons = new();

        public Weapon EquippedWeapon;

        public void Add(Weapon weapon)
        {
            Weapons.Add(weapon);

            if (EquippedWeapon == null)
            {
                EquippedWeapon = weapon;
            }
        }

        public void Equip(int index)
        {
            if (index >= 0 && index < Weapons.Count)
            {
                EquippedWeapon = Weapons[index];
            }
        }

        public void Remove(Weapon weapon)
        {
            Weapons.Remove(weapon);

            if (EquippedWeapon == weapon)
            {
                EquippedWeapon = null;
            }
        }
    }
}
