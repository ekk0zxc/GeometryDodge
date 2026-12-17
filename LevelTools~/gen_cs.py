"""Writes Assets/Scripts/Levels/LevelDatabase.cs from levels.py."""
import sys
from levels import LEVELS

DESC = {
    "Easy": ("Wide open paths and slow guards. Learn the basics.", "new Color(0.38f, 0.85f, 0.48f)"),
    "Medium": ("Faster guards, a spinner and your first checkpoint.", "new Color(1f, 0.72f, 0.2f)"),
    "Hard": ("Narrow lanes, fast patterns, two checkpoints. Good luck.", "new Color(0.95f, 0.3f, 0.35f)"),
}

def f(v):
    s = repr(float(v))
    return s + "f"

def v2(p):
    return f"new Vector2({f(p[0])}, {f(p[1])})"

def enemy(e):
    if e["type"] in ("pingpong", "loop"):
        fn = "PingPong" if e["type"] == "pingpong" else "Loop"
        pts = ", ".join(v2(p) for p in e["points"])
        return f"EnemyDefinition.{fn}({f(e['speed'])}, {f(e['offset'])}, {pts})"
    radii = ", ".join(f(r) for r in e["radii"])
    return (f"EnemyDefinition.Spinner({v2(e['center'])}, {e['arms']}, {f(e['angular'])}, "
            f"{f(e['start'])}, {radii})")

out = []
out.append("// AUTO-GENERATED from tools/levels.py (the same data the solvability checker uses).")
out.append("// You can still edit this file by hand - see README for the grid legend.")
out.append("using UnityEngine;\n")
out.append("namespace GeometryDodge\n{")
out.append("    /// <summary>Holds the three levels of the game: Easy, Medium and Hard.</summary>")
out.append("    public static class LevelDatabase\n    {")
out.append("        public static readonly LevelData[] Levels = { CreateEasy(), CreateMedium(), CreateHard() };\n")
for lv in LEVELS:
    d, accent = DESC[lv["name"]]
    out.append(f"        static LevelData Create{lv['name']}()\n        {{")
    out.append("            return new LevelData\n            {")
    out.append(f"                name = \"{lv['name']}\",")
    out.append(f"                description = \"{d}\",")
    out.append(f"                playerSpeed = {f(lv['player_speed'])},")
    out.append(f"                accent = {accent},")
    out.append("                grid = new string[]\n                {")
    for row in lv["grid"]:
        out.append(f"                    \"{row}\",")
    out.append("                },")
    out.append("                enemies = new EnemyDefinition[]\n                {")
    for e in lv["enemies"]:
        out.append(f"                    {enemy(e)},")
    out.append("                }")
    out.append("            };\n        }\n")
out.append("    }\n}")
open(sys.argv[1], "w").write("\n".join(out) + "\n")
print("wrote", sys.argv[1])
