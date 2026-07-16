using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Source.Engine.Weapons;

namespace Starlight.Content.Items.Weapons
{
    public class Sword : MeleeWeapon
    {
        public Sword(Vector2 position, Vector2 direction)
        : base("Items/Images/sword", position, direction, 2f)
        {
            Stats.Damage = 25;
            Stats.Knockback = 4f;
            Stats.CriticalChance = 0.10f;
            Stats.AttackSpeed = 1.2f;
            Stats.Range = 60f;
            
            attackType = AttackType.Horizontal;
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
