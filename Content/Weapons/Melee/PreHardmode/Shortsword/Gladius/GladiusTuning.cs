using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>
    /// Every tunable number of the Gladius. The stab itself reads the ore shortswords' numbers (OreShortswordTuning) so it behaves exactly
    /// like them; only the stab count and the tint are its own. Everything else is the ground javelin that every 10th stab calls up.
    /// </summary>
    public static class GladiusTuning
    {
        // ---- the stab ----
        public static int Stabs => OreShortswordTuning.GoldPlatinumStabs;   // stabs per burst (follows the gold/platinum shortswords)
        public static Color Tint => new Color(255, 232, 160);                // the metal color the flare and highlight lean toward

        public static ThrustChain Chain
        {
            get
            {
                return new ThrustChain(
                    new ThrustTimeline(OreShortswordTuning.WindupTicks, OreShortswordTuning.ThrustTicks, OreShortswordTuning.HoldTicks, OreShortswordTuning.RecoverTicks, OreShortswordTuning.PullBack, OreShortswordTuning.EasePower),
                    Stabs, OreShortswordTuning.GapTicks, OreShortswordTuning.SpreadDeg, OreShortswordTuning.CooldownTicks);
            }
        }

        // ---- when a javelin comes ----
        public static int StabsPerJavelin => 10;             // stabs that hit an enemy (one count per stab, however many enemies it hits)
        public static float MaxGroundDistance => 96f;        // pixels below the enemy's feet the ground may be (a flyer higher up gets no javelin; the count stays ready)
        public static float JavelinDamageMultiplier => 2f;   // of the stab's damage; every enemy on the line is hit once
        public static float JavelinKnockback => 4f;
        public static float JavelinHitWidth => 22f;          // thickness of the hit line (pixels)

        // ---- the javelin's timeline (ticks) ----
        public static int FlareTicks => 14;                  // the flare shines on the ground, the javelin waits buried
        public static int RiseTicks => 5;                    // it shoots up out of the ground (the only damaging ticks)
        public static int SettleTicks => 24;                 // it overshoots, bounces and wobbles to a stop
        public static int PlantedTicks => 240;               // it stands in the ground
        public static int SinkTicks => 24;                   // it sinks back and is gone

        // ---- the javelin's shape ----
        public static float JavelinLength => 88f;            // pixels, whatever size the sprite is
        public static float PlantedFraction => 0.65f;        // how much of its length stands above the ground when planted
        public static float Overshoot => 0.12f;              // extra fraction it shoots past that before settling back
        public static float StartBuried => 0.1f;             // how far below the ground its tip waits (fraction of the length)
        public static float RisePower => 3f;                 // higher = a harder start and a longer slow-down
        public static float TiltDeg => 6f;                   // each javelin leans up to this far off straight up (from its seed)
        public static float WobbleDeg => 4f;                 // the sway while it settles
        public static float WobbleCycles => 2.5f;
        public static bool DrawBehindTiles => true;          // true: the ground hides the buried part (enemies draw over it); false: drawn over everything

        // ---- the tip highlight (GladiusJavelinHighlight.png: the javelin sprite's canvas, drawn exactly over it, growing about the tip) ----
        public static int HighlightTicks => 8;
        public static float HighlightFadePower => 1f;
        public static float HighlightScaleStart => 1f;
        public static float HighlightScaleEnd => 1.35f;
        public static float HighlightOpacity => 1f;
        public static float HighlightTint => 0.5f;           // 0 = plain white, 1 = fully the Tint
        public static bool HighlightAdditive => false;

        // ---- the flare on the ground before the stab ----
        public static int FlareLifeTicks => 20;              // a little longer than FlareTicks, so it shrinks away as the javelin shoots up
        public static float FlarePeakScale => 1.1f;
        public static float FlareGrowFraction => 0.7f;
        public static float FlareSpinMin => 0.03f;
        public static float FlareSpinMax => 0.08f;
        public static float FlareOpacity => 1f;
        public static float FlareLight => 0.5f;
        public static int FlareMax => 8;

        // ---- the cloth (GladiusJavelinCloth.png, 10x10) ----
        public static float ClothSize => 20f;                // pixels (width and height): 2x the PNG
        public static float ClothAnchor => 0.35f;            // where it is tied: this fraction of the length down from the tip
        public static int ClothSide => 1;                    // 1 = it hangs off the right of the shaft, -1 = the left
        public static float ClothSpeed => 0.22f;             // radians per tick of the flapping
        public static float ClothFarSpeed => 1.17f;          // the outer bottom corner flaps this much faster than the inner one
        public static float ClothFarPhase => 0.9f;           // and a little out of step
        public static float ClothNearAmplitude => 0.6f;      // the inner bottom corner (next to the shaft) swings this much of the outer one's swing
        public static float ClothWindBias => 0.25f;          // the wind pushes the bottom outward by this fraction of the cloth's size
        public static float ClothIdleAmplitude => 0.25f;     // swing (fraction of the cloth's size) while the javelin stands
        public static float ClothStabAmplitude => 0.9f;      // swing while it shoots up and just after
        public static float ClothDrag => 1.2f;               // the cloth lags below the shaft by this many times the pixels the javelin rose that tick

        // ---- sound and shake ----
        public static float ShakeStrength => 3f;
        public static int ShakeFrames => 12;
        public static int DebrisDust => 10;
    }
}