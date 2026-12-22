using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Chain;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    /// <summary>
    /// The held Chain Knife: one projectile that lives while the knife is held. The head dangles from the hand on a simulated chain;
    /// "presence" grows from 0 to 1 when it is drawn out. Switching away removes it at once. The attack is in the .Attack.cs part.
    /// MULTIPLAYER: nothing of the idle is synced. Every machine simulates its own chain, arm and sparks.
    /// </summary>
    public partial class ChainKnifeProjectile : ModProjectile, IBehindHandDrawer, IBehindBodyDrawer
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ChainKnife;

        float presence;            // 0 = in the hand (nothing to see), 1 = fully out; per machine
        int clinkCooldown;
        int scrapeSoundCooldown;
        float scrapeSparks;        // sparks owed: fractions add up over the ticks
        bool buriedPending;        // the behind-tiles pass of this frame is still to be drawn
        float headRotation;
        VerletChain chain;
        Vector2 hand;
        Asset<Texture2D> chainTexture;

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
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;   // cleared at every throw
        }

        public override bool? CanDamage() => seenState == Phase.Flight || snapTick ? null : false;

        public override bool? CanCutTiles() => false;   // the dangling head breaks no grass or pots

        public override bool ShouldUpdatePosition() => false;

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
            presence = Math.Min(1f, presence + 1f / Math.Max(1, ChainKnifeTuning.DrawOutTicks));
            float eased = presence * presence * (3f - 2f * presence);

            // ---- states, arm and the driven head ----
            if (Projectile.owner == Main.myPlayer)
                Control(owner);
            if (State != seenState || attackSerial != seenSerial)
                Enter(owner);
            else
                stateAge++;
            if (waveAge >= 0 && ++waveAge > WaveLife)
                waveAge = -1;
            float spin = Pose(owner);
            TickHead(owner, spin);

            if (before == 0f)
                ChainKnifeFx.DrawOut(hand);

            if (Main.dedServ)
                return;

            // ---- chain ----
            chain ??= new VerletChain();
            float gravDir = owner.gravDir >= 0f ? 1f : -1f;
            bool wet = chain.Ready && Collision.WetCollision(chain.Head - new Vector2(4f), 8, 8);
            float linkPx = Math.Max(4f, ChainTexture().Height - ChainKnifeTuning.LinkOverlapPx);
            Vector2 headBefore = chain.Ready ? chain.Head : hand;
            VerletChainSettings settings = ChainKnifeTuning.Chain(gravDir, wet);
            float impact = 0f;
            if (seenState == Phase.Idle)
            {
                impact = chain.Step(hand, ChainKnifeTuning.IdleChainPx * eased, linkPx, settings);
                Projectile.Center = chain.Head;

                float angle = (chain.Head - hand).ToRotation();
                idleSpin = MathHelper.WrapAngle(angle - idleAngle);
                idleAngle = angle;
            }
            else
            {
                // the head is driven: the links follow between it and the hand
                settings.Iterations = ChainKnifeTuning.AttackIterations;
                float slack = seenState == Phase.Windup ? 1f : ChainKnifeTuning.FlightSlackPx;
                chain.Step(hand, Vector2.Distance(hand, Projectile.Center) + slack, linkPx, settings, Projectile.Center);
            }

            if (clinkCooldown > 0)
                clinkCooldown--;
            else if (impact > ChainKnifeTuning.ClinkSpeed)
            {
                ChainKnifeFx.Clink(chain.Head, impact);
                clinkCooldown = 8;
            }

            // ---- scraping ----
            if (scrapeSoundCooldown > 0)
                scrapeSoundCooldown--;
            if (chain.HeadTouching)
            {
                Vector2 normal = chain.TouchNormal;
                Vector2 slide = chain.Head - headBefore;
                slide -= normal * Vector2.Dot(slide, normal);   // only the movement along the surface
                float slideSpeed = slide.Length();
                if (slideSpeed > ChainKnifeTuning.ScrapeSpeed && slideSpeed < 40f)
                {
                    Vector2 contact = chain.Head + normal * (ChainKnifeTuning.HeadBoxPx * 0.5f);
                    scrapeSparks += slideSpeed * ChainKnifeTuning.ScrapeSparksPerPx;
                    int count = (int)scrapeSparks;
                    if (count > 0)
                    {
                        scrapeSparks -= count;
                        ChainKnifeFx.Scrape(contact, slide, normal, count);
                    }
                    if (scrapeSoundCooldown <= 0)
                    {
                        ChainKnifeFx.ScrapeSound(contact, slideSpeed);
                        scrapeSoundCooldown = ChainKnifeTuning.ScrapeSoundTicks;
                    }
                }
            }

            // ---- the head turns with the chain ----
            Vector2 along = chain.Head - chain[Math.Min(2, chain.Count - 1)];
            float turn = ChainKnifeTuning.HeadTurn;
            if (seenState == Phase.Windup)
            {
                along = chain.Head - owner.MountedCenter;
                turn = MathHelper.Lerp(turn, 1f, Math.Min(1f, stateAge / Math.Max(1f, ChainKnifeTuning.SpinHeadSettleTicks)));
            }
            else if (seenState == Phase.Flight)
            {
                along = Projectile.velocity;
                turn = ChainKnifeTuning.FlightHeadTurn;
            }
            else if (seenState == Phase.Reel)
                along = chain.Head - hand;
            if (Stuck)
                headRotation = stickAngle + MathHelper.ToRadians(ChainKnifeTuning.HeadRotationDeg);
            else if (along.LengthSquared() > 1f)
            {
                float target = along.ToRotation() + MathHelper.ToRadians(ChainKnifeTuning.HeadRotationDeg);
                headRotation += MathHelper.WrapAngle(target - headRotation) * turn;
            }
            Projectile.hide = Stuck;   // DrawBehind is only asked for hidden projectiles
        }

        Texture2D ChainTexture()
        {
            chainTexture ??= ModContent.Request<Texture2D>("Terraria/Images/Chain23", AssetRequestMode.ImmediateLoad);
            return chainTexture.Value;
        }

        // Drawn by BehindHandLayer: over the body, under the front hand.
        // A stuck head (Projectile.hide) is drawn behind tiles and enemies, so they cover the sunk part. The links over the head's
        // back half go with it, to stay under the head. The rest of the chain is still drawn in the player's layers.
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (!Projectile.hide)
                return;
            behindNPCsAndTiles.Add(index);
            buriedPending = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // vanilla asks a second time for the held projectile inside the player's draw: only the first call draws
            if (Projectile.hide && buriedPending && chain != null && chain.Ready && presence > 0f)
            {
                buriedPending = false;
                int near = BuildKnife();
                QueueLinks(0, near);
                QueueHead();
                foreach (DrawData data in knifeData)
                    data.Draw(Main.spriteBatch);
            }
            return false;
        }

        public void AddBehindHandDrawData(ref PlayerDrawSet drawInfo)
        {
            if (!behindBody)
                DrawKnife(ref drawInfo);
        }

        public void AddBehindBodyDrawData(ref PlayerDrawSet drawInfo)
        {
            if (behindBody)
                DrawKnife(ref drawInfo);
        }

        readonly List<Vector2> drawPath = new List<Vector2>();    // the chain in small steps, head to hand, wave added
        readonly List<Vector2> drawJoints = new List<Vector2>();  // one point per drawn link end

        void BuildJoints(float linkPx)
        {
            float total = 0f;
            for (int i = 0; i < chain.Count - 1; i++)
                total += Vector2.Distance(chain[i], chain[i + 1]);

            Vector2 line = (chain.Head - chain[chain.Count - 1]).SafeNormalize(Vector2.UnitX);
            Vector2 side = new Vector2(-line.Y, line.X);

            // near the head the chain lines up behind it: full at the head, gone after HeadAlignPx (and always gone at the hand)
            Vector2 back = -(headRotation - MathHelper.ToRadians(ChainKnifeTuning.HeadRotationDeg)).ToRotationVector2();
            float alignPx = Math.Max(1f, Math.Min(ChainKnifeTuning.HeadAlignPx, total));

            drawPath.Clear();
            drawPath.Add(chain.Head);
            float fromHead = 0f;
            for (int i = 0; i < chain.Count - 1; i++)
            {
                Vector2 a = chain[i];
                Vector2 b = chain[i + 1];
                float length = Vector2.Distance(a, b);
                int pieces = Math.Max(1, (int)Math.Ceiling(length / 4f));
                for (int p = 1; p <= pieces; p++)
                {
                    float f = p / (float)pieces;
                    float behind = fromHead + length * f;
                    float weight = Math.Max(0f, 1f - behind / alignPx);
                    weight = weight * weight * (3f - 2f * weight) * ChainKnifeTuning.HeadAlignStrength;
                    Vector2 point = Vector2.Lerp(Vector2.Lerp(a, b, f), chain.Head + back * behind, weight);
                    drawPath.Add(point + side * Wave(total - behind, total));
                }
                fromHead += length;
            }

            drawJoints.Clear();
            drawJoints.Add(drawPath[0]);
            float carried = 0f;
            for (int j = 1; j < drawPath.Count; j++)
            {
                Vector2 segment = drawPath[j] - drawPath[j - 1];
                float length = segment.Length();
                float at = 0f;
                while (carried + (length - at) >= linkPx)
                {
                    at += linkPx - carried;
                    drawJoints.Add(drawPath[j - 1] + segment * (at / length));
                    carried = 0f;
                }
                carried += length - at;
            }
            if (carried > 0.5f)
                drawJoints.Add(drawPath[drawPath.Count - 1]);
        }

        readonly List<DrawData> knifeData = new List<DrawData>();

        // Lays out the chain and empties the queue. Returns how many links, from the head, lie over the head sprite.
        int BuildKnife()
        {
            float linkPx = Math.Max(4f, ChainTexture().Height - ChainKnifeTuning.LinkOverlapPx);
            BuildJoints(linkPx);
            knifeData.Clear();
            return Math.Min(drawJoints.Count - 1, (int)Math.Ceiling(HeadHalfPx / linkPx));
        }

        // Links first..last-1 (0 = at the head), the one farthest from the head first.
        void QueueLinks(int first, int last)
        {
            Texture2D link = ChainTexture();
            for (int i = last - 1; i >= first; i--)
            {
                Vector2 a = drawJoints[i];
                Vector2 d = drawJoints[i + 1] - a;
                float length = d.Length();
                if (length < 0.5f)
                    continue;
                Vector2 middle = a + d * 0.5f;
                int height = Math.Min(link.Height, (int)Math.Ceiling(length + ChainKnifeTuning.LinkOverlapPx));
                Rectangle source = new Rectangle(0, 0, link.Width, Math.Max(1, height));
                knifeData.Add(new DrawData(link, middle - Main.screenPosition, source, Light(middle),
                    d.ToRotation() + MathHelper.PiOver2, source.Size() * 0.5f, 1f, SpriteEffects.None, 0));
            }
        }

        void QueueHead()
        {
            Texture2D head = TextureAssets.Projectile[Type].Value;
            knifeData.Add(new DrawData(head, chain.Head - Main.screenPosition, head.Bounds, Light(chain.Head),
                headRotation, head.Size() * 0.5f, ChainKnifeTuning.HeadScale * presence, SpriteEffects.None, 0));
        }

        void DrawKnife(ref PlayerDrawSet drawInfo)
        {
            if (chain == null || !chain.Ready || presence <= 0f)
                return;

            int near = BuildKnife();
            if (Projectile.hide)
                QueueLinks(near, drawJoints.Count - 1);   // the rest is drawn behind the tiles
            else
            {
                QueueLinks(0, drawJoints.Count - 1);
                QueueHead();
            }
            foreach (DrawData data in knifeData)
                drawInfo.DrawDataCache.Add(data);
        }

        static Color Light(Vector2 world) => Lighting.GetColor((int)(world.X / 16f), (int)(world.Y / 16f));
    }
}