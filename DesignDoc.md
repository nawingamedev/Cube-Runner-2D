# Design Document – 2D Endless Platformer

## Design Goals
- Smooth endless gameplay loop
- Low memory footprint
- Clean, maintainable code architecture
- Mobile-first performance optimization

---

## System Architecture Overview

### Core Systems
- GameStateManager
- PlayerController
- LevelGenerator
- ObjectPoolManager
- UIStateManager
- AudioManager
- DataManager

Each system is **loosely coupled** and communicates through delegates or events.

---

## Level Generation
- Chunk-based endless generation
- Fixed number of active chunks
- Old chunks recycled via object pooling
- Each chunk contains:
  - Ground layout
  - Coin spawn points
  - Next chunk spawn point

### Chunk Validation
- No impossible jumps
- Minimum gap distance enforced
- No overlapping obstacles
- Safe landing zones guaranteed

---

## 👤 Player Design
- Auto-run movement
- Physics-based jump
- Collider resizing for slide
- State-based actions:
  - Jumping
  - Sliding
  - Dead

---

## ⚙ Performance Optimizations
- Object pooling (obstacles, chunks, coins)
- No Instantiate/Destroy during gameplay
- No per-frame allocations
- Cached references

---

## 💾 Persistence System
- Local JSON-based save system
- Stored Data:
  - Total coins
  - Earned coins
  - Best distance
  - Best run coins
  - Settings (music, SFX, haptics)

---

## 🛒 Economy & Shop
- Earned coins from gameplay
- Purchased coins via IAP (sandbox)
- Purchased coins excluded from leaderboard stats

---

## 🎛 UI Navigation
- State Machine-based UI navigation
- Separate UI states:
  - Dashboard
  - Shop
  - Settings
  - Gameplay HUD
  - Pause
  - Game Over

---

## ⚖ Balancing Notes
- Boost duration tuned to avoid unfair speed spikes with Cooldown time
- Coins placed to encourage risk-taking

---

## 🧪 Known Trade-offs
- Powerpups aren't purchasable
- Random Obstacle spawn so No difficulty curve or Scriptable objects
- Simplified IAP sandbox
- Minimal art assets to focus on architecture
