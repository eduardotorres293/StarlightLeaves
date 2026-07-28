using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RenderingLibrary.Graphics;
using Starlight.Content.Characters.Mobs;
using Starlight.Content.Characters.NPC;
using Starlight.Source.Engine;
using Starlight.Source.Engine.Minery;
using System; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Map.Scenes.Areas
{

    public class StartArea : Area
    {
        public StartArea(Player player, Camera camera, ProjectileBasic projectileBasic, ContentManager content) : base(player, camera, projectileBasic, content)
        {
//            enemies.Add(new Bandit(player1, new Vector2(800, 800), new Vector2(64, 64), projectileBasic));
//            enemies.Add(new Bandit(player1, new Vector2(700, 800), new Vector2(64, 64), projectileBasic));
//            enemies.Add(new Bandit(player1, new Vector2(600, 800), new Vector2(64, 64), projectileBasic));
//            enemies.Add(new Monster1(player1, new Vector2(600, 800), new Vector2(64, 64), projectileBasic));
//            enemies.Add(
//    new Archer(
//        player1,
//        new Vector2(500, 500),
//        new Vector2(64, 64),
//        projectileBasic
//    )
//);
            npcs.Add(new LicJimenez(player1, new Vector2(500, 500), new Vector2(64, 64)));
            rocks.Add(new Rock(new Vector2(0, 64), new Vector2(64, 64)));
            map = TileMap.FromFile(content, "maps/startArea.xml");

            map.Scale = new Vector2(4, 4);

            player1.inventory.SetEnemies(enemies);
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            map.Draw(spriteBatch);

            base.Draw(spriteBatch);
        }

    }
}
