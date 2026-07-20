using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Starlight.Source;
using Starlight.Source.Engine;
using Starlight.Source.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight.Content.Characters.Mobs
{
    public class Bandit : Enemy
    {
        public Bandit(Player player, Vector2 position, Vector2 dimension, ProjectileBasic projectileManager) : base("Items/Images/Bandit", position, dimension, player, projectileManager)
        {
            combatStyle = CombatStyle.Melee;
            attacks.Add(AttackType.Melee);

            speed = 100f;
            health = 1000;

            meleeDamage = 25;
            projectileDamage = 10;

            meleeRange = 32f;
            projectileRange = 800f;

            meleeCooldown = 0.1f;
            projectileCooldown = 2f;

            // Agregar el atlas de texturas para las animaciones del enemigo, en cada enemigo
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
