using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace IsmailsWeaponReworks.Common
{
    /// <summary>
    /// Draws one textured quad whose four corners are given freely (world positions), so a piece of cloth can hang from two fixed top corners
    /// while the bottom two corners are moved around by the caller. The texture's top-left maps to topLeft, top-right to topRight and so on;
    /// the quad is two triangles. Uses VineDraw.BeginMesh/EndMesh (the sprite batch is paused for the draw), so call it from a PreDraw/PostDraw
    /// with a running sprite batch. 'color' must be premultiplied (a Color multiplied by an opacity is). Visual only, never synced.
    /// </summary>
    public static class ClothQuad
    {
        static BasicEffect effect;
        static VertexPositionColorTexture[] vertices;

        public static void Draw(Texture2D texture, Vector2 topLeft, Vector2 topRight, Vector2 bottomLeft, Vector2 bottomRight, Color color)
        {
            if (Main.dedServ || texture == null || color.A == 0)
                return;

            GraphicsDevice device = Main.graphics.GraphicsDevice;
            if (effect == null || effect.IsDisposed)
                effect = new BasicEffect(device) { TextureEnabled = true, VertexColorEnabled = true };
            if (vertices == null)
                vertices = new VertexPositionColorTexture[6];

            Vector2 offset = Main.screenPosition;
            VertexPositionColorTexture tl = new VertexPositionColorTexture(new Vector3(topLeft - offset, 0f), color, new Vector2(0f, 0f));
            VertexPositionColorTexture tr = new VertexPositionColorTexture(new Vector3(topRight - offset, 0f), color, new Vector2(1f, 0f));
            VertexPositionColorTexture bl = new VertexPositionColorTexture(new Vector3(bottomLeft - offset, 0f), color, new Vector2(0f, 1f));
            VertexPositionColorTexture br = new VertexPositionColorTexture(new Vector3(bottomRight - offset, 0f), color, new Vector2(1f, 1f));
            vertices[0] = tl;
            vertices[1] = tr;
            vertices[2] = bl;
            vertices[3] = bl;
            vertices[4] = tr;
            vertices[5] = br;

            VineDraw.BeginMesh();
            effect.World = Matrix.Identity;
            effect.View = Main.GameViewMatrix.TransformationMatrix;
            effect.Projection = Matrix.CreateOrthographicOffCenter(0f, Main.screenWidth, Main.screenHeight, 0f, -1f, 1f);
            effect.Texture = texture;
            device.BlendState = BlendState.AlphaBlend;
            device.DepthStencilState = DepthStencilState.None;
            device.RasterizerState = RasterizerState.CullNone;
            device.SamplerStates[0] = SamplerState.PointClamp;
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                device.DrawUserPrimitives(PrimitiveType.TriangleList, vertices, 0, 2);
            }
            VineDraw.EndMesh();
        }
    }
}