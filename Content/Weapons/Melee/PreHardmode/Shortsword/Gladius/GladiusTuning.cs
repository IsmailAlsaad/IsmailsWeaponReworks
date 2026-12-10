using IsmailsWeaponReworks.Common;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Gladius
{
    /// <summary>
    /// Every tunable number of the Gladius. The stab works like the ore shortswords' and shares their sword
    /// numbers (reach, scale, damage, highlight); its burst timing and the tint are its own. Everything else is the ground javelin that every 10th stab calls up.
    /// </summary>
    public static class GladiusTuning
    {
        // ---- the burst ----
        public static int Stabs => 0;                   // 0 = endless: the stabs flow into each other for as long as the attack button is held
        public static int WindupTicks => 2;
        public static int ThrustTicks => 4;
        public static int HoldTicks => 1;               // the thrust and the hold are the only damaging ticks
        public static int RecoverTicks => 0;
        public static float StabDistance => 10f;        // pixels the sword is pushed forward at full stab (the hit line goes with it)
        public static float RetractDistance => 5f;      // pixels it is pulled back behind its rest position before each stab
        public static float PullBack => RetractDistance / System.Math.Max(0.01f, StabDistance);   // what the stab timeline reads
        public static float EasePower => 2.2f;
        public static int GapTicks => 0;
        public static float SpreadDeg => 8f;           // each stab points up to this far off the cursor, leaning the other way each time
        public static int CooldownTicks => 0;          // after the burst

        // ---- the sword's hitbox (a line along the blade; changes nothing you see) ----
        public static float HitWidth => 16f;            // thickness in pixels (at scale 1)
        public static float HitStart => 0f;             // where it starts along the blade: 0 = the hilt, 0.5 = the middle
        public static float HitEnd => 1.2f;             // where it ends: 1 = the tip, 1.5 = half a blade past it
        public static bool ShowHitbox => false;         // DEBUG: draws the line (red while it can hit)

        public static Color Tint => new Color(255, 232, 160);                // the metal color the flare and highlight lean toward

        public static ThrustChain Chain
        {
            get
            {
                return new ThrustChain(
                    new ThrustTimeline(WindupTicks, ThrustTicks, HoldTicks, RecoverTicks, PullBack, EasePower),
                    Stabs, GapTicks, SpreadDeg, CooldownTicks);
            }
        }

        // ---- when a javelin comes ----
        public static int StabsPerJavelin => 10;             // stabs that hit an enemy (one count per stab, however many enemies it hits)
        public static float MaxGroundDistance => 96f;        // pixels below the enemy's feet the ground may be (a flyer higher up gets no javelin; the count stays ready)
        public static float JavelinDamageMultiplier => 2f;   // of the stab's damage; every enemy on the line is hit once
        public static float JavelinKnockback => 4f;
        public static float JavelinHitWidth => 22f;          // thickness of the hit line (pixels)

        // ---- the javelin's timeline (ticks) ----
        public static int FirstStabDelayTicks => 8;          // it waits buried this long before the first stab
        public static int RiseTicks => 5;                    // it shoots up out of the ground (the only damaging ticks)
        public static int SettleTicks => 24;                 // it overshoots, bounces and wobbles to a stop
        public static int LifeTicks => 300;                  // after this it stops re-stabbing and sinks away
        public static int SinkTicks => 24;                   // it sinks back and is gone

        // ---- stabbing again while an enemy is near ----
        public static float NearbyRange => 20f;              // pixels left and right of the javelin
        public static float NearbyHeight => 60f;             // pixels above the ground
        public static int RestabDelayTicks => 10;            // it stands at least this long between stabs
        public static int RetractTicks => 8;                 // going back into the ground
        public static int BuriedTicks => 6;                  // the pause underground
        public static float RestabShakeStrength => 1f;       // the first stab uses ShakeStrength

        // ---- the javelin's shape ----
        public static float JavelinLength => 88f;            // pixels, whatever size the sprite is
        public static float PlantedFraction => 0.65f;        // how much of its length stands above the ground when planted
        public static float Overshoot => 0.12f;              // extra fraction it shoots past that before settling back
        public static float StartBuried => 0.1f;             // how far below the ground its tip waits (fraction of the length)
        public static float RetractedFraction => 0.4f;      // how much of it stays above ground when it retracts to stab again (0 = just under, PlantedFraction = no retract)
        public static float RisePower => 3f;                 // higher = a harder start and a longer slow-down
        public static float TiltDeg => 6f;                   // each javelin leans up to this far off straight up (from its seed)
        public static float LeanDeg => 8f;                   // added lean, mirrored by side: positive = tip leans away from the player, negative = toward, 0 = none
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

        // ---- the flares (the hit flare uses these too; the tip flare has its own motion below) ----
        public static int FlareLifeTicks => 20;
        public static float FlarePeakScale => 1.1f;
        public static float FlareGrowFraction => 0.7f;       // hit flare only
        public static float FlareSpinMin => 0.03f;           // hit flare only
        public static float FlareSpinMax => 0.08f;           // hit flare only
        public static float FlareOpacity => 1f;
        public static float FlareLight => 0.5f;
        public static int FlareMax => 8;
        public static bool JavelinHitFlare => false;         // a second flare where the javelin hits an enemy

        // ---- the tip flare (rides the javelin's tip on every stab): grows from nothing, turns a little, fades while still growing ----
        public static float TipFlarePeakScale => 1.4f;       // its size on the last tick
        public static float TipFlareGrowPower => 1.3f;       // 1 = steady growth; higher = faster at the start, slower at the end
        public static float TipFlareFadeStart => 0.4f;       // fraction of the life where the fade begins
        public static float TipFlareSpinMin => 0.015f;       // radians per tick
        public static float TipFlareSpinMax => 0.025f;

        // ---- the cloth (GladiusJavelinCloth.png, 10x10) ----
        public static float ClothSize => 12f;                // pixels (width and height): 2x the PNG
        public static float ClothAnchor => 0.397f;            // where it is tied: this fraction of the length down from the tip
        public static int ClothSide => 0;                    // 1 = it hangs off the right of the shaft, -1 = the left
        public static float ClothSpeed => 0.22f;             // radians per tick of the flapping
        public static float ClothFarSpeed => 1.17f;          // the outer bottom corner flaps this much faster than the inner one
        public static float ClothFarPhase => 0.9f;           // and a little out of step
        public static float ClothNearAmplitude => 0.6f;      // the inner bottom corner (next to the shaft) swings this much of the outer one's swing
        public static float ClothWindBias => 0.25f;          // the wind pushes the bottom outward by this fraction of the cloth's size
        public static float ClothIdleAmplitude => 0.25f;     // swing (fraction of the cloth's size) while the javelin stands
        public static float ClothStabAmplitude => 0.9f;      // swing while it shoots up and just after
        public static float ClothDrag => 1.2f;               // the cloth lags below the shaft by this many times the pixels the javelin rose that tick

        // ---- sound and shake ----
        public static float ShakeStrength => 1f;
        public static int ShakeFrames => 12;
        public static int DebrisDust => 4;
    }
}