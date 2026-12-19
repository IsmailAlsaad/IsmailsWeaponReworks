using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.Flymeal
{
    /// <summary>
    /// Every tunable number of the Flymeal rework in one place (ticks: 60 = 1 second). Properties instead of fields, so hot reload can tweak
    /// them. Swing arm angles are for a player facing right and RELATIVE TO THE AIM (the direction to the cursor when the swing starts):
    /// 0 = at the cursor, negative = above it, positive = below it.
    /// </summary>
    public static class FlymealTuning
    {
        // ---- sword ----
        // The swing itself (the arm, the chained chops, the idle pose, the hit line, the blade length) is exactly the wooden / ore swords':
        // FlymealBladeTune forwards it to WoodenSwordTuning. Only what is below belongs to the Flymeal.
        public static float GripOffset => 5f;         // where the hand holds the sword: pixels back along the blade from the hilt (visual only; positive slides the sword back through the hand, negative pushes it forward), at scale 1
        public static float GripSideOffset => 0f;     // sideways: positive slides the sprite toward the lower side of the blade, negative toward the upper side (visual only)

        // ---- stinky ----
        public static int StinkAddTicks => 120;       // every hit adds this much to the Stinky debuff's remaining time (2 seconds)
        public static int StinkCapTicks => 1200;      // the stacking never takes the remaining time above this (20 seconds)

        // ---- damage (stinkbug stings) ----
        public static float StingDamageFraction => 0.25f; // a sting does this fraction of the swing's damage (no knockback; never to town NPCs)

        // ---- stinkbug swarm (the owner's FlymealPlayer times the spawns) ----
        public static int StinkbugNpcId => 669;       // the vanilla Stinkbug critter: its sprite sheet is the bugs' art (Images/NPC_669)
        public static int BugFirstTicks => 90;        // the first bug comes this long after Stinky starts on an enemy
        public static int BugEveryTicks => 120;       // then one more this often while Stinky stays active
        public static int BugMaxPerEnemy => 3;
        public static int BugMaxPerPlayer => 30;
        public static int StinkGraceTicks => 120;     // a target whose Stinky never showed up (immune, or the buff is still in flight) is dropped after this long
        public static int StingMinTicks => 60;        // a bug stings every random StingMinTicks..StingMaxTicks
        public static int StingMaxTicks => 180;

        // ---- stinkbug hitbox / size ----
        public static int BugSize => 12;              // the projectile's square hitbox in pixels (it never hits anything; this is only its size)
        public static bool ShowBugDebug => false;     // magenta overlay on the bug's hitbox

        // ---- stinkbug hover (the Bee Keeper's wander, over the enemy's head) ----
        public static float BugHoverHeight => 26f;    // the middle of the swarm, above the enemy's top
        public static float BugRadiusScale => 0.6f;   // how far sideways a bug wanders, as a fraction of the enemy's width ...
        public static float BugRadiusMinX => 16f;     // ... but never less than this
        public static float BugRadiusMaxX => 46f;     // ... and never more than this
        public static float BugRadiusY => 12f;
        public static float BugFlutterSpeed => 0.05f; // radians per tick of the wander
        public static float BugLerp => 0.04f;         // each tick a bug closes this fraction of the way to its wander point (a lerp in world coordinates: nothing glues it to the enemy)
        public static float BugReturnLerp => 0.3f;    // the same, right after a sting (it hurries back up) ...
        public static float BugReturnSpeed => 16f;    // ... with this fastest step per tick ...
        public static int BugReturnTicks => 12;       // ... for this many ticks
        public static int BugSwitchCheckTicks => 15;  // how often a bug looks for a closer stinky enemy
        public static float BugSwitchMargin => 48f;   // the other enemy must be this much closer than the one it hovers over (stops flip-flopping)
        public static float BugMaxSpeed => 8f;
        public static float BugBuzzJitter => 0.3f;    // random shake added to the velocity
        public static float BugSnapDistance => 700f;  // a bug further away than this jumps back to its enemy
        public static float BugSpawnHeight => 120f;   // a new bug starts this far above the enemy's top and floats down to it

        // ---- stinkbug look ----
        public static float BugScale => 0.8f;
        public static int BugFadeInTicks => 30;       // a new bug fades in over this long
        public static int BugFlapTicks => 3;          // ticks per wing frame
        public static int BugFrames => 8;             // frames in the vanilla sheet (26x20 each, stacked)
        public static int BugFlyFrameStart => 4;      // the flying state is this frame and the ones below it
        public static bool BugSpriteFacesRight => false; // the vanilla critter sprite faces left: flip this if the bugs fly backwards
        public static int BugLeaveTicks => 40;       // a leaving bug shrinks, fades and rises for this long, then is gone
        public static float BugLeaveRise => 0.25f;
        public static float BugLeaveDrift => 0.15f;
        public static float StingDiveLerp => 0.3f;    // the dive closes this fraction of the distance to the enemy's center per tick ...
        public static float StingDiveMinSpeed => 6f;  // ... but at least this many pixels per tick ...
        public static float StingDiveSpeed => 24f;    // ... and at most this many
        public static float StingContactDistance => 10f; // the jab lands when the bug is this close to the center
        public static int StingDiveMaxTicks => 14;    // the jab lands at the latest after this many ticks of diving
        public static int BugFumeOneIn => 40;         // each tick a hovering bug lets off a wisp of fumes with this one-in chance

        // ---- stinky blade edge (fumes drift up off the blade of the held Flymeal) ----
        public static float EdgeStinkChance => 0.12f; // per tick (60 ticks = 1 second)
        public static float EdgeStinkStrikeBoost => 1.8f; // times this while the blade is cutting
        public static float EdgeStinkFrom => 0.3f;    // wisps start this far along the blade (0 = the hand, 1 = the tip) ...
        public static float EdgeStinkSpread => 4f;    // ... and this many pixels off the line
        public static float EdgeStinkRiseMin => 0.4f; // upward speed of a wisp
        public static float EdgeStinkRiseMax => 1.1f;
        public static float EdgeStinkScaleMin => 0.7f;
        public static float EdgeStinkScaleMax => 1.1f;

        // ---- fart cloud (a stinky enemy died: a no-damage cloud that spreads Stinky) ----
        public static int CloudStinkTicks => 300;     // +5 s of Stinky on every other enemy inside
        public static float CloudRadiusPx => 40f;     // the circle that spreads it: 80 px = about 5 tiles wide
        public static int CloudApplyTicks => 30;      // an enemy that is inside during these first ticks gets it (once each)
        public static int CloudTicks => 60;           // the cloud lingers this long
        public static bool CloudAffectsTownNpcs => false; // town NPCs are left alone (critters always are)

        // ---- fart cloud look (the Purple Clubberfish pop in green and yellow) ----
        public static int CloudRingCount => 22;       // dust in the ring that flies out when the cloud appears
        public static int CloudGoreCount => 10;       // smoke clouds
        public static float CloudGoreSpawnRadius => 18f; // they start scattered inside this radius
        public static float CloudGoreSpeed => 2.5f;   // top starting speed (each cloud gets a random share of it)
        public static float CloudGoreUpward => 0.4f;  // extra upward push at the start
        public static float CloudGoreScaleMin => 0.5f;
        public static float CloudGoreScaleMax => 1.2f;
        public static float CloudGoreGrowPerTick => 0.02f; // how much each cloud grows every tick
        public static float CloudGoreSpinMax => 0.04f;     // random spin per tick (radians), either direction
        public static float CloudGoreDrag => 0.95f;   // the speed is multiplied by this every tick
        public static float CloudGoreRise => 0.03f;   // upward speed gained per tick
        public static int CloudGoreStartAlpha => Terraria.Main.rand.Next(60, 150); // 0 = solid, 255 = invisible
        public static int CloudGoreFadePerTick => 3;  // alpha added per tick: with the start alpha above this sets how long they last
        public static float CloudGoreLightInfluence => 0.3f; // 0 = glows at its own color, 1 = dark where the world is dark
        public static Color CloudGoreColor => new Color(197, 234, 211); // the tint (the vanilla smoke is grey): a yellow-green

        // ---- town NPCs (vanilla's Flymeal rules: 2x, and 4x on the Nurse to beat her self-healing) ----
        public static float TownDamageMultiplier => 2f;
        public static float NurseDamageMultiplier => 4f;

        // ---- swing trail geometry (the ore swords' numbers) ----
        public static int TrailSamplesPerTick => 8;   // trail points laid per tick
        public static float TrailLagTicks => 0.4f;    // how many ticks the trail runs BEHIND the sprite (0 = exactly on it)
        public static float TrailOuter => 0.9f;       // the outer edge of the fan, as a fraction of the blade length (1 = the tip)
        public static float TrailInnerLow => 0.7f;    // fully expanded, the fan reaches down the blade to this fraction of its length
        public static float TrailInnerHigh => 0.2f;   // (only a charged blade uses this one; the Flymeal has no charge)
        public static float TrailExpandBy => 0.8f;    // the fan has fully expanded this far into the strike (0..1)

        // ---- swing trail look ----
        public static float PixelSize => 2f;
        public static int TrailLifeTicks => 12;
        public static float TailLifeScale => 0.45f;   // the first point of a swing's trail lives this fraction as long as the last one
        public static int TrailRails => 6;            // parallel pixel lines that fill the fan
        public static float TrailOpacity => 0.28f;    // faint
        public static Color CoreColor => new Color(225, 255, 150, 0);
        public static Color MidColor => new Color(150, 205, 55, 0);
        public static Color DeepColor => new Color(80, 120, 30, 0);
        public static Color SmokeColor => new Color(110, 150, 60);
        public static float SwingLight => 0.6f;       // brightness of the green light at the blade tip while swinging

        // ---- hit ----
        public static float HitShake => 2f;           // camera punch on every hit (the blade scales it by 0.6 without a charge)
    }
}