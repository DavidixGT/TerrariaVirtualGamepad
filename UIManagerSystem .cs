using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using DavVirtualGamePad.UI;

namespace DavVirtualGamePad
{
    public class UIManagerSystem : ModSystem
    {
        internal UserInterface MyUserInterface;
        internal MyCustomUIState MyUIState;

        public override void Load()
        {
            if (Main.dedServ) return; // Don't load on dedicated servers

            MyUserInterface = new UserInterface();
            MyUIState = new MyCustomUIState();
            MyUIState.Activate(); // Initializes the elements
            MyUserInterface.SetState(MyUIState);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int inventoryLayerIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
            if (inventoryLayerIndex != -1)
            {
                // Insert the custom UI layer
                layers.Insert(inventoryLayerIndex, new LegacyGameInterfaceLayer(
                    "YourMod: Custom UI",
                    delegate
                    {
                        if (MyUIState != null && MyUserInterface?.CurrentState != null)
                        {
                            MyUserInterface.Update(Main._drawInterfaceGameTime);
                            MyUIState.Draw(Main.spriteBatch);
                        }
                        return true;
                    },
                    InterfaceScaleType.UI));
            }
        }
    }
}
