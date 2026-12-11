using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.MandibleBlade
{
    /// <summary>Every number of the Mandible Blade.</summary>
    public class MandibleBladeTuning
    {
        // Timing (ticks).
        public int ChargeTicks = 60;
        public int SnapTicks = 3;
        public int ShutTicks = 24;

        // Jaws.
        public float OpenAngleDeg = 55f;      // each jaw
        public float TrembleStart = 0.7f;     // charge fraction where the trembling starts
        public float TrembleDeg = 3f;
        public float LoadedJitterDeg = 1.2f;
        public float ShutBounceDeg = 7f;      // the little rebound after the snap
        public int ShutBounceTicks = 8;

        // Art: all three PNGs share one 34x34 canvas. Pixel positions on that canvas.
        public Vector2 GripPoint = new Vector2(3f, 30f);   // where the hand holds it
        public Vector2 HingePoint = new Vector2(11f, 22f); // what the jaws turn around
        public float ArtAngleDeg = -45f;      // where the closed blades point in the PNG (-45 = up right)
        public float DrawScale = 1f;
        public bool HandleOnTop = true;

        // Hinge to tip, for the effects (and the hits of patch MB2).
        public float JawLength = 28f;

        // Charge feedback.
        public int CreakEveryTicksStart = 14;
        public int CreakEveryTicksEnd = 5;
        public int SandEveryTicks = 4;

        public bool ShowHitboxDebug = false;
    }
}