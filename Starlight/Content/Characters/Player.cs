using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RenderingLibrary.Graphics;
using Starlight.Content.Characters;
using Starlight.Content.Equipment.Trinkets;
using Starlight.Content.Items.Weapons;
using Starlight.Source;
using Starlight.Source.Engine;
using Starlight.Source.Engine.Inventory;
using Starlight.Source.Engine.Weapons;
using Starlight.Source.Map;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Starlight
{
    public class Player : AnimatedCharacter
    {
        public WeaponBasic inventory { get; } = new WeaponBasic();
        public PlayerStats Stats { get; private set; } = new PlayerStats();
        public List<TrinketBase> Trinkets { get; } = new();
        private ProjectileBasic projectileBasic;
        private Weapon currentWeapon;
        private Camera camera;

        // Variable para almacenar el estado anterior del teclado
        private KeyboardState prevKeyboardState;
        private MouseState prevMouseState;

        // Ultima direccion en donde se estaba mirando
        //private Vector2 facingDirection = Vector2.UnitY;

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

        private int attackFrameCount;

        public Player(string path, Vector2 position, Vector2 dimension, Camera camera, ProjectileBasic projectileBasic) : base(path, position, dimension, 16, 16)
        {

            atlas = new TextureAtlas(
                    CharBasic.content.Load<Texture2D>("Sprites/player1")
                );

            var walk = CreateAndRegisterAnimationSet(CharacterState.Walk, 0, 3, 0.15f);
            RegisterAnimationSet(CharacterState.Dodge, walk);

            CreateAndRegisterAnimationSet(CharacterState.Idle, 0, 1, 0.15f);
            var attack = CreateAndRegisterAnimationSet(CharacterState.Attack, 2, 2, 0.15f, loop: false);

            // guardar solo esto si se necesita el frameCount en otro lado
            attackFrameCount = attack[Facing.Down].Frames.Length;

            this.camera = camera;
            this.projectileBasic = projectileBasic;

            hitboxSize = new Vector2(32, 64);


            health = 1000;
            Sword sword = new Sword(pos, facingDirection, this);

            inventory.Add(sword);

            currentWeapon = sword;
            Bow bow = new Bow(pos, facingDirection, projectileBasic, this);

            inventory.Add(bow);

            Hammer hammer = new Hammer(pos, facingDirection, this);
            Spear spear = new Spear(pos, facingDirection, this);
            MagicSword magicSword = new MagicSword(pos, facingDirection, this);
            Shotgun shotgun = new Shotgun(pos, facingDirection, projectileBasic, this);
            HeavyShotgun heavyShotgun = new HeavyShotgun(pos, facingDirection, projectileBasic, this);
            inventory.Add(hammer);
            inventory.Add(spear);
            inventory.Add(magicSword);
            inventory.Add(shotgun);
            inventory.Add(heavyShotgun);

            StrenghtRing strenghtRing = new StrenghtRing();
            EquipTrinket(strenghtRing);

            State = CharacterState.Idle;
            facing = Facing.Down;
            PlayAnimation();
        }

        public override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            UpdateKnockback(deltaTime);

            if (invulnerabilityTimer > 0)
            {
                invulnerabilityTimer -= deltaTime;

                if (invulnerabilityTimer < 0)
                    invulnerabilityTimer = 0;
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

                if (Math.Abs(direction.X) > Math.Abs(direction.Y))
                {
                    facing = direction.X > 0
                        ? Facing.Right
                        : Facing.Left;
                }
                else
                {
                    facing = direction.Y > 0
                        ? Facing.Down
                        : Facing.Up;
                }
            }

            bool dodgePressed = keyboardState.IsKeyDown(Keys.LeftControl) && prevKeyboardState.IsKeyUp(Keys.LeftControl);
            bool quickStep = keyboardState.IsKeyDown(Keys.Space) && prevKeyboardState.IsKeyUp(Keys.Space);

            if (dodgePressed && !isDodging && !isQuickStepping && canDodge)
            {
                isDodging = true;
                dodgeTimer = dodgeDuration;
                GiveInvulnerability(30f);

                canDodge = false;
                currDodgeCooldown = dodgeCooldown;

                dashDirection = direction != Vector2.Zero
                    ? direction
                    : facingDirection;
            }
            else if (quickStep && !isQuickStepping && !isDodging && canQuickStep)
            {
                isQuickStepping = true;
                quickStepTimer = quickStepDuration;
                GiveInvulnerability(0.08f);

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

            Vector2 mouse = new(mouseState.X, mouseState.Y);

            Vector2 mouseWorld = Vector2.Transform(
                mouse,
                Matrix.Invert(camera.transform));

            Vector2 dir = mouseWorld - pos;

            if (dir != Vector2.Zero)
            {
                dir.Normalize();
                currentWeapon.SetDirection(dir);
            }

            Keys[] weaponKeys = { Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7 };
            int[] weaponSlots = { 0, 1, 2, 3, 4, 5, 6 };

            for (int i = 0; i < weaponKeys.Length; i++)
            {
                if (keyboardState.IsKeyDown(weaponKeys[i]) && prevKeyboardState.IsKeyUp(weaponKeys[i]))
                {
                    inventory.Equip(weaponSlots[i]);
                    currentWeapon = inventory.EquippedWeapon;

                    float frameTime = currentWeapon.Stats.AttackDuration / attackFrameCount;
                    SetStateFrameTime(CharacterState.Attack, frameTime);
                }
            }

            if (!isDodging && !isQuickStepping && mouseState.LeftButton == ButtonState.Pressed && prevMouseState.LeftButton == ButtonState.Released)
            {
                currentWeapon.Attack();
            }

            prevKeyboardState = keyboardState;
            prevMouseState = mouseState;

            if (currentWeapon != null)
            {
                currentWeapon.Update(gameTime, pos, hitboxSize);
            }
            if (isDodging)
                State = CharacterState.Dodge;

            else if (currentWeapon.IsAttacking)
            {
                State = CharacterState.Attack;

                if (dir != Vector2.Zero)
                {
                    if (Math.Abs(dir.X) > Math.Abs(dir.Y))
                    {
                        facing = dir.X > 0
                            ? Facing.Right
                            : Facing.Left;
                    }
                    else
                    {
                        facing = dir.Y > 0
                            ? Facing.Down
                            : Facing.Up;
                    }
                }
            }

            else if (direction != Vector2.Zero)
                State = CharacterState.Walk;

            else
                State = CharacterState.Idle;

            UpdateDamageFlash(deltaTime);
            PlayAnimation();

            animationPlayer.Update(gameTime);
        }

        public override void Draw()
        {
            base.Draw();

            currentWeapon?.Draw();
        }
        public void EquipTrinket(TrinketBase trinket)
        {
            Trinkets.Add(trinket);
            trinket.Equip(Stats);
        }
        public override void TakeDamage(int damage)
        {
            if (IsInvulnerable)
                return;

            base.TakeDamage(damage);

            GiveInvulnerability(1.0f);
            //Console.WriteLine($"Player recibió {damage} daño. Vida: {health}");
        }
        private void GiveInvulnerability(float time)
        {
            invulnerabilityTimer = MathF.Max(invulnerabilityTimer, time);
        }
        protected override void Die()
        {
            isAlive = false;
            Console.WriteLine("Player murió");
        }
    }
}
