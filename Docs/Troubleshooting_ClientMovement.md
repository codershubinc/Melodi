# Troubleshooting: Client Can't Move (RESOLVED)

## Issue

Host can move, but connected Clients cannot move their own character. The movement was either non-existent or extremely slow/jittery when using direct RPCs per frame.

## Root Cause

1.  **Authority Conflict:** The `NetworkTransform` component defaults to Server Authority. When the client tried to move locally, the server (which didn't receive the movement) would snap the client back to the original position.
2.  **Performance Bottleneck:** Sending a `ServerRpc` every single frame (60+ times/sec) to move caused network congestion, resulting in slow or unresponsive movement.

## Solution Implemented: Server-Authoritative Input State

We moved away from "Client Transform Authority" and "Per-Frame RPCs" to a **Input State Synchronization** pattern.

### How it works:

1.  **Client Side:**
    - Detects input (WASD).
    - Only sends a `ServerRpc` when the **input changes** (e.g., pressing 'W', releasing 'W').
    - Does _not_ move the Transform directly.
2.  **Server Side:**
    - Receives the input vector via RPC.
    - Stores this input in a variable (`_serverInput`).
    - In `Update()`, the Server continuously moves the player based on the stored input.
3.  **Synchronization:**
    - The `NetworkTransform` component (Server Authoritative) automatically syncs the resulting position to all clients.

### Benefits:

- **Bandwidth Efficient:** RPCs are only sent on key press/release, not every frame.
- **Smooth Movement:** The server calculates movement every frame using `Time.deltaTime`, ensuring consistent speed regardless of network latency.
- **Secure:** The server has full control over the player's position (prevents speed hacking).

---

## Boundaries & Obstacles Added

### Boundary.cs

- Attach this script to your **Player** prefab.
- Clamps player position to stay within defined bounds.
- Default: X: -8 to 8, Y: -4.5 to 4.5 (adjust in Inspector).

### Creating Obstacles (Manual Steps)

1.  **Create Obstacle:** Hierarchy -> 2D Object -> Sprites -> Square.
2.  **Position it:** Move to center of play area.
3.  **Add Collider:** Add Component -> Box Collider 2D.
4.  **Make it Static:** In Inspector, set as "Static".
5.  **Ensure Player has Collider:** Player prefab should have Circle Collider 2D.
6.  **Add Rigidbody2D to Player:** Add Component -> Rigidbody2D.
    - Set **Body Type** to **Kinematic** (so it doesn't fall).
    - This enables collision detection.
