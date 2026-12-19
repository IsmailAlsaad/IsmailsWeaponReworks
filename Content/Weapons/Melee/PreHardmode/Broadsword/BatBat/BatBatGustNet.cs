using System.IO;
using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Net;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BatBat
{
    /// <summary>
    /// The packet of the Bat Bat's gust push (the same shape as the Mandible Blade's air ring push). MULTIPLAYER: the owner's client decides that the gust reached
    /// an enemy and applies the push at once; in multiplayer it also sends it to the server, which applies it and passes it to the other clients (never back to
    /// the owner). Applying = the hit puffs plus ThrownNPC.Launch with the same velocity on every machine (no damage). The server takes the sender as the
    /// owner, so a client cannot shove enemies in another player's name.
    /// </summary>
    public static class BatBatGustNet
    {
        // Owner's client: the gust reached this enemy and pushes it with 'velocity'.
        public static void Push(Player owner, NPC npc, Vector2 velocity)
        {
            Apply(owner.whoAmI, npc, velocity);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                Send(owner.whoAmI, npc.whoAmI, velocity, -1);
        }

        static void Apply(int owner, NPC npc, Vector2 velocity)
        {
            if (!npc.active)
                return;
            BatBatGustFx.Hit(npc.Center, velocity.SafeNormalize(Vector2.UnitX));
            ThrownNPC.Launch(npc, velocity, owner, 0, new BatBatGustPushTune());
        }

        static void Send(int owner, int npcIndex, Vector2 velocity, int ignoreClient)
        {
            ModPacket packet = IwrNet.Start(IwrPacket.BatBatGustPush);
            packet.Write((byte)owner);
            packet.Write((short)npcIndex);
            packet.WriteVector2(velocity);
            packet.Send(-1, ignoreClient);
        }

        public static void Read(BinaryReader reader, int whoAmI)
        {
            int owner = reader.ReadByte();
            int npcIndex = reader.ReadInt16();
            Vector2 velocity = reader.ReadVector2();

            if (Main.netMode == NetmodeID.Server)
                owner = whoAmI;
            if (npcIndex < 0 || npcIndex >= Main.maxNPCs || owner < 0 || owner >= Main.maxPlayers)
                return;
            if (velocity.Length() > 40f)
                velocity = Vector2.Normalize(velocity) * 40f;

            Apply(owner, Main.npc[npcIndex], velocity);
            if (Main.netMode == NetmodeID.Server)
                Send(owner, npcIndex, velocity, whoAmI);
        }
    }
}