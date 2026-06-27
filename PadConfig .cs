using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace DavVirtualGamePad
{
    public class PadConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        [Header("$Mods.DavVirtualGamePad.Configs.PadConfig.Headers.GamepadSettings")]

        [Label("Pad Horizontal Offset (Left)")]
        [Tooltip("Distance in pixels from the right anchor edge of your screen.")]
        [Range(-2000f, 0f)]
        [Increment(1f)] 
        [Slider]        
        [DefaultValue(-600f)]
        public float PadLeftOffset;

        [Label("Pad Vertical Offset (Top)")]
        [Tooltip("Distance in pixels from the bottom anchor edge of your screen.")]
        [Range(-2000f, 0f)]
        [Increment(1f)]
        [Slider]
        [DefaultValue(-400f)]
        public float PadTopOffset;

        // --- NEW SCALE PROPERTY CONFIGURATION ---
        [Label("Pad Visual Scale")]
        [Tooltip("Adjust the sizing factor of your virtual pad (1.0 is standard 100% size).")]
        [Range(0.5f, 10.0f)]
        [Increment(0.05f)] // Changes smoothly by 5% increments
        [Slider]
        [DefaultValue(1.0f)]
        public float PadScale;
    }
}
