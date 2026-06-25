using Microsoft.Xna.Framework;
using Terraria;
using Terraria.UI;

namespace DavVirtualGamePad.UI
{
    public class MyCustomUIState : UIState
    {
        public VirtualPad GamepadButtonElement;
        public PointerElement CustomPointer;
        
        private bool _showPointer = false;

        public override void OnInitialize()
        {
            GamepadButtonElement = new VirtualPad();
            GamepadButtonElement.Width.Set(100f, 0f);
            GamepadButtonElement.Height.Set(100f, 0f);
            GamepadButtonElement.HAlign = 1f; 
            GamepadButtonElement.VAlign = 1f; 
            GamepadButtonElement.Left.Set(-600f, 0f); 
            GamepadButtonElement.Top.Set(-400f, 0f);
            Append(GamepadButtonElement); 

            CustomPointer = new PointerElement();
            CustomPointer.Left.Set(-9999f, 0f); 
            CustomPointer.Top.Set(-9999f, 0f);
            Append(CustomPointer);

            GamepadButtonElement.OnGamepadPressed += HandleGamepadPressed;
            GamepadButtonElement.OnGamepadReleased += HandleGamepadReleased;
        }

        private void HandleGamepadPressed()
        {
            _showPointer = true;
        }

        private void HandleGamepadReleased()
        {
            _showPointer = false;
            CustomPointer.Left.Set(-9999f, 0f);
            CustomPointer.Top.Set(-9999f, 0f);
            CustomPointer.Recalculate();
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (!_showPointer) return;

            // 1. Get the screen space layout properties of the main joystick background
            CalculatedStyle padDimensions = GamepadButtonElement.GetDimensions();

            // 2. Locate the absolute center pixel coordinate of your Virtual Pad
            float padCenterX = padDimensions.X + (padDimensions.Width / 2f);
            float padCenterY = padDimensions.Y + (padDimensions.Height / 2f);

            // 3. TRAVEL DISTANCE: Define how many pixels out the knob should float from the center
            // Since your pad is 100x100, 35 pixels keeps the pointer perfectly inside the rim.
            float travelDistance = 35f;

            // 4. MULTIPLY BY THE DIRECTION VECTOR: 
            // If AimDirection is tracking an active drag outside the dead-zone...
            if (VirtualPad.IsBeingHeld)
            {
                // Push the pointer out along the calculated angle multipliers
                float knobX = padCenterX + (VirtualPad.AimDirection.X * travelDistance);
                float knobY = padCenterY + (VirtualPad.AimDirection.Y * travelDistance);

                // Apply screen positions (assuming a 32x32 pixel pointer sprite, subtract 16 to center it)
                CustomPointer.Left.Set(knobX - 16f, 0f);
                CustomPointer.Top.Set(knobY - 16f, 0f);
            }
            else
            {
                // If clicking inside the dead zone, drop the knob perfectly dead-center on the pad
                CustomPointer.Left.Set(padCenterX - 16f, 0f);
                CustomPointer.Top.Set(padCenterY - 16f, 0f);
            }

            // 5. Force UI scale layout configurations to apply
            CustomPointer.Recalculate();
        }
    }
}
