using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Starlight.Source.Engine.Minery
{
    public class RockBasic
    {
        public List<Rock> Rocks { get; set; }

        public void Add(Rock rock)
        {
            Rocks.Add(rock);
        }
    }
}
