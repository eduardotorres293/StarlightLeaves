using Microsoft.Xna.Framework;
using Starlight.Content.Characters.Mobs;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source
{
    public class Area
    {
        public Player player1;
        private List<Enemy> enemies = new();

        private ProjectileBasic projectileBasic = new ProjectileBasic();
        private Camera camera;
        public Area(Camera camera)
        {
            this.camera = camera;
            player1 = new Player("Sprites/player", new Vector2(300, 300), new Vector2(100, 100), camera, projectileBasic);
            enemies.Add(new Bandit(player1, new Vector2(500, 500), new Vector2(100, 100)));

            player1.inventory.SetEnemies(enemies);
        }

        public void Update(GameTime gameTime)
        {
            player1.Update(gameTime);
            foreach (Enemy enemy in enemies)
                enemy.Update(gameTime);

            projectileBasic.Update(
                gameTime,
                camera.visibleArea
            );

            CheckProjectileCollisions();
            enemies.RemoveAll(Enemy => !Enemy.isAlive);
        }

        public virtual void Draw()
        {
            player1.Draw();
            foreach (Enemy enemy in enemies)
                enemy.Draw();

            projectileBasic.Draw();
        }
        private void CheckProjectileCollisions()
        {
            foreach (Projectiles projectile in projectileBasic.Projectiles)
            {
                foreach (Enemy enemy in enemies)
                {
                    if (projectile.Hitbox.Intersects(enemy.Hitbox))
                    {
                        System.Diagnostics.Debug.WriteLine("HIT");
                        enemy.TakeDamage(projectile.Damage);

                        projectile.isThere = false;
                        break;
                    }
                }
            }
        }
    }
}
