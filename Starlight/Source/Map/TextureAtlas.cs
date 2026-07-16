using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Starlight.Source.Map
{
    public class TextureAtlas
    {
        private Dictionary<string, TextureRegion> regions;
        public Texture2D Texture { get; set; }

        public TextureAtlas()
        {
            regions = new Dictionary<string, TextureRegion>();
        }
        public TextureAtlas(Texture2D texture)
        {
            Texture = texture;
            regions = new Dictionary<string, TextureRegion>();
        }
        public TextureRegion this[string name]
        {
            get => regions[name];
        }
        // atlas["Grass"].Draw(spriteBatch, position);
        public void AddRegion(string name, int x, int y, int width, int height)
        {
            TextureRegion region = new TextureRegion(Texture, x, y, width, height);
            regions.Add(name, region);
        }
        public TextureRegion GetRegion(int column, int row, int width, int height)
        {
            return new TextureRegion(
                Texture,
                column * width,
                row * height,
                width,
                height);
        }
        public TextureRegion GetRegion(string name)
        {
            return regions[name];
        }
        public bool RemoveRegion(string name)
        {
            return regions.Remove(name);
        }
        public void Clear()
        {
            regions.Clear();
        }

        public static TextureAtlas FromFile(ContentManager content, string fileName)
        {
            TextureAtlas atlas = new TextureAtlas();

            string filePath = Path.Combine(content.RootDirectory, fileName);

            using (Stream stream = TitleContainer.OpenStream(filePath))
            {
                using (XmlReader reader = XmlReader.Create(stream))
                {
                    XDocument doc = XDocument.Load(reader);
                    XElement root = doc.Root;

                    string texturePath = root.Element("Texture").Value;
                    atlas.Texture = content.Load<Texture2D>(texturePath);

                    var regions = root.Element("Regions")?.Elements("Region");

                    if (regions != null)
                    {
                        foreach (var region in regions)
                        {
                            string name = region.Attribute("name")?.Value;
                            int x = int.Parse(region.Attribute("x")?.Value ?? "0");
                            int y = int.Parse(region.Attribute("y")?.Value ?? "0");
                            int width = int.Parse(region.Attribute("width")?.Value ?? "0");
                            int height = int.Parse(region.Attribute("height")?.Value ?? "0");

                            if (!string.IsNullOrEmpty(name))
                            {
                                atlas.AddRegion(name, x, y, width, height);
                            }
                        }
                    }

                    return atlas;
                }
            }
        }
    }
}
