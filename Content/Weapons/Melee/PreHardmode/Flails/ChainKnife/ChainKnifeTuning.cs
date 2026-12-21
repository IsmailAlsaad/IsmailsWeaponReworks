using IsmailsWeaponReworks.Common.Chain;
using Microsoft.Xna.Framework;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Flails.ChainKnife
{
    public static class ChainKnifeTuning
    {
        // ---- idle ----
        public static float IdleChainPx => 30f;        // chain from the hand to the head's center
        public static float IdleArmDeg => 40f;         // the arm while idle (0 = forward, 90 = straight down)
        public static int DrawOutTicks => 12;          // the knife grows out of the hand

        // ---- chain physics ----
        public static float Gravity => 0.45f;
        public static float Damping => 0.975f;
        public static float HandFrame => 0.8f;         // lower = the head trails more while running
        public static float HeadMass => 3f;
        public static int Substeps => 4;
        public static int Iterations => 8;
        public static int LinkBoxPx => 4;
        public static int HeadBoxPx => 8;
        public static float Friction => 0.8f;
        public static float WaterDamping => 0.9f;      // replaces Damping while the head is in liquid
        public static float HeadAirDrag => 0.012f;     // higher = the head trails more when falling and running; 0 = none

        // ---- scraping ----
        public static float ScrapeSpeed => 0.8f;       // the head must slide faster than this (px per tick) to spark
        public static float ScrapeSparksPerPx => 0.22f;
        public static int ScrapeSoundTicks => 8;       // ticks between scrape sounds
        public static float ScrapeSparkLength => 6f;
        public static int ScrapeSparkLifeTicks => 14;
        public static float ScrapeSparkMinSpeed => 1f;
        public static float ScrapeSparkMaxSpeed => 4f;
        public static float ScrapeSparkSpreadDegrees => 60f;
        public static Color ScrapeSparkColor => new Color(255, 170, 60);

        // ---- look ----
        public static float LinkOverlapPx => 0f;       // links are this much shorter than the chain sprite
        public static float HeadRotationDeg => 90f;    // added to the chain direction (the vanilla head sprite points up)
        public static float HeadTurn => 0.35f;         // how fast the head turns to the chain's direction
        public static float HeadScale => 1f;
        public static float ClinkSpeed => 3.5f;        // a tile hit faster than this clinks and sparks

        public static VerletChainSettings Chain(float gravDir, bool wet) => new VerletChainSettings
        {
            Gravity = Gravity,
            Damping = wet ? WaterDamping : Damping,
            HandFrame = HandFrame,
            HeadMass = HeadMass,
            Substeps = Substeps,
            Iterations = Iterations,
            LinkBoxPx = LinkBoxPx,
            HeadBoxPx = HeadBoxPx,
            Friction = Friction,
            GravDir = gravDir,
            HeadAirDrag = wet ? 0f : HeadAirDrag
        };
    }
}