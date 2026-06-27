using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using DavVirtualGamePad.UI;

namespace DavVirtualGamePad
{
    public class GamepadPlayer : ModPlayer
    {
        private bool _isChannelingWithPad = false;

        // COMBINED EVALUATION HOOK: Tracks if the pad is held OR if a channel weapon throw is resolving
        private bool ShouldOverrideAim()
        {
            if (Player.dead || Main.gameMenu) return false;

            // Automatically catch channel state while weapon animations are running
            if (VirtualPad.IsBeingHeld && Player.HeldItem.channel)
            {
                _isChannelingWithPad = true;
            }

            // Stop tracking the moment the character item use timer returns to rest
            if (_isChannelingWithPad && Player.itemAnimation == 0 && !VirtualPad.IsBeingHeld)
            {
                _isChannelingWithPad = false;
            }

            return VirtualPad.IsBeingHeld || _isChannelingWithPad;
        }

        public override void PreUpdate()
        {
            if (!ShouldOverrideAim()) return;

            Vector2 screenPlayerCenter = Player.Center - Main.screenPosition;
            Vector2 targetScreenPos = screenPlayerCenter + (VirtualPad.AimDirection * 200f);

            Main.mouseX = (int)targetScreenPos.X;
            Main.mouseY = (int)targetScreenPos.Y;
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (ShouldOverrideAim())
            {
                int targetDir = VirtualPad.AimDirection.X > 0f ? 1 : -1;
                Player.direction = targetDir;
            }
        }

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            if (!ShouldOverrideAim()) return;

            int targetDir = VirtualPad.AimDirection.X > 0f ? 1 : -1;
            Player.direction = targetDir;
            drawInfo.drawPlayer.direction = targetDir;
        }

        public override void SetControls()
        {
            if (!ShouldOverrideAim()) return;

            // Only force attacks while the stick is actively clicked down.
            // When let go, controlUseItem goes false (releasing the mace) 
            // but our aim vectors stay locked on target.
            if (VirtualPad.IsBeingHeld)
            {
                Player.controlUseItem = true;
            }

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

        public override bool PreItemCheck()
        {
            if (ShouldOverrideAim())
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
