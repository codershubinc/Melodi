# Milestone 2: 2D Movement & Input Fixes

**Date:** November 26, 2025
**Goal:** Transition the project to a 2D perspective and ensure player movement works correctly with the active Input System.

---

## 1. Transition to 2D

To support the 2D game style, the following changes were made:

- **Camera:** Switched Main Camera Projection to **Orthographic**.
- **Player Prefab:**
  - Removed 3D components (`Capsule Collider`, `Mesh Renderer`).
  - Added 2D components (`Sprite Renderer`, `Circle Collider 2D`).
  - Assigned a default "Knob" sprite for visibility.
  - **Sorting Order:** Set Player to `10` and Background to `-10` to ensure visibility.
- **Code:** Updated `PlayerNetwork.cs` to use `Vector3` with X/Y modification instead of X/Z.

## 2. Input System Resolution

**Issue:** The project was configured to use the "New Input System Package" exclusively, causing `Input.GetKey` (Legacy) to be ignored.
**Fix:**

- Changed **Project Settings -> Player -> Active Input Handling** to **Both**.
- This allows legacy code to function while keeping the new system available.

## 3. Current Status

- ✅ Host can start a game.
- ✅ Client can join (locally).
- ✅ Both players spawn as 2D sprites.
- ✅ WASD movement works on X/Y axis.
- ✅ Players have random colors.

---

## 4. Next Steps (Milestone 3)

- [ ] **UI Update:** Add input fields for **IP Address** (to play with friends) and **Username**.
- [ ] **Username Sync:** Display player names above their heads.
- [ ] **Build:** Create a standalone build to share.
