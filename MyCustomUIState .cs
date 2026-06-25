using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader; // Required for ModContent
using Terraria.UI;

namespace DavVirtualGamePad.UI
{
    public class MyCustomUIState : UIState
    {
        public VirtualPad GamepadButtonElement;
        public PointerElement CustomPointer;
        
        private bool _showPointer = false;
        private Vector2 _currentVisualPosition = Vector2.Zero;

        public override void OnInitialize()
        {
            // Fetch configuration tracking parameters on setup 
            var config = ModContent.GetInstance<PadConfig>();

            GamepadButtonElement = new VirtualPad();
            GamepadButtonElement.Width.Set(100f, 0f);
            GamepadButtonElement.Height.Set(100f, 0f);
            GamepadButtonElement.HAlign = 1f; 
            GamepadButtonElement.VAlign = 1f; 

            // 1. DYNAMIC INITIALIZATION: Read positions from configuration parameters
            GamepadButtonElement.Left.Set(config.PadLeftOffset, 0f); 
            GamepadButtonElement.Top.Set(config.PadTopOffset, 0f);
            Append(GamepadButtonElement); 

            CustomPointer = new PointerElement();
            CustomPointer.Left.Set(-9999f, 0f); 
            CustomPointer.Top.Set(-9999f, 0f);
            Append(CustomPointer);

            GamepadButtonElement.OnGamepadPressed += HandleGamepadPressed;
            GamepadButtonElement.OnGamepadReleased += HandleGamepadReleased;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            // 2. LIVE MENUS REFRESH: Dynamically re-align the element frame if sliders are adjusted
            var config = ModContent.GetInstance<PadConfig>();
            
            if (GamepadButtonElement.Left.Pixels != config.PadLeftOffset || 
                GamepadButtonElement.Top.Pixels != config.PadTopOffset)
            {
                GamepadButtonElement.Left.Set(config.PadLeftOffset, 0f);
                GamepadButtonElement.Top.Set(config.PadTopOffset, 0f);
                
                // Forces tModLoader to calculate the bounding changes instantly
                GamepadButtonElement.Recalculate(); 
            }

            if (!_showPointer) return;

            CalculatedStyle padDimensions = GamepadButtonElement.GetDimensions();

            float padCenterX = padDimensions.X + (padDimensions.Width / 2f);
            float padCenterY = padDimensions.Y + (padDimensions.Height / 2f);
            Vector2 padCenter = new Vector2(padCenterX, padCenterY);

            Vector2 targetPosition = padCenter + (VirtualPad.ThumbstickOffset * 0.7f);

            if (_currentVisualPosition == Vector2.Zero)
            {
                _currentVisualPosition = targetPosition;
            }

            _currentVisualPosition = Vector2.Lerp(_currentVisualPosition, targetPosition, 0.25f);

            CustomPointer.Left.Set(_currentVisualPosition.X - 16f, 0f);
            CustomPointer.Top.Set(_currentVisualPosition.Y - 16f, 0f);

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
