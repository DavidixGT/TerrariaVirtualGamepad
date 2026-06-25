using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input; 
using ReLogic.Content;
using Terraria;
using Terraria.Chat;
using Terraria.Localization;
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

        // The data bridge variables read by GamepadPlayer.cs
        public static bool IsBeingHeld = false;
        public static Vector2 AimDirection = Vector2.Zero;

        public VirtualPad()
        {
            _myTexture = ModContent.Request<Texture2D>("DavVirtualGamePad/Assets/MyButtonTexture");
            Width.Set(200f, 0f);
            Height.Set(200f, 0f);
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            base.LeftMouseDown(evt);
            
            if (!IsPressed)
            {
                IsPressed = true;
                Main.blockMouse = true; 
                Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.MenuTick);
                OnGamepadPressed?.Invoke();
            }
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            MouseState rawMouseState = Mouse.GetState();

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

            // Blocks background block placements and tile breaking behind the UI panel canvas
            Main.blockMouse = true;

            CalculatedStyle dimensions = GetDimensions();
            
            float relativeX = Main.mouseX - dimensions.X - (dimensions.Width / 2f);
            float relativeY = Main.mouseY - dimensions.Y - (dimensions.Height / 2f);

            float distance = (float)Math.Sqrt(relativeX * relativeX + relativeY * relativeY);

            // Inside the dead zone, treat it as not being held down
            if (distance < 15f)
            {
                IsBeingHeld = false;
                return;
            }

            // UPDATED CORE LOGIC: Pass data smoothly to GamepadPlayer.cs
            IsBeingHeld = true;
            AimDirection = new Vector2(relativeX / distance, relativeY / distance);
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
