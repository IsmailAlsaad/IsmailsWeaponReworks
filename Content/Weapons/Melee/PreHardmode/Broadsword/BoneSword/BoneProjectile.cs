using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// A bone spurted out of an enemy by the BROKEN Bone Sword (BoneSwordBladeProjectile.SpurtBone). It pops, falls, bounces and spins like a candy
    /// (the movement is the shared Common/PopPhysics), is drawn with the vanilla Bone item sprite, drifts toward its owner when he can collect it, and is
    /// picked up by him on touch: BoneSwordPlayer.CollectBone (+1 bone, the 5th regrows the sword). Bones hurt nobody.
    /// ai[0] = unused, ai[1] = state: 0 = lying around, 1 = picked up (every machine plays the pickup and removes it), 2 = break now (the owner pushed it out
    /// because of the cap; every machine breaks it). ai[2] = unused.
    /// ONLY THE SWORD'S OWNER collects his bones, and only while the sword is HELD and BROKEN (BoneSwordPlayer.CanCollect). Otherwise the bone ignores him:
    /// no magnet, no pickup, it just lies there and expires.
    /// MULTIPLAYER: the owner's client decides everything: what spawns (cap included), the pickup, the count, the regrow. Every machine runs the same
    /// movement (PopPhysics, a bounce is corrected by the owner's netUpdate) and the same timer, and the magnet from the owner's synced position and the synced
    /// state. A pickup is the owner setting ai[1] = 1 and netUpdate; the owner's own AI then sees it next tick, and so does every other machine when the
    /// update reaches it: each plays the pickup effect and removes the bone (so a pickup and an expiry sound different everywhere). No packets of its own;
    /// the count and the regrow travel in BoneSwordPlayer's state packet.
    /// </summary>
    public class BoneProjectile : ModProjectile
    {
        // The vanilla Bone item sprite (Terraria/Images/Item_154), drawn from PreDraw.
        public override string Texture => "Terraria/Images/Item_" + ItemID.Bone;

        bool started;
        float spin;

        /// <summary>Ticks this machine has seen the bone alive (the owner's copy is the reference for "oldest").</summary>
        public int Age;

        public override void SetDefaults()
        {
            Projectile.width = BoneSwordTuning.BoneHitboxSize;
            Projectile.height = BoneSwordTuning.BoneHitboxSize;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 3600;
            Projectile.damage = 0;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (!Main.dedServ)
                Main.instance.LoadItem(ItemID.Bone);
        }

        // ---- spawning (owner's client) ----

        // The owner has too many bones: the oldest ones break so that 'extra' more fit.
        public static void EnforceCap(Player owner, int extra)
        {
            int type = ModContent.ProjectileType<BoneProjectile>();
            while (true)
            {
                int count = 0;
                Projectile oldest = null;
                int oldestAge = -1;
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (!p.active || p.type != type || p.owner != owner.whoAmI || p.ai[1] != 0f)
                        continue;
                    count++;
                    int age = p.ModProjectile is BoneProjectile bone ? bone.Age : 0;
                    if (age > oldestAge)
                    {
                        oldestAge = age;
                        oldest = p;
                    }
                }
                if (count + extra <= BoneSwordTuning.MaxBones || oldest == null)
                    break;
                oldest.ai[1] = 2f; // pushed out: every machine sees it and breaks it
                oldest.netUpdate = true;
            }
        }

        // Owner's client: one bone pops up out of the enemy at 'position'.
        public static void SpawnOne(IEntitySource source, Player owner, Vector2 position)
        {
            EnforceCap(owner, 1);
            Vector2 velocity = PopPhysics.PopVelocity(BoneSwordTuning.PopSideSpeed, BoneSwordTuning.PopSpeedMin, BoneSwordTuning.PopSpeedMax);
            Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<BoneProjectile>(), 0, 0f, owner.whoAmI);
        }

        // ---- every machine ----

        void Start()
        {
            started = true;
            Projectile.timeLeft = BoneSwordTuning.BoneLifeTicks + 120; // our own timer (Age) ends it first
            spin = PopPhysics.Start(Projectile, BoneSwordTuning.BoneSpinMin, BoneSwordTuning.BoneSpinMax);
            BoneSwordFx.BoneSpawn(Projectile.Center);
        }

        public override void AI()
        {
            if (!started)
                Start();
            Age++;

            int state = (int)Projectile.ai[1];
            if (state == 1)
            {
                BoneSwordFx.BonePickup(Projectile.Center); // the owner picked it up (the owner's machine did it a tick ago)
                Projectile.Kill();
                return;
            }
            if (state == 2 || Age >= BoneSwordTuning.BoneLifeTicks)
            {
                BoneSwordFx.BoneBreak(Projectile.Center);  // pushed out by the cap, or it ran out of time
                Projectile.Kill();
                return;
            }

            // Only its owner can collect it, and only while he holds the broken sword: otherwise the bone ignores him and just expires.
            Player owner = Main.player[Projectile.owner];
            bool magnet = false;
            if (Age >= BoneSwordTuning.PickupDelayTicks && owner.active && owner.GetModPlayer<BoneSwordPlayer>().CanCollect)
            {
                if (Vector2.Distance(owner.Center, Projectile.Center) < BoneSwordTuning.MagnetRange)
                {
                    magnet = true;
                    PopPhysics.Magnet(Projectile, owner.Center, BoneSwordTuning.Pop);
                }
                if (Projectile.owner == Main.myPlayer && TryCollect(owner))
                    return;
            }

            PopPhysics.Step(Projectile, ref spin, magnet, BoneSwordTuning.Pop);

            if (!Main.dedServ)
                Lighting.AddLight(Projectile.Center, new Vector3(1f, 0.95f, 0.8f) * BoneSwordTuning.BoneLight);
        }

        // Owner's client: touching the bone picks it up. The owner counts it at once; ai[1] = 1 + netUpdate makes every machine (the owner's next tick too) play the pickup and remove it.
        bool TryCollect(Player owner)
        {
            Rectangle box = owner.Hitbox;
            box.Inflate(BoneSwordTuning.PickupRange, BoneSwordTuning.PickupRange);
            if (!box.Intersects(Projectile.Hitbox))
                return false;

            owner.GetModPlayer<BoneSwordPlayer>().CollectBone();
            Projectile.ai[1] = 1f;
            Projectile.netUpdate = true;
            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (PopPhysics.Bounce(Projectile, oldVelocity, BoneSwordTuning.Pop) && Projectile.owner == Main.myPlayer)
                Projectile.netUpdate = true; // the other machines catch up with the real position
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Item[ItemID.Bone].Value;
            float scale = BoneSwordTuning.BoneDrawScale * PopPhysics.PopInScale(Age, BoneSwordTuning.PopInTicks);
            Color color = Color.Lerp(lightColor, Color.White, 0.4f);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, color, Projectile.rotation, texture.Size() * 0.5f, scale, SpriteEffects.None, 0);
            return false;
        }
    }
}