# 2D Endless Side-Scrolling Platformer

A 2D endless side-scrolling platformer built using **Unity**.  
The player auto-runs forward and must **jump, slide, and use powers** to survive while collecting coins and covering maximum distance.

The project is designed with **performance, modular architecture, and clean code** in mind, targeting **low-end Android devices**.

---

## Core Gameplay
- Auto-running player (no left/right input)
- Endless level generation using reusable chunks
- Coin collection 
- Game over on obstacle collision or falling into pits

---

## Controls
### Buttons
- **Jump** – Jump over obstacles
- **Slide** – Slide under hanging obstacles
- **Power** – Activate available power-up

---

## Power-Ups
- **Boost**
  - Temporarily increases player speed

---

## Features
- Endless chunk-based level generation
- Object pooling for performance
- Coin system (earned vs purchased)
- IAP (Sandbox-ready coin purchase system)
- Leaderboards (local)
- Settings:
  - Music toggle
  - SFX toggle
  - Haptics toggle
- haptic feedback
- Pause & Game Over screens

---

## Tech Stack
- **Engine:** Unity (6000.2.9f1 LTS)
- **Platform:** Android
- **Language:** C#
- **Architecture:** Modular, component-based
- **Persistence:** Local JSON save system

---

## Setup Instructions
1. Open project in **Unity Hub**
2. Use **Unity LTS (6000.2.9f1)**
3. Open `Dashboard` scene
4. Build Settings → Android
5. Build APK

---

## Performance Targets
- 30 FPS on low-end Android devices
- APK size ≤ 50 MB
- No per-frame GC allocations
- Object pooling for runtime objects

---