using System.IO;
using IsmailsWeaponReworks.Common.Net;
using IsmailsWeaponReworks.Common.Rework;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BoneSword
{
    /// <summary>
    /// The Bone Sword's state and its held blade. 'Broken' (the sword is only a handle) and 'Bones' (picked up so far; the 5th regrows the sword, see CollectBone) are decided by
    /// the owner's client and mirrored to everyone through the BoneSwordState packet (SyncPlayer / SendClientChanges, so a joining player gets it too),
    /// because every machine needs 'Broken' to draw the right sprite. The state survives swapping the item away and dying; it is not saved to the
    /// character. Whenever the Bone Sword is held (and its rework is on) and no BoneSwordBladeProjectile exists, the owner's client spawns one.
    /// </summary>
    public class BoneSwordPlayer : ModPlayer
    {
        public bool Broken;
        public int Bones;

        /// <summary>The player holds the Bone Sword (and its rework is on). Readable on every machine (the held item is synced by vanilla).</summary>
        public bool HoldsSword => !Player.dead && ReworkToggle.Holds(Player, ItemID.BoneSword);

        /// <summary>Bones are picked up (and drift toward the player) only while he HOLDS the BROKEN sword. Readable on every machine (Broken is synced).</summary>
        public bool CanCollect => Broken && HoldsSword;

        /// <summary>Owner's client: a bone was picked up. The BoneSwordBonesToRegrow-th one regrows the edge: the sword is intact again and the count starts over. The next swing is heavy; a broken swing that is already running finishes as broken (it was latched).</summary>
        public void CollectBone()
        {
            Bones++;
            if (Bones >= BoneSwordTuning.BonesToRegrow)
            {
                Broken = false;
                Bones = 0;
            }
        }

        public override void CopyClientState(ModPlayer targetCopy)
        {
            BoneSwordPlayer copy = (BoneSwordPlayer)targetCopy;
            copy.Broken = Broken;
            copy.Bones = Bones;
        }

        public override void SendClientChanges(ModPlayer clientPlayer)
        {
            BoneSwordPlayer old = (BoneSwordPlayer)clientPlayer;
            if (old.Broken != Broken || old.Bones != Bones)
                SyncPlayer(-1, Main.myPlayer, false);
        }

        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            ModPacket packet = IwrNet.Start(IwrPacket.BoneSwordState);
            packet.Write((byte)Player.whoAmI);
            packet.Write(Broken);
            packet.Write((byte)System.Math.Clamp(Bones, 0, 255));
            packet.Send(toWho, fromWho);
        }

        // The server (and every client) got a player's Bone Sword state. The server never trusts the player number in the packet and passes it on.
        public static void ReadState(BinaryReader reader, int sender)
        {
            int player = reader.ReadByte();
            bool broken = reader.ReadBoolean();
            int bones = reader.ReadByte();
            if (Main.netMode == NetmodeID.Server)
                player = sender;
            if (player < 0 || player >= Main.maxPlayers)
                return;

            BoneSwordPlayer state = Main.player[player].GetModPlayer<BoneSwordPlayer>();
            state.Broken = broken;
            state.Bones = bones;
            if (Main.netMode == NetmodeID.Server)
                state.SyncPlayer(-1, sender, false);
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer || Player.dead || Player.noItems || Player.CCed)
                return;
            Item item = Player.HeldItem;
            if (item.type != ItemID.BoneSword || !ReworkToggle.Holds(Player, item.type))
                return;

            int type = ModContent.ProjectileType<BoneSwordBladeProjectile>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == Player.whoAmI && projectile.type == type)
                    return;
            }
            Projectile.NewProjectile(Player.GetSource_ItemUse(item), Player.MountedCenter, Vector2.Zero, type,
                Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item, item.knockBack), Player.whoAmI);
        }
    }
}