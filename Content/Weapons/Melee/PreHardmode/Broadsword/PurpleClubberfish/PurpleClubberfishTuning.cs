using Terraria;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.PurpleClubberfish
{
    /// <summary>
    /// Every number of the Purple Clubberfish. Angles are degrees for a player facing right: 0 = forward, positive = down, -90 = straight up.
    /// "Arm" is the arm, "Blade" the direction the handle of the fish points. Times are ticks at 1x melee speed (hit stops are real ticks).
    /// Properties, so hot reload can tweak them.
    /// </summary>
    public static class PurpleClubberfishTuning
    {
        // ---- poses ----
        public static float RestArmDeg => 60f;          // where a swing starts and ends: the fish hangs forward and down
        public static float RestBladeDeg => 80f;
        public static float RaiseArmDeg => -125f;       // the end of the wind-up: the fish is raised behind the head
        public static float RaiseBladeDeg => -150f;
        public static float CockDeg => -10f;            // how much further back it creeps during the hold
        public static float SlamArmDeg => 40f;          // the end of the slam
        public static float SlamBladeDeg => 75f;
        public static float BounceArmDeg => -20f;       // where the fish is kicked back to after it hits a tile
        public static float BounceBladeDeg => -25f;     // the fixed bounce pose; the fish now leans toward the cursor instead (BounceAimBlend), this is what it falls back to
        public static float BounceAimBlend => 1f;       // 0 = always the fixed bounce pose above, 1 = the handle points at the cursor (as it was when the tile was hit)
        public static float BounceAimMinDeg => -40f;   // the handle never goes further up than this ...
        public static float BounceAimMaxDeg => 20f;     // ... or further down than this (so it does not point into the floor)
        public static float AimTiltMaxDeg => 40f;       // how far the swing tilts toward the cursor

        // ---- timing: slow wind-up, hold, fast slam, long recovery (about 58 ticks, vanilla is 35) ----
        public static int GrowTicks => 6;               // the fish appears in the hand at the start of the first swing (a chained swing has it already)
        public static int WindUpTicks => 26;
        public static int HoldTicks => 8;
        public static int SlamTicks => 8;
        public static int RecoverTicks => 22;           // the fish eases back to hanging (a swing that hit nothing)
        public static int BounceTicks => 8;             // after a tile impact: the fish springs back off the tile
        public static int BurpTicks => 10;              // ... holds at the top (the mouth is open and the bubble has just left)
        public static int BounceRecoverTicks => 16;     // ... and eases back to hanging
        public static int PutAwayTicks => 8;            // only when the button was let go: the fish shrinks away and the arm drops
        public static int ArmDropTicks => 6;            // the start of the put-away: the arm eases to hanging, then is the player's own again
        public static float SlamPeak => 0.8f;           // when in the slam the hand is fastest (0..1): higher = a later, harder snap
        public static float MinHitSize => 0.25f;        // smaller than this it can't hit

        // ---- the bend ----
        public static float LagTicks => 6f;             // how far behind the handle the head is
        public static float LagPower => 1f;           // 1 = the delay grows evenly along the fish; higher = the handle half stays stiffer
        public static float MaxBendDeg => 95f;          // the head never bends further than this from the handle
        public static float CurlDeg => 0f;              // not used by the fish
        public static int Segments => 12;               // cross sections of the bent mesh

        // ---- the fish and its swing hit ----
        public static float FishScale => 1f;
        public static float GripOffset => 5f;          // how far up the handle the hand holds it (sprite pixels)
        public static float HitStart => 0.3f;           // the part of the length that hits (0 = hand, 1 = head)
        public static float HitWidth => 30f;
        public static int SweepHitSteps => 6;           // poses tested across one tick's motion
        public static float SwingDamageMultiplier => 1f;
        public static bool ShowHitboxDebug => false;    // magenta = the swing hit can hit, grey = can't, cyan = the part that touches tiles

        // ---- vanilla's Confused on hit (put on by the owner's client) ----
        public static float ConfusedChance => 0.5f;
        public static int ConfusedMinSeconds => 1;
        public static int ConfusedMaxSeconds => 3;

        // ---- tile contact: the head part of the fish enters a solid tile during the slam, once per swing ----
        public static float TileHitFromAlong => 0.55f;  // the head part runs from here to the tip
        public static float TileHitRadius => 9f;        // how wide the head is for the tile test (pixels)
        public static int TileProbeSteps => 10;         // points tested along the head
        public static int TileSweepSteps => 6;          // poses tested across one tick's motion

        // ---- feel ----
        public static float EnemyHitShake => 8f;
        public static float TileShake => 8f;
        public static int TileShakeFrames => 16;
        public static float HitSoundVolume => 0.8f;
        public static float ThudVolume => 0.6f;
        public static int TileDustCount => 12;
        public static float FlingMinSpeed => 12f;       // the head flings purple dust while it moves faster than this (pixels per tick)

        // ---- the trail: wide, from the head toward the middle of the fish ----
        public static float TrailOuterPx => 55f;        // the outer edge sits this far from the base of the fish along the base-to-tip direction (pixels at scale 1), no matter where the tip is
        public static float TrailInner => -0.2f;         // the inner edge, as a fraction of TrailOuterPx (0 = the base)
        public static int TrailSamplesPerTick => 6;
        public static int TrailLifeTicks => 15;
        public static float TrailOpacity => 0.5f;
        public static float TrailWhiteAt => 0.7f;       // how far down the trail (0..1) the purple has turned fully white
        public static int TrailRampTicks => 25;         // the trail starts as a point and widens to full over this many ticks (0 = full width at once; the shared default)

        // ---- the burp: at the top of the bounce the mouth opens and one bubble leaves ----
        public static int MouthLingerTicks => 6;        // the mouth stays open this long after the hold
        public static float MouthForwardPx => 0f;      // the bubble starts this far past the head tip

        public static float BubbleSpeed => 4f;         // the launch speed (px/tick) ...
        public static int BubbleMoveTicks => 140;        // ... which slows to a stop over this many ticks (the bubble then hangs in place)
        public static float BubbleDecelPower => 2f;     // 1 = steady slowing, higher = fast at first, then a long gentle stop (travel = speed * ticks / (power + 1))
        public static int BubbleSafeTicks => 6;         // a tile touch is ignored this long after launch
        public static int BubbleLifeTicks => 100;
        public static int BubbleGrowTicks => 12;       // from BubbleStartScale to full size
        public static float BubbleStartScale => 0.2f;
        public static float BubbleScale => 1.5f;        // full size as a multiple of CursedBubble.png
        public static float BubbleHitRadiusPx => 22f;   // an enemy this close to the center pops it (at full size)
        public static float BubbleLaunchStretch => 0.6f;     // extra stretch at launch that settles ...
        public static int BubbleLaunchSettleTicks => 14;     // ... over this many ticks
        public static float BubbleStretchPerSpeed => 0.04f;  // stretch along the velocity per pixel/tick of speed (squeezed across it, the area stays)
        public static float BubbleStretchMax => 1.5f;
        public static int PopSquashTicks => 6;          // the bubble squashes flat for this many ticks before it pops
        public static float PopSquashAlong => 0.55f;    // the shape it squashes to (along the velocity, across it)
        public static float PopSquashAcross => 1.7f;
        public static float BubbleWobblePx => 0.4f;    // side to side sway, like the Breathing Reed's bubbles: pixels moved per tick at the sway's peak
        public static float BubbleWobbleSpeed => 0.1f;  // how fast it sways (radians per tick)
        public static float BubbleWobbleScale => 0.08f; // the bubble breathes in and out by this much (0.08 = 8%) in time with the sway
        public static float BubbleRise => 0.04f;        // it floats up: upward speed gained per tick ...
        public static float BubbleRiseMax => 0.8f;      // ... up to this speed (px/tick)

        // ---- the pop clouds (gore; the texture is vanilla ChimneySmoke1-3, tinted, no custom art) ----
        public static int PopCloudCount => 14;           // how many clouds
        public static float PopCloudSpawnRadius => 30f; // they start scattered inside this radius around the bubble
        public static float PopCloudSpeed => 3.5f;      // top starting speed (each cloud gets a random share of it)
        public static float PopCloudUpward => 0.4f;     // extra upward push at the start
        public static float PopCloudScaleMin => 0.5f;
        public static float PopCloudScaleMax => 1.4f;
        public static float PopCloudGrowPerTick => 0.02f; // how much each cloud grows every tick
        public static float PopCloudSpinMax => 0.04f;   // random spin per tick (radians), either direction
        public static float PopCloudDrag => 0.95f;      // the speed is multiplied by this every tick
        public static float PopCloudRise => 0.03f;      // upward speed gained per tick
        public static int PopCloudStartAlpha => Main.rand.Next(60, 150);// 60;     // 0 = solid, 255 = invisible
        public static int PopCloudFadePerTick => 3;     // alpha added per tick: with the start alpha above this sets how long they last (255 - start) / this ticks
        public static float PopCloudLightInfluence => 0.3f; // 0 = glows at its own color, 1 = dark where the world is dark
        public static Microsoft.Xna.Framework.Color PopCloudColor => new Microsoft.Xna.Framework.Color(110, 255, 60); // the tint (the vanilla smoke is grey)

        // ---- the pop: a cursed inferno blast (damage numbers) ----
        public static float BlastDamageMultiplier => 0.8f;   // of the swing's damage, once per enemy
        public static float BlastKnockbackMultiplier => 0.5f;
        public static float BlastRadiusPx => 70f;
        public static int BlastHitTicks => 4;           // the blast can hurt for this long
        public static int BlastCloudTicks => 50;        // the cloud of cursed flame dust lingers this long
        public static int BlastDebuffTicks => 20;      // Cursed Inferno on every enemy hit
    }
}