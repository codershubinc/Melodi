# Milestone 1: Basic Local Multiplayer Setup

**Date:** November 26, 2025
**Goal:** Establish a functional local multiplayer environment where two players can connect, spawn with unique colors, and move independently.

---

## 1. Project Configuration

### 1.1 Package Installation

- **Package:** `com.unity.netcode.gameobjects` (Version 1.11.0)
- **Method:** Added to `Packages/manifest.json`.
- **Purpose:** Provides the core networking logic (Server/Client synchronization, NetworkVariables, RPCs).

### 1.2 Scene Setup

- **Floor:** Added a standard 3D Plane at `(0,0,0)` to serve as the ground.
- **Camera:** Positioned Main Camera to view the play area.

---

## 2. The Network Manager ("The Brain")

The `NetworkManager` is the singleton responsible for managing network state (Host, Server, Client) and spawning networked objects.

**Setup Steps:**

1.  Created an Empty GameObject named `NetworkManager`.
2.  Added component: `NetworkManager`.
3.  **Transport:** Selected `UnityTransport` (UDP) in the inspector.
    - _Settings:_ Defaulted to `127.0.0.1` (Localhost) port `7777`.
4.  **Player Prefab:** Assigned the `Player` prefab (see below) to the "Player Prefab" slot. This ensures a player object is automatically spawned when a client connects.

---

## 3. The Player Entity ("The Body")

The player is a networked object that represents the user in the game world.

**Prefab Structure:**

- **Geometry:** Capsule (3D Object).
- **Components:**
  - `NetworkObject`: Assigns a unique `NetworkId` for identity.
  - `NetworkTransform`: Automatically syncs Position, Rotation, and Scale across clients.
  - `PlayerNetwork` (Custom Script): Handles input and logic.

**Key Features:**

- **Authority:** Uses `IsOwner` check to ensure players only control their own character.
- **Movement:** Basic WASD movement logic.
- **Visuals:** Syncs a random color using `NetworkVariable<Color>` so players can distinguish themselves.

---

## 4. Scripts Created

### 4.1 `PlayerNetwork.cs`

Handles local movement and color synchronization.

- **Location:** `Assets/Scripts/PlayerNetwork.cs`
- **Logic:**
  - `OnNetworkSpawn()`: Server assigns a random color.
  - `Update()`: Reads `Input.GetKey` for WASD and moves `transform.position`.

### 4.2 `NetworkManagerUI.cs`

Provides a quick debug UI to start the network session.

- **Location:** `Assets/Scripts/NetworkManagerUI.cs`
- **Usage:** Attached to the `NetworkManager` object.
- **UI:** Displays "Host", "Client", and "Server" buttons in the top-left corner.

---

## 5. How to Run & Test

1.  **Host (Player 1):**

    - Open the project in Unity.
    - Go to **File -> Build and Run**.
    - When the game window opens, click the **Host** button.
    - _Result:_ A capsule spawns (e.g., Red). You can move it with WASD.

2.  **Client (Player 2):**
    - Go back to the Unity Editor.
    - Press the **Play** button.
    - Click the **Client** button.
    - _Result:_ A second capsule spawns (e.g., Blue). You can move it independently.
    - _Observation:_ Both windows show both players moving in sync.

---

## 6. Next Steps (Milestone 2 Ideas)

- [ ] Add smooth interpolation to movement (remove jitter).
- [ ] Add a "Jump" mechanic.
- [ ] Sync animations.
- [ ] Add a lobby system (Start Game / Join Game menu).
