using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Content.Items.Weapons;

namespace Starlight.Source
{
    public class Arrow : Projectiles
    {
        public Arrow(
        Vector2 position,
        Vector2 direction, int arrowDamage, int weaponDamage)
        : base("Items/Images/arrow", position, direction, 12f, arrowDamage + weaponDamage, ProjectileOwner.Player, true)
        {
            arrowDamage = 12;
        }
    }
}