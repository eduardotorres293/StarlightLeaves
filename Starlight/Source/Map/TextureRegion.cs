using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starlight.Source.Map
{
    public class TextureRegion
    {
        public Texture2D Texture { get; }
        public Rectangle sourceRect { get; }
        public int Width => sourceRect.Width;
        public int Height => sourceRect.Height;

        public TextureRegion(Texture2D texture, int x, int y, int width, int height) 
        { 
            Texture = texture;
            sourceRect = new Rectangle(x, y, width, height);
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 position)
        {
            spriteBatch.Draw(Texture, position, sourceRect, Color.White);
        }
        public void Draw(SpriteBatch spriteBatch, Rectangle destination)
        {
            spriteBatch.Draw(Texture, destination, sourceRect, Color.White);
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, float layerDepth)
        {
            spriteBatch.Draw(
                Texture,
                position,
                sourceRect,
                color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth
            );
        }
    }
}
