using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures; // Required for PlayerDrawSet
using Terraria.ModLoader;
using DavVirtualGamePad.UI;

namespace DavVirtualGamePad
{
    public class GamepadPlayer : ModPlayer
    {
        // 1. TIMING SYNC HOOK: Corrects mouse tracking coordinates early in the pipeline
        public override void PreUpdate()
        {
            if (Player.dead || !VirtualPad.IsBeingHeld || Main.gameMenu) return;

            Vector2 screenPlayerCenter = Player.Center - Main.screenPosition;
            Vector2 targetScreenPos = screenPlayerCenter + (VirtualPad.AimDirection * 200f);

            Main.mouseX = (int)targetScreenPos.X;
            Main.mouseY = (int)targetScreenPos.Y;
        }

        // FIX: Replaced the nonexistent PreItemUse method with ModifyWeaponDamage.
        // This hook executes at the exact millisecond any item weapon calculation triggers,
        // locking your tool/weapon asset directions flawlessly onto your pad.
        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (!Player.dead && VirtualPad.IsBeingHeld && !Main.gameMenu)
            {
                int targetDir = VirtualPad.AimDirection.X > 0f ? 1 : -1;
                Player.direction = targetDir;
            }
        }

        // 2. RENDER OVERRIDE: Locks the character visual sprite to prevent back-and-forth shaking
        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            if (Player.dead || !VirtualPad.IsBeingHeld || Main.gameMenu) return;

            int targetDir = VirtualPad.AimDirection.X > 0f ? 1 : -1;

            Player.direction = targetDir;
            drawInfo.drawPlayer.direction = targetDir;
        }

        // 3. INPUT CONFIGURATION: Keeps walking keys active while forcing weapon usage
        public override void SetControls()
        {
            if (Player.dead || !VirtualPad.IsBeingHeld || Main.gameMenu) return;

            // Leaves keyboard A and D completely untouched for 100% natural walking physics
            Player.controlUseItem = true;

            int targetDir = VirtualPad.AimDirection.X > 0f ? 1 : -1;
            Player.direction = targetDir;

            float dirX = VirtualPad.AimDirection.X;
            float dirY = VirtualPad.AimDirection.Y;
            Player.itemRotation = (float)Math.Atan2(dirY * Player.direction, dirX * Player.direction);

            Vector2 screenPlayerCenter = Player.Center - Main.screenPosition;
            Vector2 targetScreenPos = screenPlayerCenter + (VirtualPad.AimDirection * 200f);
            Main.mouseX = (int)targetScreenPos.X;
            Main.mouseY = (int)targetScreenPos.Y;
        }

        // 4. TICK INTERCEPTION: Stabilizes fast multi-hit weapons and projectile channels
        public override bool PreItemCheck()
        {
            if (!Player.dead && VirtualPad.IsBeingHeld && !Main.gameMenu)
            {
                int targetDir = VirtualPad.AimDirection.X > 0f ? 1 : -1;
                Player.direction = targetDir;

                Vector2 screenPlayerCenter = Player.Center - Main.screenPosition;
                Vector2 targetScreenPos = screenPlayerCenter + (VirtualPad.AimDirection * 200f);

                Main.mouseX = (int)targetScreenPos.X;
                Main.mouseY = (int)targetScreenPos.Y;
            }
            return base.PreItemCheck();
        }
    }
}
