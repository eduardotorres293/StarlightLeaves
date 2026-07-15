using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters
{
    public class PlayerStats
    {
        public int health { get; protected set; }
        public int strenght { get; protected set; }
        public int dexterity { get; protected set; }
        public int constitution { get; protected set; }
        public int energy { get; protected set; }

    }
}
