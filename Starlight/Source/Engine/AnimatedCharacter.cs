using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Starlight.Content.Characters;
using Starlight.Source.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Source.Engine
{
    public abstract class AnimatedCharacter : Character
    {
        protected static readonly Facing[] RowOrder =
        {
            Facing.Down,
            Facing.Right,
            Facing.Left,
            Facing.Up
        };

        protected AnimationPlayer animationPlayer = new();

        protected Dictionary<(CharacterState, Facing), Animation> animations
            = new();

        protected CharacterState State;

        protected Facing facing = Facing.Down;

        protected TextureAtlas atlas;

        protected int frameWidth;
        protected int frameHeight;

        protected AnimatedCharacter(
            string path,
            Vector2 position,
            Vector2 dimension,
            int frameWidth,
            int frameHeight)
            : base(path, position, dimension)
        {

            this.frameWidth = frameWidth;
            this.frameHeight = frameHeight;


            atlas = new TextureAtlas(
                CharBasic.content.Load<Texture2D>(path)
            );
        }

        protected Animation CreateAnimation(int row, int startColumn, int count, float frameTime, bool loop = true)
        {
            TextureRegion[] frames =
                new TextureRegion[count];

            for (int i = 0; i < count; i++)
            {
                frames[i] = atlas.GetRegion(
                    startColumn + i,
                    row,
                    frameWidth,
                    frameHeight);
            }

            return new Animation(
                frames,
                frameTime,
                loop);
        }

        protected void PlayAnimation()
        {
            if (animations.TryGetValue(
                (State, facing),
                out Animation anim))
            {
                animationPlayer.Play(anim);
            }
        }

        public override void Draw()
        {

            if (animationPlayer.CurrentFrame == null)
                return;


            TextureRegion frame =
                animationPlayer.CurrentFrame;


            Rectangle destination =
                new Rectangle(
                    (int)(pos.X - dim.X / 2),
                    (int)(pos.Y - dim.Y / 2),
                    (int)dim.X,
                    (int)dim.Y);


            CharBasic.spriteBatch.Draw(
                frame.Texture,
                destination,
                frame.sourceRect,
                Color.White);

            if (damageFlashTimer > 0)
            {
                CharBasic.spriteBatch.Draw(
                    frame.Texture,
                    destination,
                    frame.sourceRect,
                    Color.Red * 0.6f);
            }

            base.Draw();
        }
        protected void ChangeState(CharacterState newState)
        {
            if (State == newState)
                return;

            State = newState;
            PlayAnimation();
        }
        protected void RegisterAnimationSet(CharacterState state, Dictionary<Facing, Animation> set)
        {
            foreach (var kvp in set)
                animations[(state, kvp.Key)] = kvp.Value;
        }
        protected void SetStateFrameTime(CharacterState state, float frameTime)
        {
            foreach (Facing f in RowOrder)
            {
                if (animations.TryGetValue((state, f), out Animation anim))
                    anim.FrameTime = frameTime;
            }
        }
        protected Dictionary<Facing, Animation> CreateAndRegisterAnimationSet(CharacterState state, int startColumn, int count, float frameTime, bool loop = true)
        {
            var set = new Dictionary<Facing, Animation>();

            for (int row = 0; row < RowOrder.Length; row++)
            {
                Facing facing = RowOrder[row];
                Animation anim = CreateAnimation(row, startColumn, count, frameTime, loop);

                animations[(state, facing)] = anim;
                set[facing] = anim;
            }

            return set;
        }
    }
}
