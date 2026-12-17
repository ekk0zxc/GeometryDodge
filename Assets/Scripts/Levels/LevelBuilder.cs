using System.Collections.Generic;
using UnityEngine;

namespace GeometryDodge
{
    /// <summary>What LevelBuilder hands back to the LevelManager.</summary>
    public class BuiltLevel
    {
        public PlayerController player;
        public Vector2 spawnPoint;
        public List<Coin> coins = new List<Coin>();
        public List<Checkpoint> checkpoints = new List<Checkpoint>();
        public Rect bounds;
    }

    /// <summary>
    /// Turns a LevelData grid into GameObjects: the maze picture, wall colliders,
    /// zones, coins, enemies and the player.
    /// </summary>
    public static class LevelBuilder
    {
        // Sizes in world units (1 unit = 1 grid cell)
        public const float PlayerSize = 0.6f;
        public const float EnemyDiameter = 0.5f;
        public const float CoinDiameter = 0.36f;

        // Sorting orders (higher = drawn on top)
        const int OrderMap = 0, OrderHighlight = 1, OrderCoin = 5, OrderPlayer = 10, OrderEnemy = 12;

        static PhysicsMaterial2D frictionless;

        public static BuiltLevel Build(LevelData data, Transform root)
        {
            var result = new BuiltLevel();
            result.bounds = new Rect(-0.5f, -(data.Height - 0.5f), data.Width, data.Height);

            BuildMapPicture(data, root);
            BuildWalls(data, root);
            result.spawnPoint = BuildStartZone(data);
            BuildFinishZone(data, root);
            BuildCheckpoints(data, root, result.checkpoints);
            BuildCoins(data, root, result.coins);
            BuildEnemies(data, root);
            result.player = BuildPlayer(data, root, result.spawnPoint);
            return result;
        }

        // ---------- Maze picture ----------

        static void BuildMapPicture(LevelData data, Transform root)
        {
            Texture2D tex = MapRenderer.Render(data);
            float ppu = MapRenderer.PixelsPerCell;
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero, ppu);

            var go = new GameObject("Maze");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(-0.5f, -(data.Height - 0.5f), 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = OrderMap;
        }

        // ---------- Walls ----------

        /// <summary>
        /// Creates one box collider per horizontal run of wall cells and merges
        /// them with a CompositeCollider2D so the player slides smoothly along walls.
        /// </summary>
        static void BuildWalls(LevelData data, Transform root)
        {
            var walls = new GameObject("Walls");
            walls.transform.SetParent(root, false);
            var body = walls.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            var composite = walls.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Outlines;
            composite.generationType = CompositeCollider2D.GenerationType.Manual;

            for (int r = 0; r < data.Height; r++)
            {
                int c = 0;
                while (c < data.Width)
                {
                    if (data.CellAt(c, r) != '#') { c++; continue; }
                    int start = c;
                    while (c < data.Width && data.CellAt(c, r) == '#') c++;
                    int length = c - start;

                    var box = walls.AddComponent<BoxCollider2D>();
                    // Slightly taller than 1 so rows overlap and merge into one shape.
                    box.size = new Vector2(length, 1.02f);
                    box.offset = new Vector2(start + (length - 1) / 2f, -r);
#if UNITY_6000_0_OR_NEWER
                    box.compositeOperation = Collider2D.CompositeOperation.Merge;
#else
                    box.usedByComposite = true;
#endif
                }
            }
            composite.GenerateGeometry();
        }

        // ---------- Zones ----------

        static Vector2 BuildStartZone(LevelData data)
        {
            Vector2 sum = Vector2.zero;
            int count = 0;
            for (int r = 0; r < data.Height; r++)
                for (int c = 0; c < data.Width; c++)
                    if (data.CellAt(c, r) == 'S') { sum += LevelData.CellToWorld(c, r); count++; }
            if (count == 0)
            {
                Debug.LogError("Level '" + data.name + "' has no start zone (S).");
                return Vector2.zero;
            }
            return sum / count;
        }

        static void AddCellTrigger(GameObject go, Vector2 worldPos, float size)
        {
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(size, size);
            box.offset = worldPos;
        }

        static void BuildFinishZone(LevelData data, Transform root)
        {
            var go = new GameObject("Finish");
            go.transform.SetParent(root, false);
            for (int r = 0; r < data.Height; r++)
                for (int c = 0; c < data.Width; c++)
                    if (data.CellAt(c, r) == 'F') AddCellTrigger(go, LevelData.CellToWorld(c, r), 0.9f);
            go.AddComponent<FinishZone>();
        }

