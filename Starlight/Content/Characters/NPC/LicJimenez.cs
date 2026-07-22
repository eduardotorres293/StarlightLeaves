using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Starlight.Source.Engine;
using Starlight.Source.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters.NPC
{
    public class LicJimenez : NoPlayableCharacter
    {
        public LicJimenez(Player player, Vector2 position, Vector2 dimension) : base("Sprites/Player1", position, dimension, player)
        {
            speed = 100f;

            State = CharacterState.Idle;

            atlas = new TextureAtlas(
                    CharBasic.content.Load<Texture2D>("Sprites/player1")
                );

            var walk = CreateAndRegisterAnimationSet(CharacterState.Walk, 0, 3, 0.15f);
            RegisterAnimationSet(CharacterState.Dodge, walk);

            CreateAndRegisterAnimationSet(CharacterState.Idle, 0, 1, 0.15f);
            CreateAndRegisterAnimationSet(CharacterState.Attack, 2, 2, 0.15f, loop: false);
        } 
    }
}
