using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RenderingLibrary.Graphics;
using Starlight.Content.Characters.Mobs;
using Starlight.Source.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Starlight.Source.Map.Scenes.Areas;

namespace Starlight.Source.Map.Scenes
{
    public class GameScene : Scene
    {
        public Player player1;

        private Area currentArea;
        private bool paused;
        private Camera camera;

        private ProjectileBasic projectileBasic = new ProjectileBasic();

        public GameScene(SceneManager sceneManager, ContentManager content) : base(sceneManager, content)
        {

        }

        public override void Initialize()
        {
            camera = new Camera();
            projectileBasic = new ProjectileBasic();
            player1 = new Player("Sprites/player", new Vector2(300, 300), new Vector2(64, 64), camera, projectileBasic);
            currentArea = new StartArea(player1, camera, projectileBasic, Content);

            base.Initialize();
        }

        public override void Update(GameTime gameTime)
        {
            camera.Follow(
                player1.pos, 
                CharBasic.graphicsDevice.Viewport.Width, 
                CharBasic.graphicsDevice.Viewport.Height
            );

            currentArea.Update(gameTime);
        }
        public override void Draw(GameTime gameTime)
        {
            CharBasic.spriteBatch.Begin(
                transformMatrix: camera.transform,
                samplerState: SamplerState.PointClamp);

            currentArea.Draw(CharBasic.spriteBatch);

            CharBasic.spriteBatch.End();
        }
    }
}
