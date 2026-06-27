using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input; 
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace DavVirtualGamePad.UI
{
    public class VirtualPad : UIElement
    {
        private Asset<Texture2D> _myTexture;
        public bool IsPressed { get; private set; } = false;

        public event Action OnGamepadPressed;
        public event Action OnGamepadReleased;

        public static bool IsBeingHeld = false;
        public static Vector2 AimDirection = Vector2.Zero;
        public static Vector2 ThumbstickOffset = Vector2.Zero;

        public VirtualPad()
        {
            _myTexture = ModContent.Request<Texture2D>("DavVirtualGamePad/Assets/MyButtonTexture");
            Width.Set(200f, 0f);
            Height.Set(200f, 0f);
        }

        // REMOVED LeftMouseDown COMPLETELY TO FIX THE TIMING BUG!

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            MouseState rawMouseState = Mouse.GetState();

            // 1. GET CURRENT BOUNDS ON SCREEN
            CalculatedStyle dimensions = GetDimensions();
            bool isMouseOverPad = Main.mouseX >= dimensions.X && 
                                  Main.mouseX <= dimensions.X + dimensions.Width && 
                                  Main.mouseY >= dimensions.Y && 
                                  Main.mouseY <= dimensions.Y + dimensions.Height;

            // 2. HARDWARE TRIGGER: Catch the click instantly on frame 1 if it's over the pad
            if (!IsPressed && isMouseOverPad && rawMouseState.LeftButton == ButtonState.Pressed)
            {
                IsPressed = true;
                Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.MenuTick);
                OnGamepadPressed?.Invoke();
            }

            // 3. BULLETPROOF HARDWARE RELEASE KILL-SWITCH
            if (IsPressed && rawMouseState.LeftButton != ButtonState.Pressed)
            {
                IsPressed = false;
                IsBeingHeld = false; 
                OnGamepadReleased?.Invoke();
                return; 
            }

            if (!IsPressed)
            {
                IsBeingHeld = false; 
                return;
            }

            Main.blockMouse = true;

            // 4. CALCULATE ANALOG DIRECTIONS BEFORE ENGINES SINK THE DATA
            float relativeX = Main.mouseX - dimensions.X - (dimensions.Width / 2f);
            float relativeY = Main.mouseY - dimensions.Y - (dimensions.Height / 2f);

            float distance = (float)Math.Sqrt(relativeX * relativeX + relativeY * relativeY);

            if (distance < 15f)
            {
                IsBeingHeld = false;
                ThumbstickOffset = Vector2.Zero;
                return;
            }

            IsBeingHeld = true;
            AimDirection = new Vector2(relativeX / distance, relativeY / distance);

            float maxRadius = dimensions.Width / 2f; 
            float currentClamp = Math.Min(distance, maxRadius);
            
            ThumbstickOffset = AimDirection * currentClamp;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
            CalculatedStyle dimensions = GetDimensions();
            Rectangle targetRectangle = dimensions.ToRectangle();
            Color buttonColor = IsPressed ? Color.Gray : Color.White;
            spriteBatch.Draw(_myTexture.Value, targetRectangle, buttonColor);
        }
    }
}
