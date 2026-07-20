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
    public class Archer : Enemy
    {
        public Archer(Player player, Vector2 position, Vector2 dimension, ProjectileBasic projectileManager) : base("Items/Images/Bandit", position, dimension, player, projectileManager)
        {
            combatStyle = CombatStyle.Ranged;
            attacks.Add(AttackType.Projectile);

            canFlee = true;

            speed = 180f;
            health = 1000;

            projectileDamage = 10;
            projectileRange = 800f;
            projectileCooldown = 2f;

            projectileSprite = "Sprites/arrow";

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
