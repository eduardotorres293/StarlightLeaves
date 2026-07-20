using Starlight.Source.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Engine
{
    public class Animation
    {
        public TextureRegion[] Frames { get; }

        public float FrameTime { get; set; }

        public bool Loop { get; }

        public Animation(TextureRegion[] frames, float frameTime, bool loop = true)
        {
            Frames = frames;
            FrameTime = frameTime;
            Loop = loop;
        }
    }
}
