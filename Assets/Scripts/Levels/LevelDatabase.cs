// AUTO-GENERATED from tools/levels.py (the same data the solvability checker uses).
// You can still edit this file by hand - see README for the grid legend.
using UnityEngine;

namespace GeometryDodge
{
    /// <summary>Holds the three levels of the game: Easy, Medium and Hard.</summary>
    public static class LevelDatabase
    {
        public static readonly LevelData[] Levels = { CreateEasy(), CreateMedium(), CreateHard() };

        static LevelData CreateEasy()
        {
            return new LevelData
            {
                name = "Easy",
                description = "Wide open paths and slow guards. Learn the basics.",
                playerSpeed = 4.0f,
                accent = new Color(0.38f, 0.85f, 0.48f),
                grid = new string[]
                {
                    "####################",
                    "#SSS#.....o....#FFF#",
                    "#SSS#..........#FFF#",
                    "#SSS.....##.....FFF#",
                    "#SSS.....##.o...FFF#",
                    "#SSS.....##.....FFF#",
                    "#SSS#..o.......#FFF#",
                    "#SSS#..........#FFF#",
                    "####################",
                },
                enemies = new EnemyDefinition[]
                {
                    EnemyDefinition.PingPong(2.5f, 0.0f, new Vector2(6.0f, -1.0f), new Vector2(6.0f, -7.0f)),
                    EnemyDefinition.PingPong(2.5f, 0.5f, new Vector2(8.0f, -1.0f), new Vector2(8.0f, -7.0f)),
                    EnemyDefinition.PingPong(2.5f, 0.0f, new Vector2(12.0f, -1.0f), new Vector2(12.0f, -7.0f)),
                    EnemyDefinition.PingPong(2.5f, 0.5f, new Vector2(14.0f, -1.0f), new Vector2(14.0f, -7.0f)),
                }
            };
        }

        static LevelData CreateMedium()
        {
            return new LevelData
            {
                name = "Medium",
                description = "Faster guards, a spinner and your first checkpoint.",
                playerSpeed = 4.0f,
                accent = new Color(1f, 0.72f, 0.2f),
                grid = new string[]
                {
                    "##########################",
                    "#SSS......o..............#",
                    "#SSS.....................#",
                    "#SSS............o........#",
                    "######################...#",
                    "######################KKK#",
                    "######################KKK#",
                    "######################...#",
                    "#FFF...........o.........#",
                    "#FFF........#.......o....#",
                    "#FFF........#............#",
                    "#FFF.....o...............#",
                    "##########################",
                },
                enemies = new EnemyDefinition[]
                {
                    EnemyDefinition.PingPong(3.0f, 0.0f, new Vector2(7.0f, -1.0f), new Vector2(7.0f, -3.0f)),
                    EnemyDefinition.PingPong(3.0f, 0.5f, new Vector2(9.0f, -1.0f), new Vector2(9.0f, -3.0f)),
                    EnemyDefinition.PingPong(3.0f, 0.0f, new Vector2(11.0f, -1.0f), new Vector2(11.0f, -3.0f)),
                    EnemyDefinition.PingPong(3.0f, 0.5f, new Vector2(13.0f, -1.0f), new Vector2(13.0f, -3.0f)),
                    EnemyDefinition.PingPong(3.0f, 0.0f, new Vector2(15.0f, -1.0f), new Vector2(15.0f, -3.0f)),
                    EnemyDefinition.PingPong(3.0f, 0.5f, new Vector2(17.0f, -1.0f), new Vector2(17.0f, -3.0f)),
                    EnemyDefinition.PingPong(3.0f, 0.0f, new Vector2(19.0f, -1.0f), new Vector2(19.0f, -3.0f)),
                    EnemyDefinition.PingPong(3.5f, 0.0f, new Vector2(6.0f, -8.0f), new Vector2(6.0f, -11.0f)),
                    EnemyDefinition.PingPong(3.5f, 0.5f, new Vector2(8.0f, -8.0f), new Vector2(8.0f, -11.0f)),
                    EnemyDefinition.PingPong(3.5f, 0.0f, new Vector2(10.0f, -8.0f), new Vector2(10.0f, -11.0f)),
                    EnemyDefinition.Spinner(new Vector2(16.0f, -9.5f), 2, 150.0f, 0.0f, 0.0f, 1.0f),
                    EnemyDefinition.PingPong(4.0f, 0.0f, new Vector2(19.0f, -8.0f), new Vector2(19.0f, -11.0f)),
                    EnemyDefinition.PingPong(4.0f, 0.5f, new Vector2(21.0f, -8.0f), new Vector2(21.0f, -11.0f)),
                }
            };
        }

