# Movement Architecture

## Overview

The movement system in Melodi uses a **Server-Authoritative Input** pattern. This ensures security, consistency, and network efficiency.

## Core Components

### 1. PlayerNetwork.cs

This script handles the input detection and synchronization logic.

- **`_serverInput` (Vector2):** Stores the current input direction on the Server.
- **`_lastSentInput` (Vector2):** Stores the last input sent by the Client (used for optimization).

### 2. NetworkTransform

- **Authority:** Server (Default).
- **Function:** Automatically synchronizes the `transform.position` from the Server to all Clients.
- **Interpolation:** Enabled to ensure smooth visual movement on clients.

## Data Flow

1.  **Input Detection (Client):**

    - The Client (Owner) checks for WASD input in `Update()`.
    - It normalizes the vector to ensure consistent speed diagonally.

2.  **Network Optimization (Client):**

    - The Client compares the current input with `_lastSentInput`.
    - **If Changed:** Calls `UpdateInputServerRpc(newInput)`.
    - **If Same:** Does nothing. This drastically reduces network traffic compared to sending input every frame.

3.  **State Update (Server):**

    - The Server receives the RPC and updates its local `_serverInput` variable.

4.  **Physics/Movement (Server):**

    - In the Server's `Update()` loop, it checks if `_serverInput` has magnitude.
    - It moves the `transform.position` based on `moveSpeed * Time.deltaTime`.

5.  **Synchronization (Network):**
    - The `NetworkTransform` detects the position change on the Server.
    - It broadcasts the new position to all Clients.
    - Clients interpolate to this new position.

## Code Snippet

```csharp
// Client Side
if (IsOwner)
{
    // ... detect input ...
    if (moveDir != _lastSentInput)
    {
        UpdateInputServerRpc(moveDir);
        _lastSentInput = moveDir;
    }
}

// Server Side
if (IsServer)
{
    transform.position += (Vector3)_serverInput * moveSpeed * Time.deltaTime;
}
```

## Future Improvements

- **Client-Side Prediction:** Currently, the client waits for the server to update the position. On high latency connections, this might feel "floaty". Implementing Client-Side Prediction (moving locally immediately and reconciling with server) would improve responsiveness.
