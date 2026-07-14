using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source
{
    public class Area
    {
        public Player player1;

        public Area()
        {
            player1 = new Player("Sprites/player", new Vector2(300, 300), new Vector2(250, 250));
        }

        public virtual void Update()
        {
            player1.Update();
        }

        public virtual void Draw()
        {
            player1.Draw();
        }
    }
}
