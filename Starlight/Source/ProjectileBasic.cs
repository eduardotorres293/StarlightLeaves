using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Source.Engine;

namespace Starlight.Source
{
    public class ProjectileBasic
    {
        public List<Projectiles> Projectiles = new();
        public void Add(Projectiles projectile)
        {
            Projectiles.Add(projectile);
        }

        public void Update(GameTime gameTime, Rectangle visibleArea)
        {
            foreach (var projectile in Projectiles)
            {
                projectile.Update(gameTime,visibleArea);
            }

            Projectiles.RemoveAll(p => !p.isThere);
        }

        public void Draw()
        {
            foreach (var projectile in Projectiles)
            {
                projectile.Draw();
            }
        }
    }
}
