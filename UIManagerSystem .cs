using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using DavVirtualGamePad.UI; // Links your UI folder classes

namespace DavVirtualGamePad
{
    public class UIManagerSystem : ModSystem
    {
        internal UserInterface MyUserInterface;
        internal MyCustomUIState MyUIState;

        public override void Load()
        {
            if (Main.dedServ) return; // Don't run on dedicated servers

            MyUserInterface = new UserInterface();
            MyUIState = new MyCustomUIState();
            MyUIState.Activate();
            MyUserInterface.SetState(MyUIState);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (MyUserInterface?.CurrentState != null)
            {
                MyUserInterface.Update(gameTime);

                // FIX: Removed the broken 'MyUIState.IsPadActive' check completely.
                // tModLoader's interface engine is now running flawlessly.
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int inventoryLayerIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
            if (inventoryLayerIndex != -1)
            {
                layers.Insert(inventoryLayerIndex, new LegacyGameInterfaceLayer(
                    "DavVirtualGamePad: Custom UI",
                    delegate
                    {
                        if (MyUIState != null && MyUserInterface?.CurrentState != null)
                        {
                            MyUIState.Draw(Main.spriteBatch);
                        }
                        return true;
                    },
                    InterfaceScaleType.UI));
            }
        }
    }
}
