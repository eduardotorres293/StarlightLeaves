using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Starlight.Source.Map.Scenes
{
    public class MenuScene : Scene
    {
        private const string Title = "Starlight Leaves";
        private const string Press = "Press Enter To Start";
        private const string Version = "pre - alpha v0.0.1";

        private SpriteFont font;

        private Vector2 textPos;

        private Vector2 textOrigin;

        private Vector2 startGamePos;

        private Vector2 startGameOrigin;

        private Vector2 versionPos;

        private Vector2 versionOrigin;

        public MenuScene(SceneManager sceneManager, ContentManager content)
        : base(sceneManager, content)
        {
        }

        public override void Initialize()
        {
            base.Initialize();

            Vector2 size = font.MeasureString(Title);
            textPos = new Vector2(640, 100);
            textOrigin = (size * 0.5f);

            size = font.MeasureString(Press);
            startGamePos = new Vector2(640, 620);
            startGameOrigin = size * 0.5f;

            Viewport viewport = CharBasic.spriteBatch.GraphicsDevice.Viewport;

            const int margin = 10;
            Vector2 sizeV = font.MeasureString(Version);
            versionPos = new Vector2(
    margin,
    viewport.Height - sizeV.Y - margin
);
        }
        public override void LoadContent()
        {
            font = Content.Load<SpriteFont>("fonts/Arial");
        }
        public override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Enter))
            {
                SceneManager.ChangeScene(new GameScene(SceneManager, Content));
            }
        }

        public override void Draw(GameTime gameTime)
        {
            CharBasic.spriteBatch.Begin();

            CharBasic.spriteBatch.DrawString(
                font,
                Title,
                textPos,
                Color.White);

            CharBasic.spriteBatch.DrawString(
                font,
                Press,
                startGamePos,
                Color.White);

            CharBasic.spriteBatch.DrawString(
                font,
                Version,
                versionPos,
                Color.White);

            CharBasic.spriteBatch.End();
        }
    }
}
