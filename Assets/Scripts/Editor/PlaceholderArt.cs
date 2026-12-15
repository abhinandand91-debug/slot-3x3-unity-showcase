using System.IO;
using UnityEditor;
using UnityEngine;

namespace Slot3x3.EditorTools
{
    /// <summary>
    /// Placeholder art drawn entirely from code (no licensed images). Every sprite the scene builder asks for
    /// lives in <see cref="Folder"/> as a PNG that this class painted. The generated PNGs are committed, so the
    /// layout never changes; delete one and it is drawn again on the next scene build.
    /// </summary>
    public static class PlaceholderArt
    {
        public const string Folder = "Assets/Art/Generated/";

        // size used when a sprite has never been generated before
        private const int DefaultSize = 128;

        // palette: charcoal and teal with amber accents
        private static readonly Color Ink = new Color(0.08f, 0.10f, 0.14f);
        private static readonly Color Slate = new Color(0.16f, 0.20f, 0.27f);
        private static readonly Color Teal = new Color(0.10f, 0.62f, 0.66f);
        private static readonly Color TealLight = new Color(0.30f, 0.85f, 0.88f);
        private static readonly Color Amber = new Color(0.98f, 0.70f, 0.15f);
        private static readonly Color Coral = new Color(0.90f, 0.32f, 0.30f);
        private static readonly Color Green = new Color(0.25f, 0.75f, 0.35f);
        private static readonly Color Paper = new Color(0.90f, 0.92f, 0.95f);

        /// <summary>
        /// Returns the placeholder sprite for a logical art path such as "Assets/Art/Hud/Star GUI.png".
        /// Only the file name matters: it picks the generated PNG and tells <see cref="Draw"/> what to paint.
        /// </summary>
        public static Sprite Resolve(string artPath)
        {
            string file = Path.GetFileName(artPath);

            // slot symbols have their own painter
            if (artPath.Contains("/Symbols/"))
            {
                return SymbolArt.Get(file);
            }

            string path = Folder + file;
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null)
            {
                return existing;
            }

            Debug.LogWarning("Drawing new placeholder " + file + " at the default size of " + DefaultSize + " px");
            return SaveSprite(path, Draw(file.ToLowerInvariant(), DefaultSize, DefaultSize), DefaultSize, DefaultSize, 100f);
        }

        /// <summary>Writes pixels to a PNG and imports it as a single, centred sprite.</summary>
        public static Sprite SaveSprite(string path, Color32[] pixels, int width, int height, float pixelsPerUnit)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>A dark display plate of the given world size (in units at 100 pixels per unit), used behind readouts.</summary>
        public static Sprite Plate(float widthUnits, float heightUnits)
        {
            int width = Mathf.RoundToInt(widthUnits * 100f), height = Mathf.RoundToInt(heightUnits * 100f);
            string path = Folder + "Plate_" + width + "x" + height + ".png";
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null)
            {
                return existing;
            }

