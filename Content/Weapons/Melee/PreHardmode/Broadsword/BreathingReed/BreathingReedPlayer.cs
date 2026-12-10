using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Mono.Cecil.Cil;
using MonoMod.Cil;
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
        bool winded;              // ran out: no blowing for BreathRecoverSeconds (or until the meter is full)
        int windedTicks;
        int coughTicks;
        float sentAim;
        int sinceSync;
        int bubbleClock;
        float recoverBreath;
        bool airAvailable;        // vanilla's drowning check let the player breathe this tick
        bool inhaleOwed;
        static bool snorkeling;

        public override void Load()
        {
            IL_Player.CheckDrowning += RemoveVanillaSnorkel;
            On_Player.CheckDrowning += CheckDrowningWithReed;
            On_Collision.DrownCollision += SnorkelDrownCollision;
        }

        // Vanilla treats a point above the head as the reed's tip (item id 186). A reworked reed never matches it.
        // breathCDMax keeps its own check, so holding the reed still loses breath slower.
        static void RemoveVanillaSnorkel(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (!c.TryGotoNext(MoveType.After, i => i.MatchLdcI4(ItemID.BreathingReed)))
            {
                ModContent.GetInstance<BreathingReedPlayer>().Mod.Logger.Warn("Breathing Reed: vanilla snorkel check not found.");
                return;
            }
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<int, Player, int>>((id, player) => ReworkToggle.Holds(player, ItemID.BreathingReed) ? -1 : id);
        }

        static void CheckDrowningWithReed(On_Player.orig_CheckDrowning orig, Player self)
        {
            if (self.whoAmI != Main.myPlayer)
            {
                orig(self);
                return;
            }

            BreathingReedPlayer reed = self.GetModPlayer<BreathingReedPlayer>();
            bool holds = ReworkToggle.Holds(self, ItemID.BreathingReed);
            if (holds && !self.gills)
            {
                Aim(self, out Vector2 mouth, out Vector2 tip);
                snorkeling = TipState(mouth, tip) == BreathingReedProjectile.Blowing;
            }

            int before = self.breath;
            try { orig(self); }
            finally { snorkeling = false; }
            reed.airAvailable = self.breath > before || before >= self.breathMax;

            // Our own refill speed in place of vanilla's (also while winded, so swapping items is no shortcut).
            if (reed.reedBreath < 0f && self.breath > before && (holds || reed.winded))
            {
                if ((int)reed.recoverBreath != before)
                    reed.recoverBreath = before;
                reed.recoverBreath += self.breathMax / (Math.Max(0.02f, BreathingReedTuning.BreathRecoverSeconds) * 60f);
                self.breath = Math.Min(self.breathMax, (int)reed.recoverBreath);
            }
        }

        static bool SnorkelDrownCollision(On_Collision.orig_DrownCollision orig, Vector2 position, int width, int height, float gravDir, bool includeSlopes)
        {
            return !snorkeling && orig(position, width, height, gravDir, includeSlopes);
        }

        // The aim, from the mouth to the cursor. Owner's client only. The facing comes from the cursor, so the mouth is known first.
        static float Aim(Player player, out Vector2 mouth, out Vector2 tip)
        {
            int facing = Main.MouseWorld.X >= player.MountedCenter.X ? 1 : -1;
            mouth = BreathingReedProjectile.Mouth(player, facing);
            Vector2 toMouse = Main.MouseWorld - mouth;
            if (toMouse.X * facing < 0.5f)
                toMouse.X = 0.5f * facing; // near straight up or down the mouth's offset would flip the side every tick
            float aim = toMouse.LengthSquared() > 1f ? toMouse.ToRotation() : (facing > 0 ? 0f : MathHelper.Pi);
            tip = mouth + aim.ToRotationVector2() * (BreathingReedTuning.ReedOffset + BreathingReedTuning.ReedLength) * player.GetAdjustedItemScale(player.HeldItem);
            return aim;
        }

        // What blowing would do with the tip where it is: air, water bubbles, or nothing (block, honey, lava, shimmer).
        static int TipState(Vector2 mouth, Vector2 tip)
        {
            if (Collision.SolidCollision(tip - new Vector2(2f), 4, 4) || !Collision.CanHitLine(mouth, 1, 1, tip, 1, 1))
                return BreathingReedProjectile.Blocked;
            if (BreathingReedProjectile.InLiquid(tip, out int liquid))
                return liquid == LiquidID.Water ? BreathingReedProjectile.Bubbling : BreathingReedProjectile.Blocked;
            return BreathingReedProjectile.Blowing;
        }

        void Bubble(Vector2 tip, float aim)
        {
            int type = ModContent.ProjectileType<BreathingReedBubbleProjectile>();
            if (++bubbleClock < BreathingReedTuning.BubbleEveryTicks || Player.ownedProjectileCounts[type] >= BreathingReedTuning.MaxBubbles)
                return;
            bubbleClock = 0;
            float spread = MathHelper.ToRadians(BreathingReedTuning.BubbleSpreadDeg);
            Vector2 velocity = (aim + Main.rand.NextFloat(-spread, spread)).ToRotationVector2() * BreathingReedTuning.BubbleSpeed * Main.rand.NextFloat(0.8f, 1.15f);
            int damage = (int)(Player.GetWeaponDamage(Player.HeldItem) * BreathingReedTuning.BubbleDamageMult);
            Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), tip - Vector2.Normalize(velocity) * 2f, velocity, type, damage, BreathingReedTuning.BubbleKnockback, Player.whoAmI);
        }

        // Jet away from the aim. The owner moves himself; the controls message shows it to the others.
        void Propel(float aim)
        {
            if (Player.grappling[0] >= 0 || !Collision.DrownCollision(Player.position, Player.width, Player.height, Player.gravDir, true))
                return;
            Vector2 away = -aim.ToRotationVector2();
            float add = Math.Min(BreathingReedTuning.PropelAccel, BreathingReedTuning.PropelMaxSpeed - Vector2.Dot(Player.velocity, away));
            if (add <= 0f)
                return;
            Player.velocity += away * add;
            if (Main.netMode == NetmodeID.MultiplayerClient && Main.GameUpdateCount % (uint)Math.Max(1, BreathingReedTuning.PropelSyncTicks) == 0)
                NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, Player.whoAmI);
        }

        public override void UpdateDead()
        {
            reedBreath = -1f;
            winded = false;
            coughTicks = 0;
            BlowHeld = false;
            inhaleOwed = false;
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
            if (winded && (--windedTicks <= 0 || Player.breath >= Player.breathMax))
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

            float aim = Aim(Player, out Vector2 mouth, out Vector2 tip);

            int state = BreathingReedProjectile.Idle;
            if (coughTicks > 0)
                state = BreathingReedProjectile.Coughing;
            else if (BlowHeld && !winded && Player.breath > 0)
                state = TipState(mouth, tip);
            if (state == BreathingReedProjectile.Blowing && Player.gills)
                state = BreathingReedProjectile.Bubbling; // Gills: bubbles instead of air

            if (BreathingReedProjectile.IsBlowing(state))
            {
                if (reedBreath < 0f)
                    reedBreath = Player.breath;
                reedBreath -= Player.breathMax / Math.Max(1f, BreathingReedTuning.BlowSeconds * 60f);
                Player.breath = Math.Max(0, (int)Math.Ceiling(reedBreath));
                Player.breathCD = 0;
                if (reedBreath < Player.breathMax * (1f - BreathingReedTuning.InhaleMinLost))
                    inhaleOwed = true;

                if (reedBreath <= 0f)
                {
                    reedBreath = -1f;
                    winded = true;
                    windedTicks = (int)(BreathingReedTuning.BreathRecoverSeconds * 60f);
                    inhaleOwed = false; // the cough is enough
                    coughTicks = BreathingReedTuning.CoughTicks;
                    state = BreathingReedProjectile.Coughing;
                }
            }
            else
                reedBreath = -1f;

            if (state == BreathingReedProjectile.Bubbling)
            {
                Bubble(tip, aim);
                if (BreathingReedProjectile.InLiquid(tip, out _))
                    Propel(aim);
            }
            else
                bubbleClock = BreathingReedTuning.BubbleEveryTicks;

            sinceSync++;
            bool stateChanged = (int)reed.ai[0] != state;
            if (inhaleOwed && state == BreathingReedProjectile.Idle && airAvailable && coughTicks == 0)
            {
                inhaleOwed = false;
                reed.ai[2]++;
                stateChanged = true; // sync it now
            }
            int strain = 0;
            float from = Math.Max(0.01f, BreathingReedTuning.ShakeStartFraction);
            float left = reedBreath / Player.breathMax;
            if (BreathingReedProjectile.IsBlowing(state) && left < from)
                strain = (int)Math.Ceiling((1f - left / from) * BreathingReedProjectile.StrainSteps);
            if (reed.ModProjectile is BreathingReedProjectile held && held.Strain != strain)
            {
                held.Strain = strain;
                stateChanged = true;
            }
            reed.ai[0] = state;
            reed.ai[1] = aim;
            if (stateChanged || (sinceSync >= 3 && Math.Abs(MathHelper.WrapAngle(aim - sentAim)) > 0.03f))
            {
                reed.netUpdate = true;
                sentAim = aim;
                sinceSync = 0;
            }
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