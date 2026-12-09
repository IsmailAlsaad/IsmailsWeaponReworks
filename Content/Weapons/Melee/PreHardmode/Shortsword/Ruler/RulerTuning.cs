using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.Ruler
{
    /// <summary>
    /// The tunable numbers of the Ruler (ticks: 60 = 1 second, lengths in pixels at scale 1). Properties instead of fields, so hot reload can
    /// tweak them. The stab is the ore shortswords' (one burst = Stabs stabs, then a cooldown); the ruler's length is 1 bottom + X body
    /// sections + 1 cap, X from MinSections to MaxSections. Every HitsPerSection enemy hits add a section; taking damage breaks BreakSections
    /// off, and each broken section falls as a RulerFragmentProjectile that hurts enemies lying on the ground.
    /// </summary>
    public static class RulerTuning
    {
        // ---- damage ----
        public static float DamageMultiplier => 0.8f;   // per stab (the ore shortswords' number)
        public static float HitWidth => 12f;            // how thick the hit line is (pixels at scale 1; the line runs along the ruler). Does not change what you see
        public static float HitStartScale => 0.1f;      // where along the ruler the hit line starts (0 = the bottom end, 1 = the tip)
        public static float HitLengthScale => 1.1f;       // where it ends (1 = the tip)
        public static bool ShowHitbox => false;         // DEBUG overlay: draws the hit line (red while it can hit, grey otherwise)

        // ---- the burst (vanilla: 4 stabs per use) ----
        public static int Stabs => 0;                   // 0 = endless: the stabs flow into each other for as long as the attack button is held
        public static int WindupTicks => 2;
        public static int ThrustTicks => 2;
        public static int HoldTicks => 1;               // the thrust and the hold are the only damaging ticks
        public static int RecoverTicks => 3;
        public static float PullBack => 0.25f;          // the windup's pull-back, as a fraction of the reach
        public static float EasePower => 2.2f;
        public static int GapTicks => 0;
        public static float SpreadDeg => 8f;           // each stab points up to this far off the cursor, leaning the other way each time
        public static int CooldownTicks => 0;          // after the burst

        // ---- the held ruler ----
        public static float Reach => 12f;               // pixels the ruler is pushed forward at full extension
        public static float RulerScale => 1f;           // draw size (the ruler's length grows with its sections, not with this)
        public static float GripPixels => 10f;           // how much of the ruler sticks out behind the hand (pixels at scale 1), whatever its length

        // ---- art layout (RulerSections.png: 12 wide, cap on top, then one body section, then the bottom) ----
        public static int ArtWidth => 12;
        public static int CapHeight => 6;
        public static int BodyHeight => 8;
        public static int BottomHeight => 6;
        public static Color FallbackEnd => new Color(150, 105, 55);    // drawn while RulerSections.png is missing: the cap and the bottom
        public static Color FallbackBody => new Color(225, 190, 110);  // and the body sections

        // ---- length ----
        public static int StartSections => 2;
        public static int MinSections => 2;
        public static int MaxSections => 30;
        public static int HitsPerSection => 5;          // enemy hits (each enemy once per stab) that add one body section
        public static bool ResetOnDeath => true;        // back to StartSections when the player dies (never saved: also back on rejoin)

        // ---- growing (every machine, visual only) ----
        public static int GrowFlashTicks => 14;         // the new section glows white, fading over this long
        public static float GrowFlashOpacity => 0f;     // the white glow on the new section (0 = none)
        public static float GrowSoundVolume => 1f;
        public static float GrowPitchStart => -0.3f;    // the click gets higher with every section
        public static float GrowPitchStep => 0.07f;
        public static int GrowSparkles => 10;
        public static int GrowChips => 4;

        // ---- breaking (taking damage) ----
        public static int BreakSections => 3;           // sections lost per hit taken (never below MinSections)
        public static bool BreakOnlyWhileHeld => true;  // only while the Ruler is the held item
        public static int BreakChips => 14;
        public static float BreakSoundVolume => 1f;
        public static float BreakSoundPitch => 0f;

        // ---- fragments (RulerFragment.png: FragmentStyles cells of FragmentCellSize x FragmentCellSize side by side) ----
        public static float FragmentDamageMultiplier => 0.5f;   // of the Ruler's damage (with the player's melee bonuses)
        public static float FragmentKnockback => 1f;
        public static int FragmentHitCooldownTicks => 20;       // the same enemy can be hit again after this long
        public static bool FragmentHurtsWhileFalling => true;   // false = only once it has landed
        public static int FragmentLifeTicks => 360;
        public static int FragmentLifeVariance => 120;          // each piece lives FragmentLifeTicks +- this many ticks (random per piece)
        public static int FragmentBlinkTicks => 0;             // it blinks for its last ticks before breaking
        public static int FragmentMaxPerPlayer => 30;           // the oldest breaks when there would be more
        public static int FragmentStyles => 6;
        public static int FragmentCellSize => 16;
        public static int FragmentBoxPx => 12;                  // hitbox (and the tile collision box)
        public static float FragmentLaunchSideMin => 1.5f;      // thrown away from the hit, this fast sideways
        public static float FragmentLaunchSideMax => 3.5f;
        public static float FragmentLaunchUpMin => 3.5f;        // and this fast up
        public static float FragmentLaunchUpMax => 6f;
        public static float FragmentGravity => 0.3f;
        public static float FragmentMaxFallSpeed => 10f;
        public static float FragmentAirDrag => 0.99f;
        public static float FragmentSpin => 0.25f;              // radians per tick in the air
        public static float FragmentBounceDamp => 0.35f;
        public static float FragmentRestSpeed => 2.5f;          // a landing slower than this stops bouncing
        public static float FragmentGroundFriction => 0.8f;
        public static float FragmentSettle => 0.25f;            // on the ground it turns to lie flat by this fraction per tick
        public static int FragmentHitChips => 5;
        public static int FragmentBreakChips => 8;
        public static Color FallbackFragment => new Color(225, 190, 110);   // drawn while RulerFragment.png is missing

        // ---- dust and sounds (vanilla) ----
        public static int ChipDust => DustID.Gold;
        public static int SparkleDust => DustID.Gold;
        public static SoundStyle GrowSound => new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/RulerGrow/RulerGrow", 1, 5);     // RulerGrow1..5
        public static SoundStyle BreakSound => new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/RulerBreak/RulerBreak", 1, 6);   // RulerBreak1..6
        public static SoundStyle FragmentBreakSound => SoundID.Dig;   // a fragment cracking apart at the end of its life (not the RulerBreak files)
        public static float FragmentBreakSoundVolume => 0.5f;
        public static float FragmentBreakSoundPitch => 0.6f;

        // ---- hit look ----
        public static ThrustPalette Palette => new ThrustPalette(Color.White, Color.White * 0.7f, Color.White * 0.4f, -1, -1);   // the tip light only: no trail, no dust
        public static Color FlareColor => new Color(255, 225, 160);

        // ---- highlight (RulerHighlight.png, drawn at the tip on every stab) ----
        public static float HighlightArtAngleDeg => 90f;   // where the art points: 90 = straight up like the ruler sheet, 45 = up-right like ShortswordHighlight.png
        public static float HighlightOffset => -10f;       // its middle sits this many pixels past the tip along the ruler (-3 = the middle of the cap)
        public static int HighlightTicks => 4;            // from the tick the ruler shoots out to nothing
        public static float HighlightFadePower => 1f;
        public static float HighlightScaleStart => 1f;
        public static float HighlightScaleEnd => 1.3f;
        public static Color HighlightColor => Color.White;
        public static float HighlightOpacity => 1f;
        public static bool HighlightAdditive => false;

        public static ThrustChain Chain()
        {
            return new ThrustChain(
                new ThrustTimeline(WindupTicks, ThrustTicks, HoldTicks, RecoverTicks, PullBack, EasePower),
                Stabs, GapTicks, SpreadDeg, CooldownTicks);
        }
    }
}