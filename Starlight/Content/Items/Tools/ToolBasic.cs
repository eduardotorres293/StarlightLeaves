using Starlight.Content.Characters.Mobs;
using Starlight.Source.Engine.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Items.Tools
{
    public class ToolBasic
    {
        public List<Tool> Tools = new();
        //private List<Enemy> enemies;

        public Tool EquippedTool;

        public void Add(Tool tool)
        {
            Tools.Add(tool);

            //if (enemies != null)
            //{
            //    tool.SetEnemies(enemies);
            //}

            if (EquippedTool == null)
            {
                EquippedTool = tool;
            }
        }

        public void Equip(int index)
        {
            if (index >= 0 && index < Tools.Count)
            {
                EquippedTool = Tools[index];
            }
        }

        public void Remove(Tool tool)
        {
            Tools.Remove(tool);

            if (EquippedTool == tool)
            {
                EquippedTool = null;
            }
        }
        //public void SetEnemies(List<Enemy> enemies)
        //{
        //    this.enemies = enemies;

        //    foreach (Tool tool in Tools)
        //    {
        //        tool.SetEnemies(enemies);
        //    }
        //}
    }
}
