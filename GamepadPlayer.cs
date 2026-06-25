using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;
using DavVirtualGamePad.UI; // Links to your VirtualPad data bridge variables

namespace DavVirtualGamePad
{
    public class GamepadPlayer : ModPlayer
    {
        // SetControls is the definitive hook to intercept raw player control inputs 
        // right before weapon swing logic and projectile calculations run.
        public override void SetControls()
        {
            // 1. Safeguard exit if the player is dead or not actively dragging the gamepad stick
            if (Player.dead || !VirtualPad.IsBeingHeld || Main.gameMenu) return;

            // 2. CALCULATE TARGET SCREENSPACE COORDINATES
            // We project an aim destination 200 pixels away from the player center relative to the screen view matrix
            Vector2 screenPlayerCenter = Player.Center - Main.screenPosition;
            Vector2 targetScreenPos = screenPlayerCenter + (VirtualPad.AimDirection * 200f);

            // 3. OVERRIDE SCREEN MOUSE: Overwrites raw mouse checks at the input polling phase.
            // This tricks guns, magic weapons, bows, and summons into firing down your joystick direction!
            Main.mouseX = (int)targetScreenPos.X;
            Main.mouseY = (int)targetScreenPos.Y;

            // 4. FORCE ATTACK TRIGGER: Instructs the character to swing their item or fire a weapon
            Player.controlUseItem = true;

            // 5. FORCE HORIZONTAL LOOK ORIENTATION: Flips character visual frame right (1) or left (-1)
            Player.direction = VirtualPad.AimDirection.X > 0f ? 1 : -1;

            // 6. ALIGN MELEE SWORD ARCS: Forces true angular swing paths for broadswords and pickaxes
            float dirX = VirtualPad.AimDirection.X;
            float dirY = VirtualPad.AimDirection.Y;
            Player.itemRotation = (float)Math.Atan2(dirY * Player.direction, dirX * Player.direction);
        }
    }
}
