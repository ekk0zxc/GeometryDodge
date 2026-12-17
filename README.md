# Geometry Dodge: a World's-Hardest-Game-style maze game in Unity (C#)

Steer a red square through three mazes: **Easy, Medium and Hard**, one level each.
Collect every yellow coin and avoid the blue dots, then reach the green finish.

The project needs **no scene setup, prefabs, images or audio files**. The scripts build
the levels, UI, sprites and sounds when the game starts, so you only have to copy the folder in and press Play.

---

## 1. Setup (about 5 minutes)

1. Install **Unity Hub** and a Unity editor. **Unity 2022.3 LTS** or **Unity 6** is recommended.
   While installing, tick **Windows Build Support (Mono)**, which you need for the .exe.
2. In Unity Hub, click **New project**, choose the **2D (Built-In Render Pipeline)** template
   (the URP "Universal 2D" template also works), name it `GeometryDodge` and create it.
3. Close Unity. Copy this package's **`Assets`** folder into the new project's folder and
   **merge/replace** when asked. You can also copy `LevelTools~` and this README.
4. Open the project again. On first load the editor script automatically:
   - creates `Assets/Scenes/Main.unity` (just a camera) and opens it
   - adds it to **File > Build Settings**
5. Press **Play**. 

> If the scene didn't open, use the menu **Geometry Dodge > Open Main Scene**.

## 2. Build the Windows .exe

Either:
- Menu **Geometry Dodge > Build Windows EXE**. The game is written to `Builds/Windows/GeometryDodge.exe`
  and the folder opens when the build finishes, **or**
- **File > Build Settings** → Platform: *Windows* → **Build**.

Share the **whole** `Builds/Windows` folder, because the .exe needs the `_Data` folder next to it.

## 3. Controls

| Action | Keys |
|---|---|
| Move | **W A S D** or **Arrow keys** |
| Pause / resume | **Esc** or **P** (or the HUD *Pause* button) |
| Restart level | **R** |
| Next level (on the Level Completed screen) | **Enter** |

## 4. What's in the game

| Requirement | Where it lives |
|---|---|
| Red square player, 2D physics movement | `Scripts/Player/PlayerController.cs` (Rigidbody2D + BoxCollider2D) |
| Blue enemies on fixed paths | `Scripts/Enemies/EnemyPathMover.cs` (back-and-forth and loops), `OrbitEnemy.cs` (spinners), `Enemy.cs` (kills on touch) |
| Yellow coins, all required | `Scripts/Collectibles/Coin.cs` |
| Green start and finish, checkpoints (Medium: 1, Hard: 2) | `Scripts/Collectibles/FinishZone.cs`, `Checkpoint.cs` |
| Death → respawn at start/checkpoint, death counter, timer | `Scripts/Managers/LevelManager.cs` |
| Exactly 3 levels: Easy / Medium / Hard | `Scripts/Levels/LevelDatabase.cs` |
| Menus, level select with lock and check icons, HUD, pause, level complete, final victory | `Scripts/UI/*` |
| Unlocking and best scores saved locally (PlayerPrefs) | `Scripts/Managers/ProgressManager.cs` |
| Music/SFX volume, fullscreen, resolution, controls list | `Scripts/UI/SettingsScreen.cs`, `Scripts/Managers/SettingsManager.cs` |
| Sounds: coin, collision, level complete, button click (plus checkpoint and music) | `Scripts/Managers/SoundSynth.cs`, `AudioManager.cs` |

**Coin rule (same as the original game):** if you die, the coins collected since your last
checkpoint come back. Coins you had when you touched a checkpoint stay collected.

### Difficulty at a glance
| | Easy | Medium | Hard |
|---|---|---|---|
| Enemy speed (units/s) | 2.5 | 3 – 4 (+ spinner) | 3.5 – 5 (+ 2 spinners) |
| Enemies | 4 | 15 | 29 |
| Coins | 3 | 5 | 6 |
| Checkpoints | 0 | 1 | 2 |
| Narrowest path | 3 tiles | 3 tiles | **1 tile** |
| Movement patterns | back-and-forth | back-and-forth, spinner | back-and-forth, loops, spinners |

All three levels were checked with a simulation (`LevelTools~/sim.py`) to make sure they can be beaten, with
extra safety margin around every enemy.

## 5. How the code is organised

```
Assets/
  Editor/ProjectSetup.cs        creates the scene, build settings, one-click .exe build
  Scripts/
    Managers/   GameBootstrap (auto-start), GameManager (flow), LevelManager (rules),
                ProgressManager (saving), SettingsManager, AudioManager, SoundSynth
    Player/     PlayerController
    Enemies/    Enemy, EnemyPathMover, OrbitEnemy
    Collectibles/ Coin, Checkpoint, FinishZone
    Levels/     LevelData, LevelDatabase, LevelBuilder, MapRenderer, CameraFitter
    UI/         UIManager, UIFactory, UIScreen + one script per screen
    Utils/      ColorPalette, SpriteFactory, InputHelper
  Scenes/ Prefabs/ Audio/ Sprites/   (kept for structure; contents are generated in code)
```

How it starts: `GameBootstrap` creates the `GameManager`, which sets up audio, the camera and the UI and then shows the
main menu. When you pick a level, `GameManager` creates a `LevelManager`, which uses `LevelBuilder` to build the level
from `LevelDatabase`.

## 6. Editing a level

Levels are text grids in `LevelDatabase.cs`:

```
#  wall      .  floor      S  start zone     F  finish zone
K  checkpoint (touching K tiles form one checkpoint)      o  coin
```

Enemy positions use **x = column, y = −row** (row 0 is the top line of the grid). For example:
`EnemyDefinition.PingPong(speed, startOffset, new Vector2(6, -1), new Vector2(6, -7))`.

If you have Python, the easiest way is to edit `LevelTools~/levels.py`, then run
`python sim.py` to confirm the level can still be beaten, and finally
`python gen_cs.py ../Assets/Scripts/Levels/LevelDatabase.cs` to regenerate the C# file.
(Unity ignores folders whose name ends in `~`.) The simulator needs `numpy`.

## 7. Troubleshooting

- **"The type or namespace InputSystem could not be found"**: your project is set to the new Input System but the
  package is missing. Either install *Input System* from the Package Manager, or set
  *Edit > Project Settings > Player > Active Input Handling* to **Input Manager (Old)** or **Both**.
  The code supports either setting.
- **Pressing Play shows nothing**: make sure `Assets/Scenes/Main.unity` is open (menu **Geometry Dodge > Open Main Scene**).
- **Sprites look dark in a URP project**: delete any *Light 2D* objects from the scene, or use the
  Built-In 2D template.
- **Resolution doesn't change in the editor**: that's normal. Resolution and fullscreen only apply in the built .exe.
- **Reset progress**: Settings → *Reset Progress* (click twice).

---

## 8. Playable web link (GitHub Pages)

This repository can build the game for the browser and publish it automatically.

1. Push this repository to GitHub (branch `main`).
2. In the repository, open **Settings > Pages** and set **Source** to **GitHub Actions**.
3. Add a free Unity Personal license as repository secrets (**Settings > Secrets and variables > Actions**):
   `UNITY_LICENSE` (contents of your activated `.ulf` file), `UNITY_EMAIL` and `UNITY_PASSWORD`.
   Steps: https://game.ci/docs/github/activation
4. Open the **Actions** tab and run **Build WebGL and publish playable link**.
   When it finishes, the game is at `https://<your-username>.github.io/<repository-name>/`.

If you have Unity installed, **Geometry Dodge > Build WebGL** makes the same build locally.
