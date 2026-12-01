using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.OreShortswords
{
    /// <summary>
    /// The tunable numbers of the ore shortswords (ticks: 60 = 1 second, lengths in pixels). Properties instead of fields, so hot reload can
    /// tweak them. One burst = StabsOf(metal) stabs of (Windup + Thrust + Hold + Recover) ticks each, then a cooldown. The hit flare, its
    /// tint, the hit sound and the light are the ore BROADSWORDS' (OreSwordTuning), so changing them there changes both weapons.
    /// </summary>
    public static class OreShortswordTuning
    {
        // ---- damage ----
        public static float DamageMultiplier => 0.8f;   // per stab (the Spear's number: balance across 2, 3, 4 and 6 stabs needs testing)
        public static float HitWidth => 22f;            // how thick the hit line is (pixels at scale 1; the line runs from the hilt to the tip). Does not change what you see
        public static float HitStartScale => 0f;        // where along the blade the hit line starts (0 = the hilt, 0.5 = the middle). Does not change what you see
        public static float HitLengthScale => 1f;       // where it ends (1 = the tip, 1.5 = half a blade past it). Does not change what you see
        public static bool ShowHitbox => false;          // DEBUG overlay: draws the hit line (red while it can hit, grey otherwise); set false when done tuning

        // ---- the burst: stabs per metal ----
        public static int CopperTinStabs => 1;
        public static int IronLeadStabs => 2;           // assumed: six metals were listed for eight swords, so iron and lead got 3
        public static int SilverTungstenStabs => 4;
        public static int GoldPlatinumStabs => 6;

        // ---- the burst: timing ----
        public static int WindupTicks => 2;             // the sword is pulled back a little
        public static int ThrustTicks => 2;             // it shoots out
        public static int HoldTicks => 1;               // it stays out (the thrust and the hold are the only damaging ticks)
        public static int RecoverTicks => 3;            // it eases back to the hand
        public static float PullBack => 0.25f;          // the windup's pull-back, as a fraction of the reach
        public static float EasePower => 2.2f;          // higher = a harder start and a longer slow-down
        public static int GapTicks => 0;                // extra pause between two stabs
        public static float SpreadDeg => 12f;           // each stab points up to this far off the cursor, leaning the other way each time
        public static int CooldownTicks => 30;          // after the burst

        // ---- the sword ----
        public static float Reach => 12f;               // pixels the sword is pushed forward at full extension (also how far the stab hits)
        public static float SwordScale => 1.2f;
        public static float GripFraction => 0.13f;      // how much of the blade sticks out behind the hand at rest
        public static float PixelSize => 2f;
        public static ThrustPalette Palette => new ThrustPalette(Color.White, Color.White * 0.7f, Color.White * 0.4f, -1, -1);   // only the faint glow around the sprite and the tip light: no trail, no dust

        // ---- highlight (ShortswordHighlight.png, 32 x 32, white on transparent, drawn like the sword sprites: a diagonal pointing up-right) ----
        public static int HighlightTicks => 10;         // from the tick the sword shoots out to nothing
        public static float HighlightFadePower => 1.5f; // 1 = a straight fade; higher = it stays bright longer, then drops
        public static float HighlightLengthStart => 1f; // length on the first tick, as a fraction of the sword's length
        public static float HighlightLengthEnd => 1f; // length when it has faded out
        public static float HighlightThicknessStart => 1f;   // how thick on the first tick, as a multiple of the PNG's own thickness (your 32 / 32 became 1 / 1: no change over the stab)
        public static float HighlightThicknessEnd => 1f;
        public static float HighlightForward => 0f;   // how the stretch grows: 0 = evenly both ways from the sword's middle, 0.5 = the back end stays, 1 = the tip end stays
        public static float HighlightTint => 0.7f;        // 0 = plain white, 1 = fully the metal's color
        public static float HighlightOpacity => 1f;
        public static bool HighlightAdditive => false;  // false = a normal blend (the PNG's semi-transparent pixels stay semi-transparent); true = additive glow (adds up to white on a bright sword)

        // ---- afterimages (ghosts of the sword laid while it shoots out) ----
        public static bool AfterimagesEnabled => false;
        public static int AfterimageLifeTicks => 8;
        public static float AfterimageOpacity => 0.45f;   // brightest, on the tick it is laid; fades to 0 over its life
        public static float AfterimageTint => 0.6f;       // 0 = the sprite's own look, 1 = fully the metal's color
        public static bool AfterimageAdditive => false;

        public static int StabsOf(int column)
        {
            switch (column)
            {
                case 0:
                case 1: return CopperTinStabs;
                case 2:
                case 3: return IronLeadStabs;
                case 4:
                case 5: return SilverTungstenStabs;
                default: return GoldPlatinumStabs;
            }
        }

        public static ThrustChain Chain(int column)
        {
            return new ThrustChain(
                new ThrustTimeline(WindupTicks, ThrustTicks, HoldTicks, RecoverTicks, PullBack, EasePower),
                StabsOf(column), GapTicks, SpreadDeg, CooldownTicks);
        }
    }
}