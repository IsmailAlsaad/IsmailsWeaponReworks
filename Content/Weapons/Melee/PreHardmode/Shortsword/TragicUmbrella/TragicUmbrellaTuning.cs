using IsmailsWeaponReworks.Common.Umbrella;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Shortsword.TragicUmbrella
{
    /// <summary>What differs from UmbrellaTuning, plus the tombstone. Any other value can be overridden here too.</summary>
    public class TragicUmbrellaTuning : UmbrellaTuning
    {
        // ---------------- DAMAGE ----------------
        public virtual float TombDamageMult => 1.25f;       // on top of the deflect damage
        public virtual int TombPierce => 5;                 // enemy hits before it breaks
        public virtual int TombHitCooldown => 20;
        public virtual float TombShotDamageMult => 1f;      // the tombstone spat on opening, times the item's damage (TombDamageMult applies too)
        public virtual float TombShotChance => 1f / 2f;     // per opening
        public virtual float TombShotSpeed => 14f;
        public override float OpenKnockbackMult => 4f;
        public override int DeflectCapacity => 300;

        // ---------------- HITBOX ----------------
        public override Vector2 GripPoint => new Vector2(28f, 53f);
        public override Vector2 HeadPivot => new Vector2(25f, 14f);
        public virtual int TombSize => 28;

        // ---------------- TOMBSTONE ----------------
        public virtual float TombSpeedMult => 0.8f;
        public virtual float TombLift => 3f;                // upward kick when it is thrown back
        public virtual float TombGravity => 0.35f;
        public virtual float TombMaxFall => 14f;
        public virtual float TombBounce => 0.35f;
        public virtual float TombWallBounce => 0.6f;
        public virtual float TombRollFriction => 0.992f;
        public virtual int TombLifeTicks => 360;

        // ---------------- LOOK ----------------
        public override int OpenDust => DustID.Smoke;
        public override Color SparkColor => new Color(170, 120, 220);
        public override Color TrailColor => new Color(120, 100, 150);
        public override float TrailWidth => 18f;
    }
}