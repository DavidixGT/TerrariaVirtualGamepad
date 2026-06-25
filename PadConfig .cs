using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace DavVirtualGamePad
{
    public class PadConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        // FIX: Removed the raw string spaces from Header to satisfy the tModLoader translation engine rules.
        [Header("$Mods.DavVirtualGamePad.Configs.PadConfig.Headers.GamepadSettings")]

        [Label("Pad Horizontal Offset (Left)")]
        [Tooltip("Distance in pixels from the right anchor edge of your screen.")]
        [Range(-2000f, 0f)]
        [Increment(1f)] 
        [Slider]        
        [DefaultValue(-700f)]
        public float PadLeftOffset;

        [Label("Pad Vertical Offset (Top)")]
        [Tooltip("Distance in pixels from the bottom anchor edge of your screen.")]
        [Range(-2000f, 0f)]
        [Increment(1f)]
        [Slider]
        [DefaultValue(-400f)]
        public float PadTopOffset;
    }
}
