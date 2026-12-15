using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// Draws a diagonal sprite bent along a spine, as a triangle strip. The art is measured once: where it starts and ends along the
    /// bottom-left to top-right diagonal and how wide it is, so the strip fits it. A padded copy is drawn, so art touching the canvas
    /// edge does not smear. Falls back to the vanilla item sprite while the PNG does not exist. Client only.
    /// Extracted from the Tentacle Spike's mesh when the Purple Clubberfish needed the same thing. One instance per sprite: the owner
    /// (a ModSystem) calls Dispose from its Unload.
    /// </summary>
    public class BentSpriteMesh
    {
        int Pad => 2;
        float FallbackLength => 60f; // only used where there is no texture to measure

        readonly PremultipliedTexture art;
        readonly int fallbackItem;

        Texture2D measured;   // the texture the numbers below belong to
        Texture2D padded;
        Vector2 start;        // spine start and end, in pixels of the original texture
        Vector2 end;
        float halfWidth;
        BasicEffect effect;
        VertexPositionColorTexture[] vertices;

        /// <param name="artPath">The asset path without ".png" ("IsmailsWeaponReworks/Content/...").</param>
        /// <param name="artFile">The file name used in the log line ("Tentacle.png").</param>
        /// <param name="fallbackItem">The vanilla item whose sprite is used until the PNG exists.</param>
        public BentSpriteMesh(string artPath, string artFile, int fallbackItem)
        {
            art = new PremultipliedTexture(artPath, artFile);
            this.fallbackItem = fallbackItem;
        }

        /// <summary>Length of the art along its diagonal, in texture pixels.</summary>
        public float SpineLength
        {
            get
            {
                if (Main.dedServ)
                    return FallbackLength;
                Prepare();
                return Vector2.Distance(start, end);
            }
        }

        void Prepare()
        {
            Texture2D source = art.Texture();
            if (source == null)
            {
                Main.instance.LoadItem(fallbackItem);
                source = TextureAssets.Item[fallbackItem].Value;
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
        public void Draw(Vector2[] spine, int count, float scale, float mirror)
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

        /// <summary>Drops the textures and the effect (disposed on the main thread). Call from the owner's Unload.</summary>
        public void Dispose()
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