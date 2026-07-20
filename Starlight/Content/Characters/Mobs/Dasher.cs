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
using static Starlight.Content.Characters.Mobs.Enemy;

namespace Starlight.Content.Characters.Mobs
{
    public class Dasher : Enemy
    {
        public Dasher(Player player, Vector2 position, Vector2 dimension, ProjectileBasic projectileManager) : base("Sprites/player1", position, dimension, player, projectileManager)
        {
            combatStyle = CombatStyle.Hybrid;

            dim = new Vector2(200, 200);
            hitboxSize = new Vector2(200, 200);

            attacks.Add(AttackType.Melee);
            attacks.Add(AttackType.Projectile);

            speed = 180f;
            health = 10000;

            meleeDamage = 25;
            projectileDamage = 10;

            meleeRange = 100f;

            meleeCooldown = 0.5f;

            secondaryAttackCooldown = 3f;
            projectileChance = 0.3f;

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

        protected override void ProjectileAttack()
        {
            int amount = 12;

            for (int i = 0; i < amount; i++)
            {
                float angle = MathHelper.TwoPi * i / amount;

                Vector2 direction = new Vector2(
                    MathF.Cos(angle),
                    MathF.Sin(angle)
                );

                ShootProjectile(direction);
            }
        }
        public void SpecialAbility()
        {

        }
    }
}
