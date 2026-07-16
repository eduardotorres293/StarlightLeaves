using Starlight.Source.Engine.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Source;

namespace Starlight.Content.Items.Weapons
{
    public class Bow : RangedWeapon
    {
        public Bow(Vector2 position, Vector2 direction, ProjectileBasic projectileManager, Player player)
        : base("Items/Images/bow1", position, direction, 2f, projectileManager, player)
        {
            Stats.Damage = 50;
            Stats.Knockback = 4f;
            Stats.CriticalChance = 0.10f;
            Stats.AttackSpeed = 2f;
            Stats.Range = 60f;
        }
        protected override bool followPlayer => true;
        public override void Update(GameTime gameTime, Vector2 playerPos, Vector2 playerHitbox)
        {
            base.Update(gameTime, playerPos, playerHitbox);
        }
        protected override void Shoot()
        {
            Vector2 dir = new Vector2(
                MathF.Cos(rot),
                MathF.Sin(rot)
            );
            Vector2 spawn = GetWeaponTipPosition() + dir * 40f;
            ShootProjectile(new Arrow(
                pos,
                dir,
                12,
                Stats.Damage
            ));
        }

        //** Añadir todo esto a cada arma a distancia
        protected override Vector2 GetDrawOrigin()
        {
            return new Vector2(
                texture.Width / 2f,
                texture.Height / 2f
            );
        }

        protected override Vector2 GetWeaponOrigin()
        {
            return playerPos;
        }
    }
}
