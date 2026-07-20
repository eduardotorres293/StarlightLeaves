using Microsoft.Xna.Framework;
using Starlight.Content.Characters.Mobs;
using Starlight.Source.Engine;
using RenderingLibrary.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Map.Scenes.Areas
{
    public class StartArea : Area
    {
        public StartArea(Player player, Camera camera, ProjectileBasic projectileBasic) : base(player, camera, projectileBasic)
        {
            enemies.Add(new Bandit(player1, new Vector2(800, 800), new Vector2(64, 64), projectileBasic));
            enemies.Add(new Bandit(player1, new Vector2(700, 800), new Vector2(64, 64), projectileBasic));
            enemies.Add(new Bandit(player1, new Vector2(600, 800), new Vector2(64, 64), projectileBasic));
            enemies.Add(new Monster1(player1, new Vector2(600, 800), new Vector2(64, 64), projectileBasic));
            enemies.Add(
    new Archer(
        player1,
        new Vector2(500, 500),
        new Vector2(64, 64),
        projectileBasic
    )
);
            player1.inventory.SetEnemies(enemies);
        }
    }
}
