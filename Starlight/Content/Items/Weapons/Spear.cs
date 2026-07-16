using Microsoft.Xna.Framework;
using Starlight.Source.Engine.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Items.Weapons
{
    public class Spear : MeleeWeapon
    {
        public Spear(Vector2 position, Vector2 direction)
        : base("Items/Images/sword", position, direction, 2f)
        {
            Stats.Damage = 25;
            Stats.Knockback = 4f;
            Stats.CriticalChance = 0.10f;
            Stats.AttackSpeed = 1.2f;
            Stats.Range = 200f;

            attackType = AttackType.Stab;
            Stats.AttackDuration = 0.45f;
        }

        public override void Update(GameTime gameTime, Vector2 playerPos)
        {
            base.Update(gameTime, playerPos);

        }
        protected override void Swing()
        {

        }
    }
}
