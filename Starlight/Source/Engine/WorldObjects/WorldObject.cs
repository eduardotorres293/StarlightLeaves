using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starlight.Source.Engine.WorldObjects
{
    public abstract class WorldObject
    {
        public Vector2 pos { get; protected set; }
        public Vector2 dim { get; protected set; }
        public Vector2 hitboxSize { get; protected set; }

        public int health { get; protected set; }

        public bool IsDestroyed { get; protected set; }

        protected WorldObject(Vector2 position, Vector2 dimension)
        {
            pos = position;
            dim = dimension;
            hitboxSize = dimension;
        }

        public Rectangle Hitbox =>
            new Rectangle(
                (int)(pos.X - hitboxSize.X / 2),
                (int)(pos.Y - hitboxSize.Y / 2),
                (int)hitboxSize.X,
                (int)hitboxSize.Y
            );

        public virtual void TakeDamage(int damage)
        {
            if (IsDestroyed)
                return;

            health -= damage;

            if (health <= 0)
            {
                health = 0;
                Destroy();
            }
        }

        protected virtual void Destroy()
        {
            IsDestroyed = true;
        }

        public abstract void Update();

        public abstract void Draw();
    }
}
