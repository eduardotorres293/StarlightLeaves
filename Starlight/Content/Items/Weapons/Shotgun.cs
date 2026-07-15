using Microsoft.Xna.Framework;
using Starlight.Source;
using Starlight.Source.Engine.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Items.Weapons
{
    public class Shotgun : RangedWeapon
    {
        public Shotgun(Vector2 position, Vector2 direction, ProjectileBasic projectileManager)
        : base("Items/Images/shotgun", position, direction, 1f, projectileManager)
        {
            Stats.Damage = 50;
            Stats.Knockback = 4f;
            Stats.CriticalChance = 0.10f;
            Stats.AttackSpeed = 2f;
            Stats.Range = 60f;
        }

        public override void Update(GameTime gameTime, Vector2 playerPos)
        {
            base.Update(gameTime, playerPos);
        }
        protected override void Shoot()
        {
            Vector2 dir = new Vector2(
                MathF.Cos(rot),
                MathF.Sin(rot)
            );
            Vector2 spawn = pos + dir * 40f;
            ShootProjectile(new Arrow(
                pos,
                dir,
                12,
                Stats.Damage
            ));
        }
    }
}
