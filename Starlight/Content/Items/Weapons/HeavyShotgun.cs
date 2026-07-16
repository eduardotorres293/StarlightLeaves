using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SharpCompress.Compressors.ZStandard.Unsafe;
using Starlight.Source;
using Starlight.Source.Engine.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Items.Weapons
{
    public class HeavyShotgun : RangedWeapon
    {
        public HeavyShotgun(Vector2 position, Vector2 direction, ProjectileBasic projectileManager, Player player)
        : base("Sprites/shotgun", position, direction, 1f, projectileManager, player)
        {
            Stats.Damage = 15;
            Stats.Knockback = 12f;
            Stats.CriticalChance = 0.10f;
            Stats.AttackSpeed = 0.5f;
            Stats.Range = 60f;
        }
        protected override bool followPlayer => true;
        public override void Update(GameTime gameTime, Vector2 playerPos, Vector2 playerHitbox)
        {
            base.Update(gameTime, playerPos, playerHitbox);
        }
        protected override void Shoot()
        {
            //playerPos -= direction * 20f;
            Vector2 dir = new Vector2(
                MathF.Cos(rot),
                MathF.Sin(rot)
            );
            int pellets = 6;
            float spread = 1f;

            float baseAngle = MathF.Atan2(dir.Y, dir.X);

            for (int i = 0; i < pellets; i++)
            {
                float randomAngle = baseAngle + Random.Shared.NextSingle() * spread - spread / 2f;
                Vector2 pelletDir = new Vector2(
                    MathF.Cos(randomAngle),
                    MathF.Sin(randomAngle)
                );
                Vector2 spawn = GetWeaponTipPosition();
                ShootProjectile(new Arrow(
                    pos,
                    pelletDir,
                    12,
                    Stats.Damage
                ));
            }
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
