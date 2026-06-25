using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace DavVirtualGamePad.UI
{
    public class MyCustomElement : UIElement
    {
        private Asset<Texture2D> _myTexture;

        public MyCustomElement()
        {
            // Make sure you place a PNG image at this exact path inside your mod folder: 
            // Assets/MyButtonTexture.png
            _myTexture = ModContent.Request<Texture2D>("DavVirtualGamePad/Assets/MyButtonTexture");
            
            // Set dimensions for your gamepad element
            Width.Set(396f, 0f);
            Height.Set(396f, 0f);
        }

        // FIX: Changed from DrawSpriteBatch to DrawSelf
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch); // Keeps fallback vanilla behavior intact

            // Pull layout parameters computed by tModLoader
            CalculatedStyle dimensions = GetDimensions();
            
            // Render the asset tracking with user UI scale configurations
            spriteBatch.Draw(_myTexture.Value, new Vector2(dimensions.X, dimensions.Y), Color.White);
        }
    }
}
