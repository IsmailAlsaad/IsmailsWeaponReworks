using System;
using System.IO;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Umbrella;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Common.Umbrella
{
    /// <summary>The source of a bounced projectile: it carries the original, whose state the new one takes over.</summary>
    public class UmbrellaDeflectSource : EntitySource_ItemUse
    {
        public readonly Projectile Original;

        public UmbrellaDeflectSource(Player player, Item item, Projectile original) : base(player, item)
        {
            Original = original;
        }
    }

    /// <summary>
    /// A deflected projectile is the SAME type as the one that was incoming, so its own AI gives it the same physics; this only
    /// puts it on the player's side and gives it a trail. Anything it spawns (splits, blasts) is on the player's side too.
    /// MULTIPLAYER: owned by the deflecting player. friendly / hostile are not synced by the game, so the Deflected flag travels
    /// with the projectile and every machine applies it.
    /// </summary>
    public class UmbrellaDeflectedGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public bool Deflected;
        // A number that belongs to one enemy projectile for its whole life (slot numbers are reused at once). Given by whoever creates it
        // (the server, or the single player) and sent along with it; 0 = none.
        public int Uid;
        static int counter;

        //PixelTrail trail;

        UmbrellaTuning Tune => UmbrellaHeldProjectile.SharedTune;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            // Runs before the spawn is sent to the others.
            if (source is UmbrellaDeflectSource deflect)
            {
                Projectile original = deflect.Original;
                for (int i = 0; i < projectile.localAI.Length && i < original.localAI.Length; i++)
                    projectile.localAI[i] = original.localAI[i];
                projectile.alpha = original.alpha;
                projectile.scale = original.scale;
                projectile.frame = original.frame;
                projectile.rotation = original.rotation + MathHelper.WrapAngle(projectile.velocity.ToRotation() - original.velocity.ToRotation());
                projectile.extraUpdates = original.extraUpdates;
                projectile.tileCollide = original.tileCollide;
                projectile.timeLeft = Math.Max(original.timeLeft, Tune.DeflectedLifeTicks);
                Deflected = true;
            }
            else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out UmbrellaDeflectedGlobalProjectile from) && from.Deflected)
                Deflected = true;

            if (Deflected)
                Turn(projectile);
            else if (projectile.hostile && Main.netMode != NetmodeID.MultiplayerClient && Uid == 0)
                Uid = ++counter;
        }

        static void Turn(Projectile projectile)
        {
            projectile.friendly = true;
            projectile.hostile = false;
            projectile.trap = false;
            projectile.noDropItem = true;             // a returned arrow is not free ammo
            projectile.usesLocalNPCImmunity = true;   // does not use up the umbrella's own hits
            projectile.localNPCHitCooldown = 30;
            projectile.DamageType = DamageClass.Melee;
        }

        // Some AIs set these flags again, so they are held every tick.
        public override bool PreAI(Projectile projectile)
        {
            if (Deflected)
            {
                projectile.friendly = true;
                projectile.hostile = false;
            }
            return true;
        }

        public override void PostAI(Projectile projectile)
        {
            if (!Deflected)
                return;
            projectile.friendly = true;
            projectile.hostile = false;

            if (Main.dedServ)
                return;
            //trail ??= new PixelTrail(new UmbrellaTrailStyle(Tune), projectile.owner == Main.myPlayer);
            //trail.Add(projectile.Center);
            //trail.Tick();
        }

        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            //if (Deflected)
            //    trail?.Draw();
            return true;
        }

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            //if (Deflected)
            //    DetachedTrails.Hand(trail);
        }

        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(Deflected);
            bitWriter.WriteBit(Uid != 0);
            if (Uid != 0)
                binaryWriter.Write(Uid);
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            Deflected = bitReader.ReadBit();
            if (bitReader.ReadBit())
                Uid = binaryReader.ReadInt32();
            if (Deflected)
                Turn(projectile);
        }
    }
}