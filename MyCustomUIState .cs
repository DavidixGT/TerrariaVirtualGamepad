using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace DavVirtualGamePad.UI
{
    public class MyCustomUIState : UIState
    {
        public VirtualPad GamepadButtonElement;
        public PointerElement CustomPointer;
        
        private bool _showPointer = false;
        private Vector2 _currentVisualPosition = Vector2.Zero;

        // Keep a tracker variable to check if scale changes mid-game
        private float _lastCheckedScale = 1.0f;

        public override void OnInitialize()
        {
            var config = ModContent.GetInstance<PadConfig>();
            _lastCheckedScale = config.PadScale;

            GamepadButtonElement = new VirtualPad();
            
            // 1. DYNAMIC BASE SIZE: Scale the initial 100x100 box dimension settings
            GamepadButtonElement.Width.Set(100f * _lastCheckedScale, 0f);
            GamepadButtonElement.Height.Set(100f * _lastCheckedScale, 0f);
            GamepadButtonElement.HAlign = 1f; 
            GamepadButtonElement.VAlign = 1f; 
            GamepadButtonElement.Left.Set(config.PadLeftOffset, 0f); 
            GamepadButtonElement.Top.Set(config.PadTopOffset, 0f);
            Append(GamepadButtonElement); 

            CustomPointer = new PointerElement();
            
            // 2. DYNAMIC KNOB SIZE: Scale the initial 32x32 knob asset box settings
            CustomPointer.Width.Set(32f * _lastCheckedScale, 0f);
            CustomPointer.Height.Set(32f * _lastCheckedScale, 0f);
            CustomPointer.Left.Set(-9999f, 0f); 
            CustomPointer.Top.Set(-9999f, 0f);
            Append(CustomPointer);

            GamepadButtonElement.OnGamepadPressed += HandleGamepadPressed;
            GamepadButtonElement.OnGamepadReleased += HandleGamepadReleased;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            var config = ModContent.GetInstance<PadConfig>();
            
            // 3. LIVE POSITION AND SCALE REFRESH
            if (GamepadButtonElement.Left.Pixels != config.PadLeftOffset || 
                GamepadButtonElement.Top.Pixels != config.PadTopOffset ||
                _lastCheckedScale != config.PadScale)
            {
                _lastCheckedScale = config.PadScale; // Update our tracker cache
                
                // Instantly update the main stick canvas size and layout position boundaries
                GamepadButtonElement.Width.Set(100f * _lastCheckedScale, 0f);
                GamepadButtonElement.Height.Set(100f * _lastCheckedScale, 0f);
                GamepadButtonElement.Left.Set(config.PadLeftOffset, 0f);
                GamepadButtonElement.Top.Set(config.PadTopOffset, 0f);
                
                // Instantly update the floating pointer knob dimension scale settings
                CustomPointer.Width.Set(32f * _lastCheckedScale, 0f);
                CustomPointer.Height.Set(32f * _lastCheckedScale, 0f);

                GamepadButtonElement.Recalculate(); 
                CustomPointer.Recalculate();
            }

            if (!_showPointer) return;

            CalculatedStyle padDimensions = GamepadButtonElement.GetDimensions();

            float padCenterX = padDimensions.X + (padDimensions.Width / 2f);
            float padCenterY = padDimensions.Y + (padDimensions.Height / 2f);
            Vector2 padCenter = new Vector2(padCenterX, padCenterY);

            // 4. SCALE THE VECTOR OFFSET: 
            // We scale the visual ThumbstickOffset distance by our custom scale layout multiplier
            Vector2 targetPosition = padCenter + (VirtualPad.ThumbstickOffset * 0.7f);

            if (_currentVisualPosition == Vector2.Zero)
            {
                _currentVisualPosition = targetPosition;
            }

            _currentVisualPosition = Vector2.Lerp(_currentVisualPosition, targetPosition, 0.25f);

            // 5. CENTER BASED ON REAL SCALE: Half of a scaled pointer is (16 * _lastCheckedScale)
            float halfPointerSize = 16f * _lastCheckedScale;
            CustomPointer.Left.Set(_currentVisualPosition.X - halfPointerSize, 0f);
            CustomPointer.Top.Set(_currentVisualPosition.Y - halfPointerSize, 0f);

            CustomPointer.Recalculate();
        }

        private void HandleGamepadPressed()
        {
            _showPointer = true;
        }

        private void HandleGamepadReleased()
        {
            _showPointer = false;
            _currentVisualPosition = Vector2.Zero; 
            CustomPointer.Left.Set(-9999f, 0f);
            CustomPointer.Top.Set(-9999f, 0f);
            CustomPointer.Recalculate();
        }
    }
}
