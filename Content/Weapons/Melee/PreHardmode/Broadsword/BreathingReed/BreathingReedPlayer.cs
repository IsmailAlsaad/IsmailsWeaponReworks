using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>
    /// The owner's side of the Breathing Reed: keeps the held reed alive, decides what it is doing (idle, blowing, blocked, coughing),
    /// spends the breath and writes the aim and the state into the projectile, which every other machine mirrors.
    /// </summary>
    public class BreathingReedPlayer : ModPlayer
    {
        // Owner's client only.
        public bool BlowHeld;     // set by the GlobalItem on a click, cleared when the button is let go
        float reedBreath = -1f;   // the breath while blowing (-1 = not blowing); vanilla's own refill and drain are overwritten with it
        bool winded;              // ran out: no blowing until the meter is full again
        int coughTicks;
        float sentAim;
        int sinceSync;

        public override void UpdateDead()
        {
            reedBreath = -1f;
            winded = false;
            coughTicks = 0;
            BlowHeld = false;
        }

        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            // Vanilla draws a held Breathing Reed above the head; the projectile draws ours.
            if (ReworkToggle.Holds(drawInfo.drawPlayer, ItemID.BreathingReed))
                PlayerDrawLayers.HeldItem.Hide();
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;

            if (!Player.controlUseItem)
                BlowHeld = false;
            if (winded && Player.breath >= Player.breathMax)
                winded = false;
            if (coughTicks > 0)
                coughTicks--;

            if (!ReworkToggle.Holds(Player, ItemID.BreathingReed) || Player.dead || Player.CCed || Player.noItems)
            {
                reedBreath = -1f;
                BlowHeld = false;
                return;
            }

            Projectile reed = FindReed();
            if (reed == null)
            {
                float start = (Main.MouseWorld - Player.MountedCenter).ToRotation();
                Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), Player.MountedCenter, Vector2.Zero,
                    ModContent.ProjectileType<BreathingReedProjectile>(), 0, 0f, Player.whoAmI, BreathingReedProjectile.Idle, start);
                return;
            }

            // The aim: from the mouth to the cursor. The side the player faces comes from the cursor, so the mouth is known first.
            int facing = Main.MouseWorld.X >= Player.MountedCenter.X ? 1 : -1;
            Vector2 mouth = BreathingReedProjectile.Mouth(Player, facing);
            Vector2 toMouse = Main.MouseWorld - mouth;
            if (toMouse.X * facing < 0.5f)
                toMouse.X = 0.5f * facing; // near straight up or down the mouth's offset would flip the side every tick
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : (facing > 0 ? 0f : MathHelper.Pi);
            Vector2 tip = mouth + aim.ToRotationVector2() * BreathingReedTuning.ReedLength * Player.GetAdjustedItemScale(Player.HeldItem);

            int state = BreathingReedProjectile.Idle;
            if (coughTicks > 0)
                state = BreathingReedProjectile.Coughing;
            else if (BlowHeld && !winded)
                state = TipBlocked(mouth, tip) ? BreathingReedProjectile.Blocked : BreathingReedProjectile.Blowing;

            if (state == BreathingReedProjectile.Blowing)
            {
                if (reedBreath < 0f)
                    reedBreath = Player.breath;
                reedBreath -= Player.breathMax / Math.Max(1f, BreathingReedTuning.BlowSeconds * 60f);
                Player.breath = Math.Max(0, (int)Math.Ceiling(reedBreath));
                Player.breathCD = 0;

                if (reedBreath <= 0f)
                {
                    reedBreath = -1f;
                    winded = true;
                    coughTicks = BreathingReedTuning.CoughTicks;
                    state = BreathingReedProjectile.Coughing;
                }
            }
            else
                reedBreath = -1f;

            sinceSync++;
            bool stateChanged = (int)reed.ai[0] != state;
            reed.ai[0] = state;
            reed.ai[1] = aim;
            if (stateChanged || (sinceSync >= 3 && Math.Abs(MathHelper.WrapAngle(aim - sentAim)) > 0.03f))
            {
                reed.netUpdate = true;
                sentAim = aim;
                sinceSync = 0;
            }
        }

        // Nothing comes out when the tip is inside a block, behind one, or in a liquid (the water bubbles are patch 2).
        static bool TipBlocked(Vector2 mouth, Vector2 tip)
        {
            Vector2 corner = tip - new Vector2(2f);
            return Collision.SolidCollision(corner, 4, 4)
                || Collision.WetCollision(corner, 4, 4)
                || !Collision.CanHitLine(mouth, 1, 1, tip, 1, 1);
        }

        Projectile FindReed()
        {
            int type = ModContent.ProjectileType<BreathingReedProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (p.active && p.owner == Player.whoAmI && p.type == type)
                    return p;
            }
            return null;
        }
    }
}