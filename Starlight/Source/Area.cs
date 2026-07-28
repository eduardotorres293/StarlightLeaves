using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Starlight.Content.Characters.Mobs;
using Starlight.Content.Characters.NPC;
using Starlight.Source.Engine;
using Starlight.Source.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Starlight.Source.Engine.Minery;

namespace Starlight.Source
{
    public class Area
    {
        protected Player player1;
        protected List<Enemy> enemies = new();
        protected List<NoPlayableCharacter> npcs = new();
        protected List<Rock> rocks = new();

        protected ProjectileBasic projectileBasic = new ProjectileBasic();
        private Camera camera;

        protected TileMap map;
        protected ContentManager content;
        public Area(Player player, Camera camera, ProjectileBasic projectileBasic, ContentManager content)
        {
            this.player1 = player;
            this.camera = camera;
            this.projectileBasic = projectileBasic;
            this.content = content;
            //this.camera = camera;
            //player1 = new Player("Sprites/player", new Vector2(300, 300), new Vector2(64, 64), camera, projectileBasic);
    //        enemies.Add(new Bandit(player1, new Vector2(800, 800), new Vector2(64, 64), projectileBasic));
    //        enemies.Add(new Bandit(player1, new Vector2(700, 800), new Vector2(64, 64), projectileBasic));
    //        enemies.Add(new Bandit(player1, new Vector2(600, 800), new Vector2(64, 64), projectileBasic));
    //        enemies.Add(new Monster1(player1, new Vector2(600, 800), new Vector2(64, 64), projectileBasic));
    //        enemies.Add(
    //new Archer(
    //    player1,
    //    new Vector2(500, 500),
    //    new Vector2(64, 64),
    //    projectileBasic
//    )
//);

            //player1.inventory.SetEnemies(enemies);
        }

        public void Update(GameTime gameTime)
        {
            player1.Update(gameTime);
            foreach (Enemy enemy in enemies)
                enemy.Update(gameTime);
            foreach (NoPlayableCharacter character in npcs) 
                character.Update(gameTime);

            projectileBasic.Update(
                gameTime,
                camera.visibleArea
            );

            CheckProjectileCollisions();
            enemies.RemoveAll(Enemy => !Enemy.isAlive);
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            player1.Draw();
            foreach (Enemy enemy in enemies)
                enemy.Draw();
            foreach (NoPlayableCharacter character in npcs)
                character.Draw();
            foreach (Rock rock in rocks)
                rock.Draw();

            projectileBasic.Draw();
        }
        private void CheckProjectileCollisions()
        {
            foreach (Projectiles projectile in projectileBasic.Projectiles)
            {
                if (projectile.Owner == Projectiles.ProjectileOwner.Player)
                {
                    foreach (Enemy enemy in enemies)
                    {
                        if (projectile.Hitbox.Intersects(enemy.Hitbox))
                        {
                            System.Diagnostics.Debug.WriteLine("Enemigo golpeado");

                            enemy.TakeDamage(projectile.Damage);

                            projectile.isThere = false;
                            break;
                        }
                    }
                }

                else if (projectile.Owner == Projectiles.ProjectileOwner.Enemy)
                {
                    if (projectile.Hitbox.Intersects(player1.Hitbox))
                    {
                        player1.TakeDamage(projectile.Damage);

                        projectile.isThere = false;
                    }
                }
            }
        }
    }
}
