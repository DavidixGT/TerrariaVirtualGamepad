using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;
using DavVirtualGamePad.UI;

namespace DavVirtualGamePad
{
    public class GamepadPlayer : ModPlayer
    {
        // 1. INTERCEPT CONTROLS: Runs before Terraria compiles the weapon-swing trigger states
        public override void SetControls()
        {
            if (Player.dead || !VirtualPad.IsBeingHeld || Main.gameMenu) return;

            // FORCE CORE SCREEN TARGETS INSTANTLY
            Vector2 screenPlayerCenter = Player.Center - Main.screenPosition;
            Vector2 targetScreenPos = screenPlayerCenter + (VirtualPad.AimDirection * 200f);

            // Directly override input state buffers before weapon activation ticks fire
            Main.mouseX = (int)targetScreenPos.X;
            Main.mouseY = (int)targetScreenPos.Y;

            // FORCE CONTINUOUS AUTOMATIC ATTACKS
            Player.controlUseItem = true;

            // LOCK VISUAL SPRITE DIRECTIVES
            Player.direction = VirtualPad.AimDirection.X > 0f ? 1 : -1;

            // LOCK SWORD SLASH ARCHES
            float dirX = VirtualPad.AimDirection.X;
            float dirY = VirtualPad.AimDirection.Y;
            Player.itemRotation = (float)Math.Atan2(dirY * Player.direction, dirX * Player.direction);
        }

        // 2. OVERRIDE ITEM USE: This fires exactly as a weapon executes its initial frame.
        // It forces the world coordinate aim vector to match your analog stick on frame 1.
        public override bool PreItemCheck()
        {
            if (!Player.dead && VirtualPad.IsBeingHeld && !Main.gameMenu)
            {
                Vector2 screenPlayerCenter = Player.Center - Main.screenPosition;
                Vector2 targetScreenPos = screenPlayerCenter + (VirtualPad.AimDirection * 200f);

                // Enforce coordinate sync immediately on execution frame
                Main.mouseX = (int)targetScreenPos.X;
                Main.mouseY = (int)targetScreenPos.Y;
            }
            return base.PreItemCheck();
        }
    }
}
