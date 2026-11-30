# 3DBattle

An FPS shooting game made with **Unity** and **C#** using the **Universal Render Pipeline (URP)**.

---

## Controls

| Action | Input |
| :--- | :--- |
| **Move** | `W` `A` `S` `D` / Arrow Keys |
| **Jump** | `Space` |
| **Shoot** | `Left Mouse Button` or `F` |

---

## How to Play

* **Shoot:** Press the **Left Mouse Button** or the **F** key to fire at enemies.
* **Collect Ammo:** Pick up the **yellow ammo boxes** scattered across the arena ground—your bullets are limited.
* **Health Regeneration:** Health regenerates automatically. Take cover behind crate pillars when your health is low.
* **Win Condition:** Eliminate the first **5 enemies** to win the match.

*I hope you enjoy playing my game!*

---

## Features

* **Generic Object Pooling**
* **Blackboard Pattern**
* **Data-Driven System**
* **Post-Processing**
* **C# Events & Event Channels**
* **ScriptableObjects**
* **Single Responsibility Principle (SRP)**

I keep my scripts clean and concise with minimal lines of code, reserving larger scripts only for complex core systems.

---

## Project Structure

```text
Assets/
├── _Project/          # Custom game assets (Scripts, Prefabs, Materials, Art, Audio, Scenes)
├── ThirdParty/        # Imported Asset Store art & VFX packs
├── Plugins/           # Native libraries and SDKs
├── Resources/         # Runtime-loaded assets
├── Settings/          # URP pipeline and lighting configurations
└── TextMesh Pro/      # UI text assets and shaders
```

---

## Favorite Techniques Used in This Project

Here are a few architectural techniques I explored and enjoyed using while building this game:

### 1. Data-Driven System
I created a single `ScriptableObject` data template for all surfaces that react when hit by a bullet, and generated separate data assets for different materials such as **Metal**, **Stone**, **Wood**, and **Sand**. If I need to add a new surface type in the future, I can simply create a new data asset without touching existing code. I also attached the `ImpactSurface` script to the parent environment objects and used `GetComponentInParent` so all child meshes react automatically.

### 2. Generic Object Pool
Instead of repeatedly instantiating and destroying objects—such as bullets, particle systems, and 3D `AudioSource` components—I implemented a generic object pool. While it took a little effort to learn at first, it prevents garbage collection spikes and keeps performance smooth during heavy combat.

### 3. Blackboard Pattern
As projects grow, multiple scripts often need the same references (such as `Player`, `PlayerChest`, `PlayerHealth`, and `EnemyShooting`). Instead of duplicating those references across every script, I stored them in a central **Blackboard** script. Any system that needs shared data or references simply reads from the Blackboard, eliminating redundant code.

### 4. ScriptableObject Event Channels
*(Note: While I haven't integrated this into this specific project yet, it is a pattern I've been practicing for larger games.)*

Normally, when a script declares a standard C# event, any listening script still needs a direct reference to that script to subscribe and unsubscribe. With **ScriptableObject Event Channels**, you define an event inside a `ScriptableObject` asset and raise it through a public method. You can then create separate assets—such as `OnEnterRedZone` or `OnLevelComplete`—and wire them through the Inspector. Any script can trigger or listen to those events independently, keeping systems decoupled, clean, and performant.

---

## Gameplay Preview

https://github.com/mohammad-anash/3D-Battle-FPS/releases/download/v1.0.0/Screen.Recording.2026-11-30.133131.mp4 this is the recording of my gamplay


---

## Download & Play

* **[Download Latest Windows Build (.zip)](https://github.com)**
* Extract the `.zip` archive and double-click **`3DBattle.exe`** to play.
