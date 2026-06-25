using Terraria.UI;

namespace DavVirtualGamePad.UI
{
    public class MyCustomUIState : UIState
    {
        public override void OnInitialize()
        {
            MyCustomElement customElement = new MyCustomElement();
            // Position the element (e.g., center screen or specific offsets)
            customElement.Left.Set(200f, 0f);
            customElement.Top.Set(200f, 0f);

            Append(customElement); // Add it to the UI canvas
        }
    }
}
