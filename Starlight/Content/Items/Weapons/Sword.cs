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
        public Sword(Vector2 position, Vector2 direction, Player player)
        : base("Items/Images/sword", position, direction, 2f, player)
        {
            Stats.Damage = 25;
            Stats.Knockback = 4f;
            Stats.CriticalChance = 0.10f;
            Stats.AttackSpeed = 1.2f;
            Stats.Range = 120f;
            
            attackType = AttackType.Horizontal;
            Stats.AttackDuration = 0.45f;
        }

        public override void Update(GameTime gameTime, Vector2 playerPos, Vector2 playerHitbox)
        {
            base.Update(gameTime, playerPos, playerHitbox);
        }
        protected override void Swing()
        {

        }
    }
}
