using UnityEngine;

namespace GeometryDodge
{
    /// <summary>Every color used by the game, in one place so the look is easy to tweak.</summary>
    public static class ColorPalette
    {
        // Gameplay
        public static readonly Color Player = new Color(0.94f, 0.22f, 0.24f);
        public static readonly Color PlayerOutline = new Color(0.32f, 0.03f, 0.06f);
        public static readonly Color Enemy = new Color(0.24f, 0.5f, 1f);
        public static readonly Color EnemyOutline = new Color(0.03f, 0.07f, 0.24f);
        public static readonly Color Coin = new Color(1f, 0.85f, 0.12f);
        public static readonly Color CoinOutline = new Color(0.45f, 0.29f, 0f);
        public static readonly Color Zone = new Color(0.36f, 0.84f, 0.47f);
        public static readonly Color Checkpoint = new Color(0.27f, 0.7f, 0.56f);

        // Maze
        public static readonly Color Background = new Color(0.055f, 0.06f, 0.1f);
        public static readonly Color FloorA = new Color(0.15f, 0.16f, 0.235f);
        public static readonly Color FloorB = new Color(0.18f, 0.19f, 0.275f);
        public static readonly Color Border = new Color(0.47f, 0.53f, 0.98f);

        // UI
        public static readonly Color Text = Color.white;
        public static readonly Color TextDim = new Color(1f, 1f, 1f, 0.6f);
        public static readonly Color Panel = new Color(0.1f, 0.11f, 0.17f, 0.97f);
        public static readonly Color PanelLight = new Color(0.16f, 0.17f, 0.26f, 1f);
        public static readonly Color Overlay = new Color(0f, 0f, 0.02f, 0.72f);
        public static readonly Color HudBar = new Color(0.03f, 0.035f, 0.06f, 0.92f);
        public static readonly Color ButtonGreen = new Color(0.25f, 0.72f, 0.4f);
        public static readonly Color ButtonBlue = new Color(0.27f, 0.45f, 0.95f);
        public static readonly Color ButtonRed = new Color(0.88f, 0.27f, 0.3f);
        public static readonly Color ButtonGray = new Color(0.32f, 0.34f, 0.45f);
        public static readonly Color ButtonYellow = new Color(0.95f, 0.72f, 0.15f);
    }
}
