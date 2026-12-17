using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Paints the whole maze (checkered floor, green zones, glowing outline)
    /// into a single texture. One sprite is much cheaper than hundreds of tiles.
    /// </summary>
    public static class MapRenderer
    {
        public const int PixelsPerCell = 32;
        const int BorderPixels = 3;

        public static Texture2D Render(LevelData data)
        {
            int w = data.Width * PixelsPerCell;
            int h = data.Height * PixelsPerCell;
            var pixels = new Color32[w * h];

            for (int py = 0; py < h; py++)
            {
                // Texture rows go bottom-up; grid rows go top-down.
                int row = data.Height - 1 - py / PixelsPerCell;
                int ly = py % PixelsPerCell; // 0 = bottom edge of the cell

                for (int px = 0; px < w; px++)
                {
                    int col = px / PixelsPerCell;
                    int lx = px % PixelsPerCell;
                    pixels[py * w + px] = PixelColor(data, col, row, lx, ly);
                }
            }

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        static bool IsWall(LevelData data, int col, int row)
        {
            return data.CellAt(col, row) == '#';
        }

        static Color32 PixelColor(LevelData data, int col, int row, int lx, int ly)
        {
            char cell = data.CellAt(col, row);
            if (cell == '#') return new Color32(0, 0, 0, 0); // transparent: the dark background shows

            int last = PixelsPerCell - 1;
            bool nearLeft = lx < BorderPixels, nearRight = lx > last - BorderPixels;
            bool nearBottom = ly < BorderPixels, nearTop = ly > last - BorderPixels;

            // Outline where floor meets wall (row - 1 is the cell above).
            bool border =
                (nearLeft && IsWall(data, col - 1, row)) ||
                (nearRight && IsWall(data, col + 1, row)) ||
                (nearTop && IsWall(data, col, row - 1)) ||
                (nearBottom && IsWall(data, col, row + 1)) ||
                (nearLeft && nearTop && IsWall(data, col - 1, row - 1)) ||
                (nearRight && nearTop && IsWall(data, col + 1, row - 1)) ||
                (nearLeft && nearBottom && IsWall(data, col - 1, row + 1)) ||
                (nearRight && nearBottom && IsWall(data, col + 1, row + 1));
            if (border) return ColorPalette.Border;

            bool checker = (col + row) % 2 == 0;
            Color c;
            switch (cell)
            {
                case 'S':
                case 'F':
                    c = ColorPalette.Zone;
                    break;
                case 'K':
                    c = ColorPalette.Checkpoint;
                    break;
                default:
                    return checker ? ColorPalette.FloorA : ColorPalette.FloorB;
            }
            return checker ? c : c * 0.92f + new Color(0f, 0f, 0f, 0.08f);
        }
    }
}
