using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Starlight.Content.Characters.NPC;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Map.Scenes.Areas
{
    public class Mines : Area
    {
        public Mines(Player player, Camera camera, ProjectileBasic projectileBasic, ContentManager content) : base(player, camera, projectileBasic, content)
        {
            npcs.Add(new LicJimenez(player1, new Vector2(500, 500), new Vector2(64, 64)));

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
