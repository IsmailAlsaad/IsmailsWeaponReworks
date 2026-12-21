using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Chain;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    /// <summary>
    /// The held Chain Knife (patch K1: idle and put away, no attack yet): one projectile that lives while the knife is held.
    /// The head dangles from the hand on a simulated chain. IDLE grows "presence" to 1, STOWING shrinks it to 0 (the chain reels into the
    /// hand and the head shrinks away), then ChainKnifePlayer lets the weapon switch through.
    /// MULTIPLAYER: only the state is synced (the owner decides it). Every machine simulates its own chain, arm and presence.
    /// </summary>
    public class ChainKnifeProjectile : ModProjectile, IBehindHandDrawer
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ChainKnife;

        bool stowing;              // synced
        float presence;            // 0 = in the hand (nothing to see), 1 = fully out; per machine
        bool wasStowing;
        int clinkCooldown;
        float headRotation;
        VerletChain chain;
        Vector2 hand;
        Asset<Texture2D> chainTexture;

        public bool StowDone => stowing && presence <= 0f;

        public void BeginStow()
        {
            if (stowing)
                return;
            stowing = true;
            Projectile.netUpdate = true;
        }

        public void CancelStow()
        {
            if (!stowing)
                return;
            stowing = false;
            Projectile.netUpdate = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false; // the chain collides by hand
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.timeLeft = 10000;    // refilled every tick
        }

        public override bool? CanDamage() => false;   // the attack comes in K2

        public override bool? CanCutTiles() => false;   // the dangling head breaks no grass or pots

        public override bool ShouldUpdatePosition() => false;

        public override void SendExtraAI(BinaryWriter writer) => writer.Write(stowing);

        public override void ReceiveExtraAI(BinaryReader reader) => stowing = reader.ReadBoolean();

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.noItems || owner.CCed || owner.mount.Active
                || owner.HeldItem.type != ItemID.ChainKnife || !ReworkToggle.IsActive(ItemID.ChainKnife))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 10000;

            float before = presence;
            float speed = 1f / Math.Max(1, stowing ? ChainKnifeTuning.StowTicks : ChainKnifeTuning.DrawOutTicks);
            presence = MathHelper.Clamp(presence + (stowing ? -speed : speed), 0f, 1f);
            float eased = presence * presence * (3f - 2f * presence);

            // ---- arm and hand ----
            int facing = owner.direction >= 0 ? 1 : -1;
            float armLocal = MathHelper.ToRadians(MathHelper.Lerp(ChainKnifeTuning.StowArmDeg, ChainKnifeTuning.IdleArmDeg, eased));
            float armWorld = HeldSwordPose.ToWorld(facing, armLocal);
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armWorld - MathHelper.PiOver2);
            hand = HeldSwordPose.HandWorld(owner, armWorld);
            owner.heldProj = Projectile.whoAmI;
            Projectile.spriteDirection = facing;

            if (before == 0f && !stowing)
                ChainKnifeFx.DrawOut(hand);
            if (stowing && !wasStowing)
                ChainKnifeFx.Stow(hand);
            if (stowing && before > 0f && presence == 0f)
                ChainKnifeFx.Stowed(hand);
            wasStowing = stowing;

            if (Main.dedServ)
                return;

            // ---- chain ----
            chain ??= new VerletChain();
            float gravDir = owner.gravDir >= 0f ? 1f : -1f;
            bool wet = chain.Ready && Collision.WetCollision(chain.Head - new Vector2(4f), 8, 8);
            float linkPx = Math.Max(4f, ChainTexture().Height - ChainKnifeTuning.LinkOverlapPx);
            float impact = chain.Step(hand, ChainKnifeTuning.IdleChainPx * eased, linkPx, ChainKnifeTuning.Chain(gravDir, wet));
            Projectile.Center = chain.Head;

            if (clinkCooldown > 0)
                clinkCooldown--;
            else if (impact > ChainKnifeTuning.ClinkSpeed)
            {
                ChainKnifeFx.Clink(chain.Head, impact);
                clinkCooldown = 8;
            }

            // ---- the head turns with the chain ----
            Vector2 along = chain.Head - chain[Math.Min(2, chain.Count - 1)];
            if (along.LengthSquared() > 1f)
            {
                float target = along.ToRotation() + MathHelper.ToRadians(ChainKnifeTuning.HeadRotationDeg);
                headRotation += MathHelper.WrapAngle(target - headRotation) * ChainKnifeTuning.HeadTurn;
            }
        }

        Texture2D ChainTexture()
        {
            chainTexture ??= ModContent.Request<Texture2D>("Terraria/Images/Chain23", AssetRequestMode.ImmediateLoad);
            return chainTexture.Value;
        }

        // Drawn by BehindHandLayer: over the body, under the front hand.
        public override bool PreDraw(ref Color lightColor) => false;

        public void AddBehindHandDrawData(ref PlayerDrawSet drawInfo)
        {
            if (chain == null || !chain.Ready || presence <= 0f)
                return;

            Texture2D link = ChainTexture();
            for (int i = chain.Count - 2; i >= 0; i--)
            {
                Vector2 a = chain[i];
                Vector2 d = chain[i + 1] - a;
                float length = d.Length();
                if (length < 0.5f)
                    continue;
                Vector2 middle = a + d * 0.5f;
                int height = Math.Min(link.Height, (int)Math.Ceiling(length + ChainKnifeTuning.LinkOverlapPx));
                Rectangle source = new Rectangle(0, 0, link.Width, Math.Max(1, height));
                drawInfo.DrawDataCache.Add(new DrawData(link, middle - Main.screenPosition, source, Light(middle),
                    d.ToRotation() + MathHelper.PiOver2, source.Size() * 0.5f, 1f, SpriteEffects.None, 0));
            }

            Texture2D head = TextureAssets.Projectile[Type].Value;
            drawInfo.DrawDataCache.Add(new DrawData(head, chain.Head - Main.screenPosition, null, Light(chain.Head),
                headRotation, head.Size() * 0.5f, ChainKnifeTuning.HeadScale * presence, SpriteEffects.None, 0));
        }

        static Color Light(Vector2 world) => Lighting.GetColor((int)(world.X / 16f), (int)(world.Y / 16f));
    }
}