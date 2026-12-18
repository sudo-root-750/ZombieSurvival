# 🧟 Zombie Survival

A small 3D first-person survival game in the style of Dying Light, built with Unity 2022.3 LTS. No external assets: the whole world is generated from code.

## 🎨 Visuals

- Procedural textures (asphalt, concrete, brick, wood, bark) generated in code, no external assets
- Roads with lane markings and curbs, buildings with roofs, parapets, doors and rows of windows
- Windows and street lamps light up at night; flashlight, fog and screen vignette add atmosphere
- Detailed cars, crates, barrels, dead trees, blood splats and trash
- Zombies with random builds, torn clothes, wounds, swinging legs and glowing eyes; volatiles are hunched with glowing veins
- HUD with health and stamina bars and a day/night strip

## 🎮 Gameplay

- Survive in a ruined city with a baseball bat and a flashlight.
- **Day:** slow zombies wander the streets.
- **Night:** zombies speed up and fast **volatiles** hunt you from far away. They burn up at dawn.
- Kill zombies to get medkits (green glow). Survive as many nights as you can.
- Climb the stairs on low buildings to reach the roofs, where zombies cannot follow.

## ⌨️ Controls

| Action | PC | Android |
| --- | --- | --- |
| Move | W A S D | Left joystick |
| Look | Mouse | Drag on right side |
| Run | Shift | RUN button |
| Jump | Space | JUMP button |
| Swing bat | Left click | ATTACK button |

## 🚀 Getting Started

1. Install **Unity 2022.3.62f1** (add Android Build Support, OpenJDK and Android SDK & NDK modules for phones).
2. In Unity Hub: **Add → Add project from disk** and select this folder.
3. Wait for the first import. `Assets/Scenes/Main.unity` and Android settings are created automatically (or use **Zombie → Setup Project**).
4. Open `Assets/Scenes/Main.unity` and press **Play**.

## 📦 Build an APK

Menu **Zombie → Build APK**. The file is created at `Builds/ZombieSurvival.apk`.

## 🗂 Structure

```
Assets/
  Editor/ProjectSetup.cs   Scene + Android setup, APK build menu
  Scripts/
    Bootstrap.cs           Starts the game in any scene
    GameManager.cs         Day/night cycle, spawner, HUD, game over
    World.cs               City generation
    Player.cs              First-person controller, bat, flashlight
    Zombie.cs              Zombie and volatile AI
    Pickup.cs              Medkits
    TouchInput.cs          Android touch controls
    Util.cs                Primitive helper
```

## ⚠️ Notes

- Graphics are simple primitives on purpose, to keep the project small.
- No sound yet.
