namespace IsmailsWeaponReworks.Common.Net
{
    /// <summary>Every custom packet of the mod. The first byte of every packet is one of these; add new ones at the END so the numbers never shift.</summary>
    public enum IwrPacket : byte
    {
        CandyPickupRequest, // client to server: "I touched this candy" (slot, owner, identity)
        CandyPickupGrant,   // server to every client: "this candy went to this player" (picker, slot, owner, identity, kind)
        CandyNext,          // a player's next candy color, which is the color of his Candy Cane Sword (player, kind); sent by his client, passed on by the server
        UmbrellaDeflect,    // an umbrella knocked an enemy projectile away (owner, identity, player, contact): the server and the others remove it
        MandibleSnap,       // a Mandible Blade bit an enemy (owner, npc, point, fling velocity, base damage): the server and the others launch it and play the bite
        MandibleRingPush,   // a Mandible Blade air ring pushed an enemy (owner, npc, velocity): the server and the others push it too
        BoneSwordState,     // a player's Bone Sword state (player, broken, bones); sent by his client, passed on by the server
        BatBatGustPush      // a Bat Bat gust pushed an enemy (owner, npc, velocity): the server and the others push it too
    }
}