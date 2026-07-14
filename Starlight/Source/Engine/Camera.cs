using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Engine
{
    public class Camera
    {
        public Matrix transform { get; private set; }

        private Vector2 pos;

        public Rectangle visibleArea { get; private set; }

        public void Follow(Vector2 player, int Width, int Height)
        {
            if (pos == Vector2.Zero)
                pos = player;

            pos = Vector2.Lerp(
                pos,
                player,
                0.1f);

            transform =
                Matrix.CreateTranslation(
                    -pos.X,
                    -pos.Y,
                    0) *
                Matrix.CreateTranslation(
                    Width / 2f,
                    Height / 2f,
                    0);

            visibleArea = new Rectangle(
                (int)(pos.X - Width / 2f),
                (int)(pos.Y - Height / 2f),
                Width,
                Height
            );
        }
    }
}
