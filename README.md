# Unity7-Sample

A small 2D platformer starter for **Unity 7** (also opens in Unity 6, which upgrades to 7 without rebuilding).

## What's inside

| Path | Contents |
|---|---|
| `Assets/Sprites/` | `player.png`, `ground.png`, `coin.png`, `sky.png` (32 px/unit pixel art) |
| `Assets/Scripts/` | `PlayerController2D` (move + jump), `Collectible` (bobbing coins), `GameManager` (score HUD, respawn on fall), `CameraFollow2D` |
| `Assets/Editor/SampleSceneBuilder.cs` | Builds `Assets/Scenes/Main.unity` and `Assets/Materials/NoFriction.physicsMaterial2D` on first open |

## Getting started

1. Unity Hub → **Add → Add project from disk** → pick this folder. Choose the Unity 7 (or Unity 6) editor if asked.
2. On first open the scene is generated automatically (see the Console). If not, run **Tools → Unity7 Sample → Rebuild Scene**.
3. Open `Assets/Scenes/Main.unity` and press **Play**.
   - **A / D** or arrows: move · **Space / W**: jump · collect all 8 coins. Falling off the world restarts the level.
4. Commit what Unity generated (`.meta` files, `ProjectSettings/`, `Packages/packages-lock.json`, the scene):

   ```bash
   git add -A && git commit -m "Add Unity-generated project files and scene" && git push
   ```

Input works with both the legacy Input Manager and the Input System package.
