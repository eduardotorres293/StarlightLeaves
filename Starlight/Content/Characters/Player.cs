using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Starlight.Content.Characters;
using Starlight.Content.Items.Weapons;
using Starlight.Source;
using Starlight.Source.Engine;
using Starlight.Source.Engine.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight
{
    public class Player : Character
    {
        private WeaponBasic inventory = new WeaponBasic();
        private ProjectileBasic projectileBasic;
        private Weapon currentWeapon;
        private Camera camera;

        // Variable para almacenar el estado anterior del teclado
        private KeyboardState prevKeyboardState;
        private MouseState prevMouseState;

        // Ultima direccion en donde se estaba mirando
        private Vector2 facingDirection = Vector2.UnitY;

        public bool isAlive { get; protected set; } = true;

        private bool isDodging = false;
        private bool isQuickStepping = false;
        private Vector2 dashDirection;
        private float dashTimer = 0f;
        private float dodgeTimer = 0f;
        private float quickStepTimer = 0f;

        const float walkSpeed = 200f;
        const float runSpeed = 300f;
        const float dodgeSpeed = 1400f;
        const float quickStepSpeed = 2500f;
        const float dodgeDuration = 0.45f;
        const float quickStepDuration = 0.08f;

        private bool canQuickStep = true;
        private float quickStepCooldown = 0.35f;
        private float currQuickStepCooldown = 0f;

        private bool canDodge = true;
        private float dodgeCooldown = 2f;
        private float currDodgeCooldown = 0f;

        private float invulnerabilityTimer = 0f;
        public bool IsInvulnerable => invulnerabilityTimer > 0;
        public Player(string path, Vector2 position, Vector2 dimension, Camera camera, ProjectileBasic projectileBasic) : base(path, position, dimension)
        {
            this.camera = camera;
            this.projectileBasic = projectileBasic;

            health = 100;
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (invulnerabilityTimer > 0)
            {
                invulnerabilityTimer -= deltaTime;
            }

            if (!canDodge)
            {
                currDodgeCooldown -= deltaTime;

                if (currDodgeCooldown <= 0)
                    canDodge = true;
            }

            if (!canQuickStep)
            {
                currQuickStepCooldown -= deltaTime;

                if (currQuickStepCooldown <= 0)
                    canQuickStep = true;
            }
            // Constructor del KeyboardState
            KeyboardState keyboardState = Keyboard.GetState();
            MouseState mouseState = Mouse.GetState();

            Vector2 direction = Vector2.Zero;
            if (keyboardState.IsKeyDown(Keys.W))
            {
                direction.Y--; //up
            }
            if (keyboardState.IsKeyDown(Keys.S))
            {
                direction.Y++; //down
            }
            if (keyboardState.IsKeyDown(Keys.A)) 
            { 
                direction.X--; 
            }
            if (keyboardState.IsKeyDown(Keys.D))
            {
                direction.X++;
            }
            
            if(direction != Vector2.Zero)
            {
                direction.Normalize();
                facingDirection = direction;
            }

            // Detectar si la tecla de esquivar (LeftControl) fue presionada
            bool dodgePressed = keyboardState.IsKeyDown(Keys.LeftControl) && prevKeyboardState.IsKeyUp(Keys.LeftControl);
            bool quickStep = keyboardState.IsKeyDown(Keys.Space) && prevKeyboardState.IsKeyUp(Keys.Space);

            if (dodgePressed && !isDodging && !isQuickStepping && canDodge)
            {
                isDodging = true;
                dodgeTimer = dodgeDuration;
                invulnerabilityTimer = 0.20f;

                canDodge = false;
                currDodgeCooldown = dodgeCooldown;

                // Si esta quieto, esquiva hacia donde mira
                dashDirection = direction != Vector2.Zero
                    ? direction
                    : facingDirection;
            }
            else if (quickStep && !isQuickStepping && !isDodging && canQuickStep)
            {
                isQuickStepping = true;
                quickStepTimer = quickStepDuration;

                invulnerabilityTimer = 0.08f;

                canQuickStep = false;
                currQuickStepCooldown = quickStepCooldown;

                // Si esta quieto, esquiva hacia donde mira
                dashDirection = direction != Vector2.Zero
                    ? direction
                    : facingDirection;
            }

            /*
             * Esquive
             */
            if (isDodging)
            {
                float dashProgress = 1f - (dodgeTimer / dodgeDuration);

                float multiplier = MathF.Sin(MathF.PI * dashProgress);

                pos += dashDirection * dodgeSpeed * multiplier * deltaTime;

                dodgeTimer -= deltaTime;

                if (dodgeTimer <= 0)
                {
                    isDodging = false;
                }
            }
            else if (isQuickStepping)
            {
                float dashProgress = 1f - (quickStepTimer / quickStepDuration);

                float multiplier = MathF.Sin(MathF.PI * dashProgress);

                pos += dashDirection * quickStepSpeed * multiplier * deltaTime;

                quickStepTimer -= deltaTime;

                if (quickStepTimer <= 0)
                {
                    isQuickStepping = false;
                }
            }
            else
            {
                speed = keyboardState.IsKeyDown(Keys.LeftShift)
                    ? runSpeed
                    : walkSpeed;

                pos += direction * speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
            }

            
            if (!isDodging && !isQuickStepping && mouseState.LeftButton == ButtonState.Pressed && prevMouseState.LeftButton == ButtonState.Released)
            {
                Vector2 mouse = new(mouseState.X, mouseState.Y);

                Vector2 mouseWorld = Vector2.Transform(
                    mouse,
                    Matrix.Invert(camera.transform));

                Vector2 dir = mouseWorld - pos;

                if (dir != Vector2.Zero)
                    dir.Normalize();

                if (currentWeapon == null)
                {
                    currentWeapon = new Bow(
                        pos,
                        dir,
                        projectileBasic
                    );
                }
                //if (keyboardState.IsKeyDown(Keys.D1))
                //{
                //    currentWeapon = new Bow(
                //        pos,
                //        dir,
                //        projectileBasic
                //    );
                //}
                //if (keyboardState.IsKeyDown(Keys.D2))
                //{
                //    currentWeapon = new Sword(
                //        pos,
                //        dir
                //    );
                //}
                currentWeapon.SetDirection(dir);
                currentWeapon.Attack();

                //currentWeapon = new Bow(
                //    pos,
                //    dir,
                //    projectileBasic
                //);

                //projectileBasic.Add(
                //    new Projectiles(
                //        "Sprites/bullet",
                //        pos,
                //        dir,
                //        10f,
                //        currentWeapon.Stats.Damage
                //    )
                //);
            }

            prevKeyboardState = keyboardState;
            prevMouseState = mouseState;

            if (currentWeapon != null)
            {
                currentWeapon.Update(gameTime, pos);

                if (!currentWeapon.IsVisible)
                    currentWeapon = null;
            }

            UpdateDamageFlash(deltaTime);
        }

        public override void Draw()
        {
            base.Draw();

            currentWeapon?.Draw();
        }
        public override void TakeDamage(int damage)
        {
            if (IsInvulnerable)
                return;

            base.TakeDamage(damage);

            Console.WriteLine($"Player recibió {damage} daño. Vida: {health}");
        }

        protected override void Die()
        {
            isAlive = false;
            Console.WriteLine("Player murió");
        }
    }
}
