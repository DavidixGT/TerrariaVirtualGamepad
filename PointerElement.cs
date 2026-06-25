using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace DavVirtualGamePad.UI
{
    public class PointerElement : UIElement
    {
        private Asset<Texture2D> _pointerTexture;

        public PointerElement()
        {
            // Place a pointer PNG (e.g., an arrow or crosshair icon) at this path:
            // Assets/PointerTexture.png
            _pointerTexture = ModContent.Request<Texture2D>("DavVirtualGamePad/Assets/PointerTexture");
            
            // Set the pointer size (e.g., 32x32 pixels)
            Width.Set(32f, 0f);
            Height.Set(32f, 0f);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
            CalculatedStyle dimensions = GetDimensions();
            spriteBatch.Draw(_pointerTexture.Value, dimensions.ToRectangle(), Color.White);
        }
    }
}
