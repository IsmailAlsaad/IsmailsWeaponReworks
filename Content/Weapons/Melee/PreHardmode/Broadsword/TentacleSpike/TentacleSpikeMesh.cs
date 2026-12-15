using System;
using IsmailsWeaponReworks.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.TentacleSpike
{
    /// <summary>
    /// Draws the diagonal Tentacle.png bent along a spine, as a triangle strip. The art is measured once: where it starts and ends along
    /// the bottom-left to top-right diagonal and how wide it is, so the strip fits it. A padded copy is drawn, so art touching the canvas
    /// edge does not smear. Falls back to the vanilla item sprite while Tentacle.png does not exist. Client only.
    /// </summary>
    public class TentacleSpikeMesh : ModSystem
    {
        static int Pad => 2;
        static float FallbackLength => 60f; // only used where there is no texture to measure

        static readonly PremultipliedTexture art = new PremultipliedTexture(
            "IsmailsWeaponReworks/Content/Weapons/Melee/PreHardmode/Broadsword/TentacleSpike/Tentacle", "Tentacle.png");

        static Texture2D measured;   // the texture the numbers below belong to
        static Texture2D padded;
        static Vector2 start;        // spine start and end, in pixels of the original texture
        static Vector2 end;
        static float halfWidth;
        static BasicEffect effect;
        static VertexPositionColorTexture[] vertices;

        /// <summary>Length of the art along its diagonal, in texture pixels.</summary>
        public static float SpineLength
        {
            get
            {
                if (Main.dedServ)
                    return FallbackLength;
                Prepare();
                return Vector2.Distance(start, end);
            }
        }

        static void Prepare()
        {
            Texture2D source = art.Texture();
            if (source == null)
            {
                Main.instance.LoadItem(ItemID.TentacleSpike);
                source = TextureAssets.Item[ItemID.TentacleSpike].Value;
            }
            if (source == measured && padded != null && !padded.IsDisposed)
                return;

            int width = source.Width;
            int height = source.Height;
            Color[] data = new Color[width * height];
            source.GetData(data);

            Vector2 corner = new Vector2(0f, height);
            Vector2 along = Vector2.Normalize(new Vector2(width, -height));
            Vector2 side = new Vector2(-along.Y, along.X);
            float min = float.MaxValue;
            float max = float.MinValue;
            float wide = 1f;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (data[y * width + x].A == 0)
                        continue;
                    Vector2 offset = new Vector2(x + 0.5f, y + 0.5f) - corner;
                    float a = Vector2.Dot(offset, along);
                    min = Math.Min(min, a);
                    max = Math.Max(max, a);
                    wide = Math.Max(wide, Math.Abs(Vector2.Dot(offset, side)));
                }
            }
            if (max <= min)
            {
                min = 0f;
                max = new Vector2(width, height).Length();
            }
            start = corner + along * min;
            end = corner + along * max;
            halfWidth = wide + 1f;

            int paddedWidth = width + Pad * 2;
            Color[] bigger = new Color[paddedWidth * (height + Pad * 2)];
            for (int y = 0; y < height; y++)
                Array.Copy(data, y * width, bigger, (y + Pad) * paddedWidth + Pad, width);
            padded?.Dispose();
            padded = new Texture2D(Main.graphics.GraphicsDevice, paddedWidth, height + Pad * 2);
            padded.SetData(bigger);
            measured = source;
        }

        /// <summary>
        /// spine: world points from the handle to the tip, evenly spaced. scale: world pixels per texture pixel. mirror: 1 or -1.
        /// Call from a PreDraw with a running sprite batch.
        /// </summary>
        public static void Draw(Vector2[] spine, int count, float scale, float mirror)
        {
            if (Main.dedServ || count < 2 || scale <= 0.01f)
                return;
            Prepare();

            if (vertices == null || vertices.Length < count * 2)
                vertices = new VertexPositionColorTexture[count * 2];

            Vector2 along = Vector2.Normalize(end - start);
            Vector2 side = new Vector2(-along.Y, along.X);
            Vector2 size = new Vector2(padded.Width, padded.Height);
            Vector2 pad = new Vector2(Pad, Pad);

            for (int i = 0; i < count; i++)
            {
                Vector2 tangent = spine[Math.Min(count - 1, i + 1)] - spine[Math.Max(0, i - 1)];
                tangent = tangent.LengthSquared() > 0.0001f ? Vector2.Normalize(tangent) : Vector2.UnitX;
                Vector2 normal = new Vector2(-tangent.Y, tangent.X) * (mirror * halfWidth * scale);
                Vector2 point = Vector2.Lerp(start, end, i / (float)(count - 1));
                Color color = Lighting.GetColor(spine[i].ToTileCoordinates());
                Vector2 screen = spine[i] - Main.screenPosition;
                vertices[i * 2] = new VertexPositionColorTexture(new Vector3(screen + normal, 0f), color, (point + side * halfWidth + pad) / size);
                vertices[i * 2 + 1] = new VertexPositionColorTexture(new Vector3(screen - normal, 0f), color, (point - side * halfWidth + pad) / size);
            }

            GraphicsDevice device = Main.graphics.GraphicsDevice;
            if (effect == null || effect.IsDisposed)
                effect = new BasicEffect(device) { TextureEnabled = true, VertexColorEnabled = true };

            VineDraw.BeginMesh();
            effect.World = Matrix.Identity;
            effect.View = Main.GameViewMatrix.TransformationMatrix;
            effect.Projection = Matrix.CreateOrthographicOffCenter(0f, Main.screenWidth, Main.screenHeight, 0f, -1f, 1f);
            effect.Texture = padded;
            device.BlendState = BlendState.AlphaBlend;
            device.DepthStencilState = DepthStencilState.None;
            device.RasterizerState = RasterizerState.CullNone;
            device.SamplerStates[0] = SamplerState.PointClamp;
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                device.DrawUserPrimitives(PrimitiveType.TriangleStrip, vertices, 0, count * 2 - 2);
            }
            VineDraw.EndMesh();
        }

        public override void Unload()
        {
            Texture2D oldPadded = padded;
            BasicEffect oldEffect = effect;
            padded = null;
            effect = null;
            measured = null;
            art.Dispose();
            if (oldPadded != null || oldEffect != null)
                Main.QueueMainThreadAction(() =>
                {
                    oldPadded?.Dispose();
                    oldEffect?.Dispose();
                });
        }
    }
}