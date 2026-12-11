using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.ID;

namespace IsmailsWeaponReworks.Common.Umbrella
{
    /// <summary>
    /// Every number of the umbrellas. Both read these; the Tragic Umbrella overrides what differs (TragicUmbrellaTuning).
    /// Times are ticks (60 = one second), lengths are pixels at item scale 1, "across" is the width of the umbrella and
    /// "along" its length (1 = the sprite as drawn).
    /// </summary>
    public class UmbrellaTuning
    {
        // ---------------- DAMAGE ----------------
        public virtual float OpenDamageMult => 1f;          // the opening burst, times the item's damage
        public virtual float OpenKnockbackMult => 2.5f;     // times the item's knockback
        public virtual float DeflectDamageMult => 2f;       // a deflected projectile: times the enemy projectile's own damage number
        public virtual float DeflectMinDamageMult => 1f;    // but never below this times the item's damage

        // ---------------- HITBOX ----------------
        public virtual float CanopyDistance => 32f;         // from the hand along the umbrella to the middle of the canopy
        public virtual float CanopyHalfWidth => 28f;        // half the width of the hit line across the canopy
        public virtual float CanopyThickness => 44f;        // thickness of that line
        public virtual float ShaftThickness => 10f;         // the hit line from the hand to the canopy
        public virtual float HitStartGrow => 0.45f;         // canopy hit width when the expansion starts (1 = full)
        public virtual bool ShowHitboxDebug => false;       // magenta: hit lines, and the hand (grip) point

        // ---------------- TIMING ----------------
        public virtual int AnticipationTicks => 4;          // squash before the canopy pops open
        public virtual int ExpandTicks => 8;                // the pop
        public virtual int ExpandLingerTicks => 3;          // the hit stays live this long after the pop
        public virtual int CloseFlareTicks => 4;            // small flare before folding
        public virtual int CloseFoldTicks => 8;
        public virtual float ReopenUseTimeMult => 1f;       // wait after closing starts, times the item's use time (22)
        public virtual bool DeflectDuringAnticipation => true;

        // ---------------- DURABILITY ----------------
        // Counted as the hit the player would have taken, before defense.
        public virtual int DeflectCapacity => 80;           // deflected damage that breaks it
        public virtual int RepairDelayTicks => 120;         // damaged but not broken: full again this long after the last deflect
        public virtual int BrokenTicks => 180;              // broken: can't be used for this long
        public virtual float BreakShake => 6f;
        public virtual int BreakDustCount => 18;
        public virtual int SmokeEveryTicks => 3;            // puffs (OpenDust) from the broken head
        public virtual int SmokePerPuff => 2;
        public virtual int SputterEveryTicks => 30;         // a twitch of the broken umbrella
        public virtual float SputterKick => 0.14f;

        // ---------------- SLOW FALL ----------------
        public virtual float SlowestFallSpeed => 1.6f;      // aiming straight up (normal max fall is 10)
        public virtual float NoSlowAngleDeg => 85f;         // this far from straight up (or more) = no slowing, fall damage counts
        public virtual float BrakePerTick => 0.9f;          // how fast a fast fall is braked

        // ---------------- DEFLECT ----------------
        public virtual bool DeflectMirrorBounce => true;    // true = angled off the canopy, false = straight back
        public virtual float DeflectSpeedMult => 1.3f;      // these three: only the Tragic tombstone; other projectiles keep their speed
        public virtual float DeflectMinSpeed => 8f;
        public virtual float DeflectMaxSpeed => 22f;
        public virtual int DeflectMaxSize => 160;            // bigger enemy projectiles go through
        public virtual int DeflectedLifeTicks => 240;       // a bounced projectile lives at least this long
        public virtual float DeflectShake => 4f;

        // ---------------- SPRITE ----------------
        // All the PNGs share one canvas, drawn upright (tip up). Points are pixels from the canvas's top-left corner.
        public virtual Vector2 GripPoint => new Vector2(23f, 54f);   // sits in the hand
        public virtual Vector2 HeadPivot => new Vector2(23f, 14f);   // the head squashes and stretches around this point
        public virtual float DrawScale => 1f;

        // ---------------- SQUASH AND STRETCH ----------------
        public virtual float AnticAcross => 1.35f;
        public virtual float AnticAlong => 0.72f;
        public virtual float AnticPullPx => 5f;             // pulled back toward the player
        public virtual float PopStartAcross => 0.45f;
        public virtual float PopStartAlong => 1.4f;
        public virtual float PopOvershoot => 2.4f;          // how far past full size it swings
        public virtual float PopThrustPx => 6f;
        public virtual float FlareAcross => 1.18f;
        public virtual float FlareAlong => 0.84f;
        public virtual float FoldStartAcross => 1.5f;
        public virtual float FoldStartAlong => 0.75f;
        public virtual float SpringStiffness => 0.22f;
        public virtual float SpringDamping => 0.18f;
        public virtual float EquipKick => -0.35f;           // positive squashes, negative stretches
        public virtual float ClosedKick => 0.2f;
        public virtual float OpenedKick => -0.08f;
        public virtual float DeflectKick => 0.4f;
        public virtual float JumpKick => -0.18f;
        public virtual float LandKickPerSpeed => 0.035f;
        public virtual float FlutterAmount => 0.07f;        // canopy flapping while it slows a fall
        public virtual float FlutterRate => 0.55f;
        public virtual float AimStiffness => 0.28f;         // the drawn umbrella swings after the cursor
        public virtual float AimDamping => 0.45f;

        // ---------------- LOOK AND SOUND ----------------
        public virtual SoundStyle OpenSound => new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/Umbrella/UmbrellaOpen");
        public virtual SoundStyle CloseSound => new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/Umbrella/UmbrellaClose");
        public virtual SoundStyle TearSound => new SoundStyle("IsmailsWeaponReworks/Assets/Sounds/FabricTear/FabricTear", 1, 5); // FabricTear1..5
        public virtual int OpenDust => DustID.Cloud;
        public virtual int OpenDustCount => 14;
        public virtual Color SparkColor => new Color(150, 200, 255);
        public virtual Color TrailColor => new Color(170, 215, 255);
        public virtual float TrailWidth => 8f;
        public virtual int TrailLifeTicks => 14;
    }
}