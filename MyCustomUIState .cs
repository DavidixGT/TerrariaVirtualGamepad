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
        private Vector2 _currentVisualPosition = Vector2.Zero; // Cleanly grouped at the top with class variables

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

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (!_showPointer) return;

            CalculatedStyle padDimensions = GamepadButtonElement.GetDimensions();

            // Locate the true pixel center point of your Virtual Pad background
            float padCenterX = padDimensions.X + (padDimensions.Width / 2f);
            float padCenterY = padDimensions.Y + (padDimensions.Height / 2f);
            Vector2 padCenter = new Vector2(padCenterX, padCenterY);

            // 1. CALCULATE TARGET DESTINATION
            // Determine exactly where the pointer wants to be based on your new dynamic offset vector.
            Vector2 targetPosition = padCenter + (VirtualPad.ThumbstickOffset * 0.7f);

            // 2. INITIALIZE VECTOR ON FIRST TAP
            if (_currentVisualPosition == Vector2.Zero)
            {
                _currentVisualPosition = targetPosition;
            }

            // 3. SMOOTH GLIDE ROUTINE (Linear Interpolation)
            _currentVisualPosition = Vector2.Lerp(_currentVisualPosition, targetPosition, 0.25f);

            // 4. APPLY RENDER LAYOUT OFFSETS (Assumes 32x32 pointer asset size)
            CustomPointer.Left.Set(_currentVisualPosition.X - 16f, 0f);
            CustomPointer.Top.Set(_currentVisualPosition.Y - 16f, 0f);

            CustomPointer.Recalculate();
        }

        private void HandleGamepadReleased()
        {
            _showPointer = false;
            _currentVisualPosition = Vector2.Zero; // Reset smooth tracker state
            CustomPointer.Left.Set(-9999f, 0f);
            CustomPointer.Top.Set(-9999f, 0f);
            CustomPointer.Recalculate();
        }
    }
}
