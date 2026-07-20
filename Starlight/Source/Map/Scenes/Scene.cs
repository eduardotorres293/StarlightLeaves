using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

namespace Starlight.Source.Map.Scenes
{
    public abstract class Scene : IDisposable
    {
        protected SceneManager SceneManager { get; }
        protected ContentManager Content { get; }
        public bool IsDisposed { get; private set; }

        public Scene(SceneManager sceneManager, ContentManager content)
        {
            SceneManager = sceneManager;
            Content = content;
        }
        ~Scene() => Dispose(false);
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        public virtual void Initialize()
        {
            LoadContent();
        }
        public virtual void LoadContent() { }
        public virtual void UnloadContent()
        {
            //Content.Unload();
        }
        public virtual void Update(GameTime gameTime) { }
        public virtual void Draw(GameTime gameTime) { }

        protected virtual void Dispose(bool disposing)
        {
            if (IsDisposed)
            {
                return;
            }

            //if (disposing)
            //{
            //    UnloadContent();
            //    Content.Dispose();
            //}
            IsDisposed = true;
        }
    }
}
