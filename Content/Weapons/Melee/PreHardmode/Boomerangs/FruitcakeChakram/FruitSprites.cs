using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Broadsword.CandyCaneSword;

namespace IsmailsWeaponReworks.Content.Weapons.Melee.PreHardmode.Boomerangs.FruitcakeChakram
{
    /// <summary>
    /// The fruits a Fruitcake Chakram candy can look like: the vanilla fruit item textures, drawn as they are. A candy is in "fruit mode" when its
    /// ai[1] (the style) is StyleBase or more; ai[1] - StyleBase is the index into this list. The fruit has nothing to do with the candy's kind (red,
    /// green, blue, yellow): the owner rolls both separately and every machine draws the same fruit from the spawn data.
    /// The list is built from the ItemID NAMES below the first time it is needed; a name this tModLoader does not know is skipped.
    /// </summary>
    public static class FruitSprites
    {
        static readonly string[] Names =
        {
            "Apple", "Apricot", "Banana", "BlackCurrant", "BloodOrange", "Cherry", "Coconut", "Dragonfruit", "Elderberry",
            "Grapefruit", "Lemon", "Mango", "Peach", "Pineapple", "Plum", "Pomegranate", "Rambutan", "Starfruit"
        };

        static int[] ids;

        /// <summary>A candy whose style (ai[1]) is this or more is drawn as a fruit.</summary>
        public static int StyleBase => 100;

        static int[] Ids
        {
            get
            {
                if (ids == null)
                {
                    System.Collections.Generic.List<int> found = new System.Collections.Generic.List<int>();
                    foreach (string name in Names)
                    {
                        if (ItemID.Search.TryGetId(name, out int id))
                            found.Add(id);
                    }
                    ids = found.ToArray();
                }
                return ids;
            }
        }

        /// <summary>Owner's client: a random fruit for a new candy (0 .. Count - 1).</summary>
        public static int RandomIndex()
        {
            int count = Ids.Length;
            return count > 0 ? Main.rand.Next(count) : 0;
        }

        // Every machine, from the candy's PreDraw. 'scale' is the candy's pop-in scale.
        public static void Draw(int index, CandyKind kind, Vector2 position, float rotation, Color color, float scale)
        {
            int[] list = Ids;
            if (list.Length == 0)
            {
                // No fruit name was recognized: a plain square rather than nothing.
                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, position, new Rectangle(0, 0, 1, 1), color, rotation, new Vector2(0.5f), new Vector2(14f * scale), SpriteEffects.None, 0f);
                return;
            }

            int id = list[Math.Abs(index) % list.Length];
            Main.instance.LoadItem(id);
            Texture2D texture = TextureAssets.Item[id].Value;
            Rectangle source = new Rectangle(0, 0, texture.Width, texture.Height / Math.Max(1, FruitcakeChakramTuning.FruitFrameCount)); // the topmost cell
            Vector2 origin = source.Size() / 2f;
            float size = FruitcakeChakramTuning.FruitDrawScale * scale;

            // The halo: the same fruit cell twice, bigger, in the candy kind's color, with alpha 0 so it is added to what is behind it (a soft glow). The fruit itself is drawn on top, untouched.
            if (FruitcakeChakramTuning.HaloEnabled)
            {
                Color glow = CandyKinds.Tint(kind) with { A = 0 };
                float outer = FruitcakeChakramTuning.HaloScale;
                float inner = (1f + outer) * 0.5f;
                Main.spriteBatch.Draw(texture, position, source, glow * (FruitcakeChakramTuning.HaloOpacity * 0.6f), rotation, origin, size * outer, SpriteEffects.None, 0f);
                Main.spriteBatch.Draw(texture, position, source, glow * FruitcakeChakramTuning.HaloOpacity, rotation, origin, size * inner, SpriteEffects.None, 0f);
            }

            Main.spriteBatch.Draw(texture, position, source, color, rotation, origin, size, SpriteEffects.None, 0f);
        }
    }
}