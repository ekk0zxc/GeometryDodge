"""Single source of truth for the three levels.
Used by sim.py (solvability check) and gen_cs.py (writes LevelDatabase.cs).

Legend:  # wall   . floor   S start   F finish   K checkpoint   o coin (on floor)
Grid coords: column x, row r (top = 0). World position = (x, -r).
"""

def W(x, r):
    return (float(x), -float(r))

def vcross(cols, r0, r1, speed, alt=True):
    """Vertical ping-pong crossers, alternating phase."""
    out = []
    for i, c in enumerate(cols):
        out.append(dict(type="pingpong", points=[W(c, r0), W(c, r1)], speed=speed,
                        offset=(0.5 if (alt and i % 2) else 0.0)))
    return out

def loop_rect(x0, r0, x1, r1, speed, offset=0.0, clockwise=True):
    pts = [W(x0, r0), W(x1, r0), W(x1, r1), W(x0, r1)]
    if not clockwise:
        pts = list(reversed(pts))
    return dict(type="loop", points=pts, speed=speed, offset=offset)

def spinner(cx, cr, radii, arms, deg_per_sec, start=0.0):
    return dict(type="spinner", center=(float(cx), -float(cr)), radii=radii, arms=arms,
                angular=deg_per_sec, start=start)

EASY = dict(
    name="Easy", player_speed=4.0,
    grid=[
        "####################",
        "#SSS#.....o....#FFF#",
        "#SSS#..........#FFF#",
        "#SSS.....##.....FFF#",
        "#SSS.....##.o...FFF#",
        "#SSS.....##.....FFF#",
        "#SSS#..o.......#FFF#",
        "#SSS#..........#FFF#",
        "####################",
    ],
    enemies=vcross([6, 8, 12, 14], 1, 7, 2.5),
)

MEDIUM = dict(
    name="Medium", player_speed=4.0,
    grid=[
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
    ],
    enemies=(
        vcross([7, 9, 11, 13, 15, 17, 19], 1, 3, 3.0)
        + vcross([6, 8, 10], 8, 11, 3.5)
        + [spinner(16, 9.5, [0.0, 1.0], 2, 150.0)]
        + vcross([19, 21], 8, 11, 4.0)
    ),
)

HARD = dict(
    name="Hard", player_speed=4.0,
    grid=[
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
    ],
    enemies=(
        vcross([6, 8, 10, 12, 14, 16, 18, 20, 22, 24], 1, 3, 5.0)
        + [loop_rect(22, 7, 25, 9, 3.5, 0.0, True),
           loop_rect(16, 7, 19, 9, 3.5, 0.25, False),
           loop_rect(10, 7, 13, 9, 3.5, 0.5, True),
           loop_rect(4, 7, 7, 9, 3.5, 0.75, False)]
        + [spinner(9, 13.5, [0.75, 1.5], 4, 100.0, 45.0)]
        + vcross([13, 15], 12, 15, 5.0)
        + [spinner(20, 13.5, [0.0, 0.75, 1.5], 2, -140.0, 0.0)]
    ),
)

LEVELS = [EASY, MEDIUM, HARD]
