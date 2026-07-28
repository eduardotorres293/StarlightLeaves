using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RenderingLibrary.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Starlight.Source.Engine.WorldObjects;

namespace Starlight.Source.Engine.Minery
{
    public class Rock : WorldObject
    {
        private Texture2D texture;

        public Rock(Vector2 position, Vector2 dimension)
            : base(position, dimension)
        {
            texture = CharBasic.content.Load<Texture2D>("Sprites/rock");

            health = 30;
        }

        public override void Update()
        {

        }

        public override void Draw()
        {
            if (IsDestroyed)
                return;

            CharBasic.spriteBatch.Draw(
                texture,
                new Rectangle(
                    (int)(pos.X - dim.X / 2),
                    (int)(pos.Y - dim.Y / 2),
                    (int)dim.X,
                    (int)dim.Y),
                Color.White);
        }

        protected override void Destroy()
        {
            base.Destroy();

            // Soltar piedra
            // Reproducir sonido
            // Crear partículas
        }
    }
}
