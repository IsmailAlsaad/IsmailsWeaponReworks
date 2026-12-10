using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Content;
using ReLogic.Utilities;
using System;
using System.Diagnostics;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.BreathingReed
{
    /// <summary>
    /// Loops a track for as long as the reed stays in one state: each play starts before the last one ends and the two crossfade.
    /// Every play runs its own callback, so it fades out by itself when blowing stops or the reed is put away. Local, never synced.
    /// </summary>
    public class BreathingReedLoopSound
    {
        readonly string path;
        readonly int state;
        readonly Stopwatch newestAge = new Stopwatch(); // real time: the audio does not slow down when the game does
        SlotId newest;

        public BreathingReedLoopSound(string path, int state)
        {
            this.path = path;
            this.state = state;
        }

        // Called every tick the reed is in this loop's state.
        public void Update(Projectile reed, float volume)
        {
            double length = ModContent.Request<SoundEffect>(path, AssetRequestMode.ImmediateLoad).Value.Duration.TotalSeconds;
            double overlap = Math.Max(0.01, length * MathHelper.Clamp(BreathingReedTuning.LoopOverlapFraction, 0f, 0.5f));
            bool playing = SoundEngine.TryGetActiveSound(newest, out _);
            if (playing && newestAge.Elapsed.TotalSeconds < length - overlap)
                return;

            newest = Play(reed, volume, length, overlap, playing);
            newestAge.Restart();
        }

        SlotId Play(Projectile reed, float volume, double length, double overlap, bool fadeIn)
        {
            int index = reed.whoAmI;
            int identity = reed.identity;
            int owner = reed.owner;
            int type = reed.type;
            float level = 1f;
            Stopwatch age = Stopwatch.StartNew();
            SoundStyle style = new SoundStyle(path) { Volume = volume, MaxInstances = 0 };

            SlotId slot = SoundEngine.PlaySound(style, reed.Center, sound =>
            {
                Projectile p = Main.projectile[index];
                bool mine = p.active && p.type == type && p.owner == owner && p.identity == identity;
                if (mine)
                    sound.Position = p.Center;

                float step = 1f / Math.Max(1f, BreathingReedTuning.BlowFadeSeconds * 60f);
                bool wanted = mine && (int)p.ai[0] == state;
                level = MathHelper.Clamp(level + (wanted ? step : -step), 0f, 1f);

                double time = age.Elapsed.TotalSeconds;
                double edge = (length - time) / overlap;
                if (fadeIn)
                    edge = Math.Min(edge, time / overlap);
                // Equal power curve: the two overlapping plays keep the same loudness together.
                sound.Volume = level * (float)Math.Sin(Math.Clamp(edge, 0.0, 1.0) * MathHelper.PiOver2);
                return level > 0f && time < length;
            });

            // Silent until the first callback, so a fading-in play does not blip at full volume.
            if (fadeIn && SoundEngine.TryGetActiveSound(slot, out ActiveSound started))
            {
                started.Volume = 0f;
                if (started.Sound != null)
                    started.Sound.Volume = 0f;
            }
            return slot;
        }
    }
}