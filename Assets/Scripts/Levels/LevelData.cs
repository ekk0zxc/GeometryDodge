using System;
using UnityEngine;

namespace GeometryDodge
{
    /// <summary>The three kinds of enemy movement used in the game.</summary>
    public enum EnemyType
    {
        PingPong, // moves back and forth along a path
        Loop,     // moves around a closed path forever
        Spinner   // balls rotating around a center point
    }

    /// <summary>
    /// Describes one enemy (or, for Spinner, a whole rotating group of enemies).
    /// Positions are in world units: x = grid column, y = -grid row.
    /// </summary>
    [Serializable]
    public class EnemyDefinition
    {
        public EnemyType type;

        // PingPong / Loop
        public Vector2[] points;
        public float speed;           // units per second
        [Range(0f, 1f)]
        public float startOffset;     // 0..1, where along the cycle the enemy starts

        // Spinner
        public Vector2 center;
        public float[] radii;         // one ball per radius on every arm (radius 0 = center ball)
        public int arms = 1;
        public float angularSpeed;    // degrees per second (negative = clockwise)
        public float startAngle;      // degrees

        public static EnemyDefinition PingPong(float speed, float startOffset, params Vector2[] points)
        {
            return new EnemyDefinition { type = EnemyType.PingPong, speed = speed, startOffset = startOffset, points = points };
        }

        public static EnemyDefinition Loop(float speed, float startOffset, params Vector2[] points)
        {
            return new EnemyDefinition { type = EnemyType.Loop, speed = speed, startOffset = startOffset, points = points };
        }

        public static EnemyDefinition Spinner(Vector2 center, int arms, float angularSpeed, float startAngle, params float[] radii)
        {
            return new EnemyDefinition
            {
                type = EnemyType.Spinner, center = center, arms = arms,
                angularSpeed = angularSpeed, startAngle = startAngle, radii = radii
            };
        }
    }

    /// <summary>
    /// All the information needed to build one level.
    /// Grid legend:  # wall   . floor   S start   F finish   K checkpoint   o coin
    /// </summary>
    [Serializable]
    public class LevelData
    {
        public string name;
        public string description;
        public float playerSpeed = 4f;
        public Color accent = Color.white;
        public string[] grid;
        public EnemyDefinition[] enemies;

        public int Width { get { return grid[0].Length; } }
        public int Height { get { return grid.Length; } }

        /// <summary>Character at a grid cell; anything outside the grid counts as wall.</summary>
        public char CellAt(int column, int row)
        {
            if (row < 0 || row >= Height || column < 0 || column >= grid[row].Length) return '#';
            return grid[row][column];
        }

        public int CountCoins()
        {
            int count = 0;
            foreach (string row in grid)
                foreach (char c in row)
                    if (c == 'o') count++;
            return count;
        }

        public int CountEnemies()
        {
            int count = 0;
            foreach (EnemyDefinition e in enemies)
            {
                if (e.type != EnemyType.Spinner) { count++; continue; }
                foreach (float r in e.radii) count += r == 0f ? 1 : e.arms;
            }
            return count;
        }

        public int CountCheckpoints()
        {
            // Checkpoints are groups of touching 'K' cells.
            bool[,] seen = new bool[Width, Height];
            int groups = 0;
            for (int r = 0; r < Height; r++)
                for (int c = 0; c < Width; c++)
                    if (CellAt(c, r) == 'K' && !seen[c, r])
                    {
                        groups++;
                        FloodFill(c, r, 'K', seen, null);
                    }
            return groups;
        }

        /// <summary>Marks all touching cells with the same character. Optionally collects them.</summary>
        public void FloodFill(int startC, int startR, char ch, bool[,] seen, System.Collections.Generic.List<Vector2Int> cells)
        {
            var stack = new System.Collections.Generic.Stack<Vector2Int>();
            stack.Push(new Vector2Int(startC, startR));
            while (stack.Count > 0)
            {
                Vector2Int p = stack.Pop();
                if (CellAt(p.x, p.y) != ch || seen[p.x, p.y]) continue;
                seen[p.x, p.y] = true;
                if (cells != null) cells.Add(p);
                stack.Push(new Vector2Int(p.x + 1, p.y));
                stack.Push(new Vector2Int(p.x - 1, p.y));
                stack.Push(new Vector2Int(p.x, p.y + 1));
                stack.Push(new Vector2Int(p.x, p.y - 1));
            }
        }

        /// <summary>Converts a grid cell to its world position (cell center).</summary>
        public static Vector2 CellToWorld(int column, int row)
        {
            return new Vector2(column, -row);
        }
    }
}
