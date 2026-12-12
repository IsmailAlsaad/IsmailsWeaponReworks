using System.IO;
using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Common.Net;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>
    /// The packets of the Mandible Blade (the bite and the air ring push). MULTIPLAYER: the owner's client decides the bite (vanilla runs the hit there) and applies it at once;
    /// in multiplayer it also sends it to the server, which applies it and passes it to the other clients (never back to the owner). Applying =
    /// the bite effects plus ThrownNPC.Launch with the same velocity on every machine (a zero velocity means "bitten, not flung": a boss).
    /// The server takes the sender as the owner, so a client cannot throw enemies in another player's name.
    /// </summary>
    public static class MandibleBladeNet
    {
        // Owner's client: this enemy was bitten at 'point' and is flung with 'velocity' (zero = not flung).
        public static void Bite(Player owner, NPC npc, Vector2 point, Vector2 velocity, int baseDamage)
        {
            Apply(owner.whoAmI, npc, point, velocity, baseDamage);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                Send(owner.whoAmI, npc.whoAmI, point, velocity, baseDamage, -1);
        }

        // Owner's client: an air ring reached this enemy and pushes it (no damage).
        public static void Push(Player owner, NPC npc, Vector2 velocity)
        {
            ApplyPush(owner.whoAmI, npc, velocity);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                SendPush(owner.whoAmI, npc.whoAmI, velocity, -1);
        }

        static void ApplyPush(int owner, NPC npc, Vector2 velocity)
        {
            if (!npc.active)
                return;
            MandibleBladeFx.Push(npc.Center, velocity);
            ThrownNPC.Launch(npc, velocity, owner, 0, new MandibleRingPushTune());
        }

        static void SendPush(int owner, int npcIndex, Vector2 velocity, int ignoreClient)
        {
            ModPacket packet = IwrNet.Start(IwrPacket.MandibleRingPush);
            packet.Write((byte)owner);
            packet.Write((short)npcIndex);
            packet.WriteVector2(velocity);
            packet.Send(-1, ignoreClient);
        }

        public static void ReadPush(BinaryReader reader, int whoAmI)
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

            ApplyPush(owner, Main.npc[npcIndex], velocity);
            if (Main.netMode == NetmodeID.Server)
                SendPush(owner, npcIndex, velocity, whoAmI);
        }

        static void Apply(int owner, NPC npc, Vector2 point, Vector2 velocity, int baseDamage)
        {
            if (!npc.active)
                return;
            MandibleBladeFx.Bite(point, Main.player[owner].Center);
            if (velocity != Vector2.Zero)
                ThrownNPC.Launch(npc, velocity, owner, baseDamage, new MandibleBladeThrowTune());
        }

        static void Send(int owner, int npcIndex, Vector2 point, Vector2 velocity, int baseDamage, int ignoreClient)
        {
            ModPacket packet = IwrNet.Start(IwrPacket.MandibleSnap);
            packet.Write((byte)owner);
            packet.Write((short)npcIndex);
            packet.WriteVector2(point);
            packet.WriteVector2(velocity);
            packet.Write(baseDamage);
            packet.Send(-1, ignoreClient);
        }

        public static void Read(BinaryReader reader, int whoAmI)
        {
            int owner = reader.ReadByte();
            int npcIndex = reader.ReadInt16();
            Vector2 point = reader.ReadVector2();
            Vector2 velocity = reader.ReadVector2();
            int baseDamage = reader.ReadInt32();

            if (Main.netMode == NetmodeID.Server)
                owner = whoAmI;
            if (npcIndex < 0 || npcIndex >= Main.maxNPCs || owner < 0 || owner >= Main.maxPlayers)
                return;
            if (velocity.Length() > 40f)
                velocity = Vector2.Normalize(velocity) * 40f;

            Apply(owner, Main.npc[npcIndex], point, velocity, baseDamage);
            if (Main.netMode == NetmodeID.Server)
                Send(owner, npcIndex, point, velocity, baseDamage, whoAmI);
        }
    }
}