        static void BuildCheckpoints(LevelData data, Transform root, List<Checkpoint> list)
        {
            bool[,] seen = new bool[data.Width, data.Height];
            for (int r = 0; r < data.Height; r++)
                for (int c = 0; c < data.Width; c++)
                {
                    if (data.CellAt(c, r) != 'K' || seen[c, r]) continue;
                    var cells = new List<Vector2Int>();
                    data.FloodFill(c, r, 'K', seen, cells);

                    var go = new GameObject("Checkpoint " + (list.Count + 1));
                    go.transform.SetParent(root, false);
                    Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
                    Vector2 max = new Vector2(float.MinValue, float.MinValue);
                    Vector2 sum = Vector2.zero;
                    foreach (Vector2Int cell in cells)
                    {
                        Vector2 p = LevelData.CellToWorld(cell.x, cell.y);
                        AddCellTrigger(go, p, 1f);
                        sum += p;
                        min = Vector2.Min(min, p);
                        max = Vector2.Max(max, p);
                    }

                    // White overlay that glows while this checkpoint is the active one.
                    SpriteRenderer glow = SpriteFactory.AddVisual(go.transform, "Glow", SpriteFactory.Square, Color.clear, 1f, OrderHighlight);
                    glow.transform.position = (min + max) / 2f;
                    glow.transform.localScale = new Vector3(max.x - min.x + 1f, max.y - min.y + 1f, 1f);

                    var checkpoint = go.AddComponent<Checkpoint>();
                    checkpoint.Setup(sum / cells.Count, glow);
                    list.Add(checkpoint);
                }
        }

        // ---------- Coins ----------

        static void BuildCoins(LevelData data, Transform root, List<Coin> list)
        {
            for (int r = 0; r < data.Height; r++)
                for (int c = 0; c < data.Width; c++)
                {
                    if (data.CellAt(c, r) != 'o') continue;
                    var go = new GameObject("Coin " + (list.Count + 1));
                    go.transform.SetParent(root, false);
                    go.transform.position = LevelData.CellToWorld(c, r);

                    var visual = new GameObject("Visual").transform;
                    visual.SetParent(go.transform, false);
                    SpriteFactory.AddVisual(visual, "Outline", SpriteFactory.Circle, ColorPalette.CoinOutline, CoinDiameter + 0.1f, OrderCoin);
                    SpriteFactory.AddVisual(visual, "Fill", SpriteFactory.Circle, ColorPalette.Coin, CoinDiameter, OrderCoin + 1);

                    var col = go.AddComponent<CircleCollider2D>();
                    col.isTrigger = true;
                    col.radius = 0.2f;
                    list.Add(go.AddComponent<Coin>());
                }
        }

        // ---------- Enemies ----------

        static void BuildEnemies(LevelData data, Transform root)
        {
            var parent = new GameObject("Enemies").transform;
            parent.SetParent(root, false);

            foreach (EnemyDefinition def in data.enemies)
            {
                switch (def.type)
                {
                    case EnemyType.PingPong:
                    case EnemyType.Loop:
                        GameObject ball = CreateEnemyBall(parent);
                        ball.AddComponent<EnemyPathMover>().Setup(def.points, def.speed, def.startOffset, def.type == EnemyType.Loop);
                        break;

                    case EnemyType.Spinner:
                        for (int arm = 0; arm < def.arms; arm++)
                        {
                            float angle = def.startAngle + arm * 360f / def.arms;
                            foreach (float radius in def.radii)
                            {
                                if (radius == 0f && arm > 0) continue; // only one center ball
                                GameObject orbiter = CreateEnemyBall(parent);
                                orbiter.AddComponent<OrbitEnemy>().Setup(def.center, radius, def.angularSpeed, angle);
                            }
                        }
                        break;
                }
            }
        }

        static GameObject CreateEnemyBall(Transform parent)
        {
            var go = new GameObject("Enemy");
            go.transform.SetParent(parent, false);

            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = EnemyDiameter / 2f;

            SpriteFactory.AddVisual(go.transform, "Outline", SpriteFactory.Circle, ColorPalette.EnemyOutline, EnemyDiameter + 0.12f, OrderEnemy);
            SpriteFactory.AddVisual(go.transform, "Fill", SpriteFactory.Circle, ColorPalette.Enemy, EnemyDiameter, OrderEnemy + 1);

            go.AddComponent<Enemy>();
            return go;
        }

        // ---------- Player ----------

        static PlayerController BuildPlayer(LevelData data, Transform root, Vector2 spawn)
        {
            if (frictionless == null)
            {
                frictionless = new PhysicsMaterial2D("Frictionless");
                frictionless.friction = 0f;
                frictionless.bounciness = 0f;
            }

            var go = new GameObject("Player");
            go.transform.SetParent(root, false);
            go.transform.position = spawn;

            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
            body.sharedMaterial = frictionless;

            var box = go.AddComponent<BoxCollider2D>();
            box.edgeRadius = 0.05f;                       // rounded corners slide nicely
            box.size = Vector2.one * (PlayerSize - 0.1f); // + edge radius = PlayerSize

            SpriteFactory.AddVisual(go.transform, "Outline", SpriteFactory.Square, ColorPalette.PlayerOutline, PlayerSize + 0.12f, OrderPlayer);
            SpriteFactory.AddVisual(go.transform, "Fill", SpriteFactory.Square, ColorPalette.Player, PlayerSize, OrderPlayer + 1);

            var player = go.AddComponent<PlayerController>();
            player.moveSpeed = data.playerSpeed;
            return player;
        }
    }
}
