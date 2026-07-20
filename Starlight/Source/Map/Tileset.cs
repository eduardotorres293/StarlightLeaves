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

            for (int i = 0; i < Count; i++)
            {
                int x = i % Columns * tileWidth;
                int y = i / Columns * tileHeight;
                tiles[i] = new TextureRegion(texture.Texture, texture.sourceRect.X + x, texture.sourceRect.Y + y, tileWidth, tileHeight);
            }
        }
        public TextureRegion GetTile(int index) => tiles[index];
        public TextureRegion GetTile(int column, int row)
        {
            int index = row * Columns + column;
            return GetTile(index);
        }
    }
}
