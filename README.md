# Assignment #02 – 2D Combat System

**Student Name:** Itay Suissa  
**ID:** 207755000  
**Course:** 203.7000 – Game Development in Game Engines (Unity)

---

## Overview
A 2D combat system built in Unity featuring a playable Warrior fighting against a randomly spawned enemy (Normal or Strong Prefab Variant).

**Main Scene:** `Assets/Scenes/assigment_2.unity`

---

## Controls
- **Move:** `W` / `A` / `S` / `D`
- **Attack (Slash):** `Left Mouse Click`

---

## Implemented Features
- **Player (`PlayerController`, `PunchHitbox`):**
  - Starts with `100` HP and deals `50` damage per attack.
  - Uses an animated trigger `BoxCollider2D` (`PunchHitbox`) enabled during the attack animation to detect hits.
  - Supports idle, walk, and attack animations with horizontal facing flip.
- **Enemy (`EnemyController`, `EnemyAttackRange`):**
  - Starts with `100` HP, chases the player, and attacks when inside range (`OnTriggerEnter2D` / `OnTriggerExit2D`).
  - Waits `2` seconds between attacks via Coroutine and resumes chasing if the player leaves range.
  - Plays `idle`, `punch`, `hurt`, and `die` animations using `UtilityFunctions.IsAnimationFinished`.
  - Getting hurt cancels the active attack Coroutine and resets its cooldown timer; cannot attack while hurt or dead.
- **Enemy Types (Prefab Variant & Spawner):**
  - `EnemySpawner` spawns one random enemy at `SpawnPoint` on start:
    - **Normal Enemy (`normal Enemy.prefab`, Prefab Variant):** `30` damage per attack, smaller scale.
    - **Strong Enemy (`Strong Enemy.prefab`):** `60` damage per attack, tinted green.
- **Shared Health System (`Health`):**
  - Shared across both Player and Enemies, logs every health change to the Console, and clamps health so it never drops below `0`.
- **UI (`GameManager`):**
  - Displays a centered `"You Won"` or `"You Lose"` message using TextMeshPro (`Canvas Scaler: Scale With Screen Size` + center anchor) so it stays centered across different screen sizes.
- **Bonus (5%):**
  - After the enemy's death animation completes, the enemy blinks for `1` second and disappears.

---
## Gen AI Disclosure
Gen AI tools were used as an assistant during development for guidance on Unity setup, to track assigment project, troubleshooting physics/animation edge cases, and refining script structure. 
All project assembly, testing, and final verification were performed by me. 
the readme also was organijed by ai tools.
