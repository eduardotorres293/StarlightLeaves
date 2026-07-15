using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starlight.Source.Engine
{
    public class Hitbox
    {
        public Rectangle Box;
        public float LifeTime;
        public float MaxLifeTime;

        public bool Expired => LifeTime <= 0f;

        public float Alpha => LifeTime / MaxLifeTime;

        public Hitbox(Rectangle box, float lifeTime)
        {
            Box = box;
            LifeTime = lifeTime;
            MaxLifeTime = lifeTime;
        }

        public void Update(float deltaTime)
        {
            LifeTime -= deltaTime;
        }
    }
}
