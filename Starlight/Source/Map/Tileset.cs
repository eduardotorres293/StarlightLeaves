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
    public class Tileset
    {
        private readonly TextureRegion[] tiles;
        public int TileWidth { get; }
        public int TileHeight { get; }
        public int Columns { get; }
        public int Rows { get; }
        public int Count { get; }

        public Tileset(TextureRegion texture, int tileWidth, int tileHeight)
        {
            TileWidth = tileWidth;
            TileHeight = tileHeight;
            Columns = texture.Width / tileWidth;
            Rows = texture.Height / tileHeight;
            Count = Columns * Rows;
            tiles = new TextureRegion[Count];
            for (int y = 0; y < Rows; y++)
            {
                for (int x = 0; x < Columns; x++)
                {
                    int index = y * Columns + x;
                    Rectangle sourceRect = new Rectangle(x * tileWidth, y * tileHeight, tileWidth, tileHeight);
                    tiles[index] = new TextureRegion(texture, sourceRect);
                }
            }
        }
    }
}
