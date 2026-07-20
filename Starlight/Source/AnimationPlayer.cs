using Microsoft.Xna.Framework;
using Starlight.Source.Engine;
using Starlight.Source.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source
{
    public class AnimationPlayer
    {
        private Animation animation;

        private float timer;

        private int frame;

        public bool IsFinished { get; private set; }
        public TextureRegion CurrentFrame
        {
            get
            {
                if (animation == null)
                    return null;

                return animation.Frames[frame];
            }
        }

        public void Play(Animation anim)
        {
            if (animation == anim)
                return;

            animation = anim;
            timer = 0;
            frame = 0;
            IsFinished = false;
        }

        public void Update(GameTime gameTime)
        {
            if (animation == null || IsFinished)
                return;

            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timer >= animation.FrameTime)
            {
                timer -= animation.FrameTime;

                frame++;

                if (frame >= animation.Frames.Length)
                {
                    if (animation.Loop)
                    {
                        frame = 0;
                    }
                    else
                    {
                        frame = animation.Frames.Length - 1;
                        IsFinished = true;
                    }
                }
            }
        }
    }
}
