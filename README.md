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

- Survive in a ruined city. You start with a baseball bat and a flashlight.
- **Day:** slow zombies wander the streets.
- **Night:** zombies speed up and fast **volatiles** hunt you from far away. They burn up at dawn.
- Kill zombies to get medkits and ammo. Survive as many nights as you can.
- **Weapons:** Baseball Bat, Machete, Fire Axe (melee) and Pistol, Shotgun (ranged, need ammo, headshots deal double damage).
- **Inventory:** equip weapons, use medkits and check ammo (Tab / BAG button). Hotbar at the bottom of the screen.
- **Buildings:** walk in through the doorway. Inside you find loot chests, weapons on tables, and some zombies.
- **Rooftops:** climb the ladder on the east wall of each building. Zombies cannot follow. Falling from a roof hurts.

## ⌨️ Controls

| Action | PC | Android |
| --- | --- | --- |
| Move | W A S D | Left joystick |
| Look | Mouse | Drag on right side |
| Run | Shift | RUN button |
| Jump | Space | JUMP button |
| Attack | Left click | ATTACK button |
| Select weapon | 1-5 / mouse wheel | SWAP button |
| Search chest | E | USE button |
| Use medkit | H | HEAL button |
| Inventory | Tab / I | BAG button |
| Climb ladder | Push W at the ladder | Push joystick up |
| Let go of ladder | Space / S | JUMP |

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
    World.cs               City, hollow buildings, ladders
    Player.cs              Controller, weapons, ladder climbing
    Weapons.cs             Weapon definitions
    Inventory.cs           Weapons, medkits, ammo
    LootChest.cs           Searchable chests
    Zombie.cs              Zombie and volatile AI
    Pickup.cs              Medkits, ammo, weapons
    TouchInput.cs          Android touch controls
    Util.cs                Primitive helper
```

## ⚠️ Notes

- Graphics are simple primitives on purpose, to keep the project small.
- No sound yet.
