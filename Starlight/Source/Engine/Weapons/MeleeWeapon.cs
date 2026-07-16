using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starlight.Source.Engine.Weapons
{
    public abstract class MeleeWeapon : Weapon
    {
        protected MeleeWeapon(string texturePath, Vector2 position, Vector2 direction, float scale, Player player)
        : base(texturePath, position, direction, scale, player)
        {
        }
        protected override void PerformAttack()
        {
            Swing();
        }

        protected abstract void Swing();
    }
}