            Color32[] pixels = Rounded(width, height, height * 0.3f, 0f, new Color(0.04f, 0.07f, 0.10f), new Color(0.10f, 0.15f, 0.20f), Teal, 4);
            return SaveSprite(path, pixels, width, height, 100f);
        }

        #region what to draw
        private static Color32[] Draw(string file, int width, int height)
        {
            bool hover = file.Contains("hover") || file.Contains("pressed");

            if (file.StartsWith("background"))
            {
                return Gradient(width, height, new Color(0.05f, 0.17f, 0.24f), new Color(0.02f, 0.06f, 0.10f), true);
            }

            if (file.StartsWith("slot machine") && file.Contains("lamps"))
            {
                return MarqueeStrip(width, height);
            }

            if (file.StartsWith("slot machine"))
            {
                return Rounded(width, height, Mathf.Min(width, height) * 0.08f, 0f, Slate, Ink, Teal, 14);
            }

            if (file.StartsWith("machine background"))
            {
                return Rounded(width, height, 30f, 0f, new Color(0.07f, 0.12f, 0.18f), new Color(0.04f, 0.07f, 0.11f), Teal, 4);
            }

            if (file.StartsWith("reel violet"))
            {
                return Rounded(width, height, 40f, 0f, Paper, new Color(0.62f, 0.66f, 0.72f), Slate, 6);
            }

            if (file.StartsWith("reelmask"))
            {
                return Rounded(width, height, 40f, 0f, Color.white, Color.white, Color.white, 0);
            }

            if (file.StartsWith("lamp light pop"))
            {
                return Glow(width, height, new Color(1f, 0.85f, 0.35f));
            }

            if (file.StartsWith("lamp light"))
            {
                return Bulb(width, height);
            }

            if (file.StartsWith("part_star"))
            {
                return Glow(width, height, Color.white);
            }

            if (file.StartsWith("line-circle"))
            {
                return Disc(width, height, Color.white, 0.5f);
            }

            if (file.StartsWith("line.png"))
            {
                return Rounded(width, height, height * 0.5f, 0f, Color.white, Color.white, Color.white, 0);
            }

            if (file.StartsWith("coin spin"))
            {
                return SpinningCoin(width, height, file);
            }

            if (file.StartsWith("coin-bigwin"))
            {
                return Coin(width, height, 1f);
            }

            if (file.StartsWith("win pop up coins fly"))
            {
                return Scatter(width, height);
            }

            if (file.StartsWith("win pop up coins stack"))
            {
                return Stack(width, height);
            }

            if (file.StartsWith("hold button red"))
            {
                return Button(width, height, hover ? new Color(1f, 0.55f, 0.45f) : Coral);
            }

            if (file.StartsWith("line botton"))
            {
                return Rounded(width, height, height * 0.2f, height * 0.24f, Color.Lerp(hover ? TealLight : Teal, Color.white, 0.3f), Color.Lerp(hover ? TealLight : Teal, Color.black, 0.35f), Ink, 3);
            }

            if (file.StartsWith("hold button") || file.StartsWith("machine button"))
            {
                return Button(width, height, hover ? TealLight : Teal);
            }

            if (file.StartsWith("bottom gui plate"))
            {
                return Rounded(width, height, 20f, 0f, Ink, Slate, Teal, 4);
            }

            if (file.StartsWith("progress bar empty"))
            {
                return ProgressSlot(width, height);
            }

            if (file.StartsWith("progress bar fulltrim"))
            {
                return Rounded(width, height, height * 0.4f, 0f, Green, new Color(0.15f, 0.55f, 0.25f), Green, 0);
            }

            if (file.StartsWith("progress bar spot"))
            {
                return Glow(width, height, Color.white);
            }

            if (file.StartsWith("star gui"))
            {
                return Disc(width, height, Amber, 1f);
            }

            if (file.StartsWith("icon chip"))
            {
                return Chip(width, height);
            }

            if (file.StartsWith("button menu"))
            {
                return Menu(width, height, hover: false);
            }

            if (file.StartsWith("button shop") || file.StartsWith("button big") || file.StartsWith("button square"))
            {
                return Button(width, height, hover ? TealLight : Teal);
            }

            if (file.StartsWith("button exit"))
            {
                return ExitButton(width, height, hover);
            }

            if (file.StartsWith("toggle button on"))
            {
                return Toggle(width, height, true);
            }

            if (file.StartsWith("toggle button off"))
            {
                return Toggle(width, height, false);
            }

            if (file.StartsWith("graybkg"))
            {
                return Fill(width, height, new Color(0f, 0f, 0f, 0.8f));
            }

            if (file.StartsWith("round pop up plate"))
            {
                return Rounded(width, height, 80f, 0f, new Color(0.12f, 0.20f, 0.30f), Ink, Amber, 10);
            }

            if (file.StartsWith("pop up"))
            {
                return Rounded(width, height, 40f, 0f, new Color(0.14f, 0.17f, 0.24f), new Color(0.07f, 0.09f, 0.13f), Teal, 8);
            }

            if (file.StartsWith("lamp light pop"))
            {
                return Glow(width, height, new Color(1f, 0.85f, 0.35f));
            }

            // anything unexpected still gets a visible placeholder
            return Rounded(width, height, 12f, 0f, Slate, Ink, Amber, 3);
        }
        #endregion what to draw

        #region drawing primitives
        private static Color32[] Fill(int width, int height, Color color)
        {
            var px = new Color32[width * height];
            for (int index = 0; index < px.Length; index++)
            {
                px[index] = color;
            }

            return px;
        }

        private static Color32[] Gradient(int width, int height, Color top, Color bottom, bool dots)
        {
            var px = new Color32[width * height];
            for (int pixelRow = 0; pixelRow < height; pixelRow++)
            {
                Color row = Color.Lerp(bottom, top, pixelRow / (float)(height - 1));
                for (int column = 0; column < width; column++)
                {
                    px[pixelRow * width + column] = row;
                }
            }
            if (!dots)
            {
                return px;
            }

            // a few soft discs so the backdrop is not flat
            var rng = new System.Random(7);
            for (int index = 0; index < 14; index++)
            {
                float cx = (float)rng.NextDouble() * width, cy = (float)rng.NextDouble() * height, radius = (0.05f + (float)rng.NextDouble() * 0.12f) * height;
                for (int pixelRow = Mathf.Max(0, (int)(cy - radius)); pixelRow < Mathf.Min(height, (int)(cy + radius)); pixelRow++)
                {
                    for (int column = Mathf.Max(0, (int)(cx - radius)); column < Mathf.Min(width, (int)(cx + radius)); column++)
                    {
                        float dist = Vector2.Distance(new Vector2(column, pixelRow), new Vector2(cx, cy)) / radius;
                        if (dist >= 1f)
                        {
                            continue;
                        }

                        Color color = px[pixelRow * width + column];
                        px[pixelRow * width + column] = Color.Lerp(color, new Color(0.15f, 0.45f, 0.55f), 0.18f * (1f - dist));
                    }
                }
            }
            return px;
        }

        /// <summary>Rounded rectangle with a vertical gradient and an optional border; anti-aliased.</summary>
        internal static Color32[] Rounded(int width, int height, float radius, float margin, Color top, Color bottom, Color border, int borderWidth)
        {
            var px = new Color32[width * height];
            radius = Mathf.Min(radius, Mathf.Min(width, height) * 0.5f);
            Vector2 half = new Vector2(width * 0.5f - margin, height * 0.5f - margin);
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    Vector2 position = new Vector2(column + 0.5f - width * 0.5f, row + 0.5f - height * 0.5f);
                    float distance = RoundedBoxDistance(position, half, radius);
                    float alpha = Mathf.Clamp01(0.5f - distance);
                    if (alpha <= 0f)
                    {
                        px[row * width + column] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    Color fill = Color.Lerp(bottom, top, row / (float)(height - 1));
                    if (borderWidth > 0 && distance > -borderWidth)
                    {
                        fill = border;
                    }

                    fill.a = alpha;
                    px[row * width + column] = fill;
                }
            }

            return px;
        }

        private static float RoundedBoxDistance(Vector2 position, Vector2 half, float radius)
        {
            Vector2 vector = new Vector2(Mathf.Abs(position.x), Mathf.Abs(position.y)) - (half - Vector2.one * radius);
            return Vector2.Max(vector, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(vector.x, vector.y), 0f) - radius;
        }

        internal static Color32[] Disc(int width, int height, Color color, float fill)
        {
            var px = new Color32[width * height];
            float radius = Mathf.Min(width, height) * 0.5f * fill;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    float distance = Vector2.Distance(new Vector2(column + 0.5f, row + 0.5f), new Vector2(width * 0.5f, height * 0.5f));
                    Color pixelColor = color;
                    pixelColor.a = Mathf.Clamp01(radius - distance + 0.5f);
                    px[row * width + column] = pixelColor;
                }
            }

            return px;
        }

        internal static Color32[] Glow(int width, int height, Color color)
        {
            var px = new Color32[width * height];
            float radius = Mathf.Min(width, height) * 0.5f;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    float distance = Vector2.Distance(new Vector2(column + 0.5f, row + 0.5f), new Vector2(width * 0.5f, height * 0.5f)) / radius;
                    Color pixelColor = color;
                    pixelColor.a = Mathf.Clamp01(1f - distance) * Mathf.Clamp01(1f - distance) * 1.4f;
                    pixelColor.a = Mathf.Clamp01(pixelColor.a);
                    px[row * width + column] = pixelColor;
                }
            }

            return px;
        }

        /// <summary>A slim dark strip that carries a row of marquee bulbs.</summary>
        private static Color32[] MarqueeStrip(int width, int height)
        {
            var px = new Color32[width * height];
            int barH = Mathf.RoundToInt(height * 0.34f), y0 = (height - barH) / 2 + Mathf.RoundToInt(height * 0.1f); // bulbs sit a little above the centre
            Color32[] bar = Rounded(width, barH, barH * 0.5f, 0f, new Color(0.14f, 0.18f, 0.25f), new Color(0.05f, 0.07f, 0.11f), Amber, 3);
            Blit(px, width, height, bar, width, barH, 0, y0);
            return px;
        }

        /// <summary>A bright marquee bulb: hot core with a soft halo.</summary>
        private static Color32[] Bulb(int width, int height)
        {
            var px = new Color32[width * height];
            float halo = Mathf.Min(width, height) * 0.30f, core = Mathf.Min(width, height) * 0.12f;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    float distance = Vector2.Distance(new Vector2(column + 0.5f, row + 0.5f), new Vector2(width * 0.5f, height * 0.5f));
                    float alpha = distance < core ? 1f : Mathf.Clamp01(1f - (distance - core) / (halo - core)) * 0.55f;
                    Color color = Color.Lerp(new Color(1f, 0.8f, 0.3f), Color.white, distance < core ? 0.7f : 0f);
                    color.a = alpha;
                    px[row * width + column] = color;
                }
            }

            return px;
        }

        private static Color32[] Button(int width, int height, Color baseColor)
        {
            Color top = Color.Lerp(baseColor, Color.white, 0.35f);
            Color bottom = Color.Lerp(baseColor, Color.black, 0.35f);
            return Rounded(width, height, Mathf.Min(width, height) * 0.28f, 3f, top, bottom, Ink, 4);
        }

        private static Color32[] ProgressSlot(int width, int height)
        {
            Color32[] px = Rounded(width, height, height * 0.3f, 0f, Slate, Ink, Teal, 5);
            // light inner slot where the fill bar travels
            DrawRect(px, width, height, 78, height - 107, 470, 58, Paper);
            return px;
        }

        internal static void DrawRect(Color32[] px, int width, int height, int x0, int y0, int rw, int rh, Color color)
        {
            for (int row = Mathf.Max(0, y0); row < Mathf.Min(height, y0 + rh); row++)
            {
                for (int column = Mathf.Max(0, x0); column < Mathf.Min(width, x0 + rw); column++)
                {
                    px[row * width + column] = color;
                }
            }
        }

        private static Color32[] Chip(int width, int height)
        {
            Color32[] px = Disc(width, height, Coral, 1f);
            Color32[] ring = Disc(width, height, Paper, 0.62f);
            for (int index = 0; index < px.Length; index++)
            {
                if (ring[index].a > 0)
                {
                    px[index] = Color32.Lerp(px[index], ring[index], ring[index].a / 255f);
                }
            }

            return px;
        }

        private static Color32[] Menu(int width, int height, bool hover)
        {
            Color32[] px = Button(width, height, hover ? TealLight : Teal);
            for (int bar = 0; bar < 3; bar++)
            {
                DrawRect(px, width, height, (int)(width * 0.3f), (int)(height * 0.3f + bar * height * 0.17f), (int)(width * 0.4f), (int)(height * 0.09f), Paper);
            }

            return px;
        }

        private static Color32[] ExitButton(int width, int height, bool hover)
        {
            Color32[] px = Disc(width, height, hover ? new Color(1f, 0.5f, 0.45f) : Coral, 0.95f);
            // an X from two diagonal strokes
            float thick = width * 0.05f;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    float dx = column - width * 0.5f, dy = row - height * 0.5f;
                    bool inside = Mathf.Abs(dx) < width * 0.22f && Mathf.Abs(dy) < height * 0.22f;
                    if (inside && (Mathf.Abs(dx - dy) < thick || Mathf.Abs(dx + dy) < thick))
                    {
                        px[row * width + column] = Paper;
                    }
                }
            }

            return px;
        }

        private static Color32[] Toggle(int width, int height, bool on)
        {
            Color32[] px = Rounded(width, height, height * 0.45f, 4f, on ? Green : Slate, on ? new Color(0.15f, 0.5f, 0.22f) : Ink, Ink, 4);
            float knobX = on ? width * 0.72f : width * 0.28f;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    if (Vector2.Distance(new Vector2(column, row), new Vector2(knobX, height * 0.5f)) < height * 0.3f)
                    {
                        px[row * width + column] = Paper;
                    }
                }
            }

            return px;
        }

        private static Color32[] Coin(int width, int height, float widthFactor)
        {
            var px = new Color32[width * height];
            float rx = width * 0.5f * widthFactor, ry = height * 0.5f;
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    float nx = (column + 0.5f - width * 0.5f) / Mathf.Max(rx, 1f), ny = (row + 0.5f - height * 0.5f) / ry;
                    float distance = Mathf.Sqrt(nx * nx + ny * ny);
                    if (distance > 1f)
                    {
                        px[row * width + column] = new Color32(0, 0, 0, 0);
                        continue;
                    }
                    Color color = distance > 0.82f ? new Color(0.75f, 0.5f, 0.05f) : Color.Lerp(Amber, new Color(1f, 0.9f, 0.45f), 1f - distance);
                    px[row * width + column] = color;
                }
            }

            return px;
        }

        private static Color32[] SpinningCoin(int width, int height, string file)
        {
            // frame number 1..7 spins the coin through one turn: width follows |cos|
            int frame = int.Parse(Path.GetFileNameWithoutExtension(file).Replace("coin spin ", "")) - 1;
            float factor = Mathf.Max(0.12f, Mathf.Abs(Mathf.Cos(frame / 7f * Mathf.PI)));
            return Coin(width, height, factor);
        }

        private static Color32[] Scatter(int width, int height)
        {
            Color32[] px = new Color32[width * height];
            var rng = new System.Random(3);
            for (int index = 0; index < 9; index++)
            {
                int coinSize = (int)(height * (0.14f + 0.08f * rng.NextDouble()));
                Color32[] coin = Coin(coinSize, coinSize, 1f);
                int ox = (int)(rng.NextDouble() * (width - coinSize)), oy = (int)(rng.NextDouble() * (height - coinSize));
                Blit(px, width, height, coin, coinSize, coinSize, ox, oy);
            }
            return px;
        }

        private static Color32[] Stack(int width, int height)
        {
            Color32[] px = new Color32[width * height];
            int coinSize = (int)(height * 0.6f);
            for (int index = 0; index < 7; index++)
            {
                Blit(px, width, height, Coin(coinSize, coinSize, 1f), coinSize, coinSize, (int)(width * 0.1f + index * (width * 0.8f - coinSize) / 6f), (int)(height * 0.05f + (index % 2) * height * 0.18f));
            }

            return px;
        }

        internal static void Blit(Color32[] dst, int dw, int dh, Color32[] src, int sw, int sh, int ox, int oy)
        {
            for (int row = 0; row < sh; row++)
            {
                for (int column = 0; column < sw; column++)
                {
                    int tx = ox + column, ty = oy + row;
                    if (tx < 0 || ty < 0 || tx >= dw || ty >= dh || src[row * sw + column].a == 0)
                    {
                        continue;
                    }

                    dst[ty * dw + tx] = src[row * sw + column];
                }
            }
        }
        #endregion drawing primitives
    }
}
