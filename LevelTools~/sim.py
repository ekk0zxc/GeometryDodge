"""Time-expanded reachability check: proves each level can be finished
(all coins, then finish) without touching an enemy, with a safety margin
added to enemy radius. Player motion is restricted to 4-neighbour moves,
which is slower than the real game (diagonals allowed there), so this is
conservative."""
import math, sys
import numpy as np
from levels import LEVELS

RES = 0.1
HALF = 0.30        # player half extent (0.5 box + 0.05 edge radius)
ENEMY_R = 0.25
COIN_R = 0.20

def poly_len(pts, closed):
    seq = pts + ([pts[0]] if closed else [])
    return sum(math.dist(seq[i], seq[i + 1]) for i in range(len(seq) - 1)), seq

def along(seq, s):
    for i in range(len(seq) - 1):
        d = math.dist(seq[i], seq[i + 1])
        if s <= d or i == len(seq) - 2:
            f = 0 if d == 0 else min(s / d, 1)
            return (seq[i][0] + (seq[i + 1][0] - seq[i][0]) * f,
                    seq[i][1] + (seq[i + 1][1] - seq[i][1]) * f)
        s -= d

def enemy_balls(enemies, t):
    out = []
    for e in enemies:
        if e["type"] == "pingpong":
            L, seq = poly_len(e["points"], False)
            s = (t * e["speed"] + e["offset"] * 2 * L) % (2 * L)
            if s > L: s = 2 * L - s
            out.append(along(seq, s))
        elif e["type"] == "loop":
            L, seq = poly_len(e["points"], True)
            s = (t * e["speed"] + e["offset"] * L) % L
            out.append(along(seq, s))
        else:
            cx, cy = e["center"]
            for a in range(e["arms"]):
                ang = math.radians(e["start"] + e["angular"] * t + a * 360.0 / e["arms"])
                for r in e["radii"]:
                    if r == 0 and a > 0: continue
                    out.append((cx + r * math.cos(ang), cy + r * math.sin(ang)))
    return out

def run(level, margin, horizon=240.0):
    g = level["grid"]; H = len(g); Wd = len(g[0])
    assert all(len(row) == Wd for row in g), "ragged grid"
    xs = np.arange(-0.5, Wd - 0.5 + 1e-9, RES)
    ys = np.arange(-(H - 0.5), 0.5 + 1e-9, RES)
    X, Y = np.meshgrid(xs, ys, indexing="ij")
    free = np.ones(X.shape, bool)
    starts, fin, coins = [], np.zeros(X.shape, bool), []
    for r, row in enumerate(g):
        for c, ch in enumerate(row):
            if ch == "#":
                free &= ~((np.abs(X - c) < 0.5 + HALF - 1e-9) & (np.abs(Y + r) < 0.5 + HALF - 1e-9))
            elif ch == "S": starts.append((c, -r))
            elif ch == "F": fin |= (np.abs(X - c) <= 0.5) & (np.abs(Y + r) <= 0.5)
            elif ch == "o": coins.append((c, -r))
    sx = np.mean([p[0] for p in starts]); sy = np.mean([p[1] for p in starts])

    def boxcircle(px, py, R):
        dx = np.maximum(np.abs(X - px) - HALF, 0); dy = np.maximum(np.abs(Y - py) - HALF, 0)
        return dx * dx + dy * dy < R * R
    coin_masks = [boxcircle(cx, cy, COIN_R) for cx, cy in coins]

    def hit(t):
        m = np.zeros(X.shape, bool)
        for ex, ey in enemy_balls(level["enemies"], t):
            i0 = max(int((ex - 1 - xs[0]) / RES), 0); i1 = int((ex + 1 - xs[0]) / RES) + 1
            j0 = max(int((ey - 1 - ys[0]) / RES), 0); j1 = int((ey + 1 - ys[0]) / RES) + 1
            sx_ = X[i0:i1, j0:j1]; sy_ = Y[i0:i1, j0:j1]
            dx = np.maximum(np.abs(sx_ - ex) - HALF, 0); dy = np.maximum(np.abs(sy_ - ey) - HALF, 0)
            m[i0:i1, j0:j1] |= dx * dx + dy * dy < (ENEMY_R + margin) ** 2
        return m

    dt = RES / level["player_speed"]
    reach = (np.abs(X - sx) < RES / 2 + 1e-9) & (np.abs(Y - sy) < RES / 2 + 1e-9)
    assert reach.any() and (reach & free).any()
    t = 0.0; remaining = list(range(len(coins))); log = []
    while True:
        target = fin if not remaining else np.any([coin_masks[i] for i in remaining], axis=0)
        while not (reach & target).any():
            t += dt
            if t > horizon: return None, log
            n = reach.copy()
            n[1:, :] |= reach[:-1, :]; n[:-1, :] |= reach[1:, :]
            n[:, 1:] |= reach[:, :-1]; n[:, :-1] |= reach[:, 1:]
            reach = n & free & ~hit(t)
            if not reach.any(): return None, log + [f"dead end at t={t:.2f}"]
        if not remaining:
            log.append(f"finish @ {t:.1f}s"); return t, log
        got = [i for i in remaining if (reach & coin_masks[i]).any()][0]
        log.append(f"coin {coins[got]} @ {t:.1f}s")
        reach = reach & coin_masks[got]; remaining.remove(got)

if __name__ == "__main__":
    for lv in LEVELS:
        for m in [float(a) for a in sys.argv[1:]] or [0.1, 0.2]:
            t, log = run(lv, m)
            print(f"{lv['name']:7s} margin={m:.2f}: {'SOLVED in %.1fs' % t if t else 'UNSOLVED'}  | " + "; ".join(log))
