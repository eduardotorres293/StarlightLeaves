using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Map.Scenes
{
    public class SceneManager
    {
        private Scene currentScene;

        public void ChangeScene(Scene newScene)
        {
            currentScene?.Dispose();
            currentScene = newScene;
            currentScene.Initialize();
        }
        public void Update(GameTime gameTime)
        {
            currentScene?.Update(gameTime);
        }

        public void Draw(GameTime gameTime)
        {
            currentScene?.Draw(gameTime);
        }
    }
}
