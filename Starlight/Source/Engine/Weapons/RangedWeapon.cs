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
    public abstract class RangedWeapon : Weapon
    {
        protected ProjectileBasic projectileManager;
        protected RangedWeapon(string texturePath, Vector2 position, Vector2 direction, float scale, ProjectileBasic projectileManager, Player player)
        : base(texturePath, position, direction, scale, player)
        {
            this.projectileManager = projectileManager;
        }
        protected override void PerformAttack()
        {
            Shoot();
        }
        protected abstract void Shoot();

        protected void ShootProjectile(Projectiles projectile)
        {
            projectileManager.Add(projectile);
        }
    }
}