        static LevelData CreateHard()
        {
            return new LevelData
            {
                name = "Hard",
                description = "Narrow lanes, fast patterns, two checkpoints. Good luck.",
                playerSpeed = 4.0f,
                accent = new Color(0.95f, 0.3f, 0.35f),
                grid = new string[]
                {
                    "##############################",
                    "#SSS.......o.................#",
                    "#SSS.........................#",
                    "#SSS...............o.........#",
                    "##########################...#",
                    "##########################KKK#",
                    "##########################KKK#",
                    "#.....o......................#",
                    "#....##....##....##....##....#",
                    "#..............o.............#",
                    "#KKK##########################",
                    "#KKK##########################",
                    "#.............o...........FFF#",
                    "#.........................FFF#",
                    "#.........................FFF#",
                    "#...................o.....FFF#",
                    "##############################",
                },
                enemies = new EnemyDefinition[]
                {
                    EnemyDefinition.PingPong(5.0f, 0.0f, new Vector2(6.0f, -1.0f), new Vector2(6.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.5f, new Vector2(8.0f, -1.0f), new Vector2(8.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.0f, new Vector2(10.0f, -1.0f), new Vector2(10.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.5f, new Vector2(12.0f, -1.0f), new Vector2(12.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.0f, new Vector2(14.0f, -1.0f), new Vector2(14.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.5f, new Vector2(16.0f, -1.0f), new Vector2(16.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.0f, new Vector2(18.0f, -1.0f), new Vector2(18.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.5f, new Vector2(20.0f, -1.0f), new Vector2(20.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.0f, new Vector2(22.0f, -1.0f), new Vector2(22.0f, -3.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.5f, new Vector2(24.0f, -1.0f), new Vector2(24.0f, -3.0f)),
                    EnemyDefinition.Loop(3.5f, 0.0f, new Vector2(22.0f, -7.0f), new Vector2(25.0f, -7.0f), new Vector2(25.0f, -9.0f), new Vector2(22.0f, -9.0f)),
                    EnemyDefinition.Loop(3.5f, 0.25f, new Vector2(16.0f, -9.0f), new Vector2(19.0f, -9.0f), new Vector2(19.0f, -7.0f), new Vector2(16.0f, -7.0f)),
                    EnemyDefinition.Loop(3.5f, 0.5f, new Vector2(10.0f, -7.0f), new Vector2(13.0f, -7.0f), new Vector2(13.0f, -9.0f), new Vector2(10.0f, -9.0f)),
                    EnemyDefinition.Loop(3.5f, 0.75f, new Vector2(4.0f, -9.0f), new Vector2(7.0f, -9.0f), new Vector2(7.0f, -7.0f), new Vector2(4.0f, -7.0f)),
                    EnemyDefinition.Spinner(new Vector2(9.0f, -13.5f), 4, 100.0f, 45.0f, 0.75f, 1.5f),
                    EnemyDefinition.PingPong(5.0f, 0.0f, new Vector2(13.0f, -12.0f), new Vector2(13.0f, -15.0f)),
                    EnemyDefinition.PingPong(5.0f, 0.5f, new Vector2(15.0f, -12.0f), new Vector2(15.0f, -15.0f)),
                    EnemyDefinition.Spinner(new Vector2(20.0f, -13.5f), 2, -140.0f, 0.0f, 0.0f, 0.75f, 1.5f),
                }
            };
        }

    }
}
