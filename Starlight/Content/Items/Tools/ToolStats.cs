using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Items.Tools
{
    public class ToolStats
    {
        public enum ToolType
        {
            None,
            Pickaxe,
            Axe,
            Shovel,
            Hammer
        }

        public int Damage;
        public int Power;
        public float Range;
        public float Speed;
        public ToolType Type;
    }
}
