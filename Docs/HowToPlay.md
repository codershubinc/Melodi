# How to Play: Host vs. Client

In Unity Netcode, you don't always need a separate "Server". The most common way to play with friends is using the **Host** mode.

## Option 1: Peer-to-Peer (Easiest)

One player acts as the "Host" (Server + Player 1), and the other joins as a "Client" (Player 2).

### Player A (The Host)

1.  Run the game (`Melodi.x86_64`).
2.  Enter your **Username**.
3.  Click the **Host** button.
    - _What happens:_ This starts the server on your machine AND spawns your player.
4.  **Tell Player B your IP Address.**
    - _Local WiFi:_ Use your local IP (e.g., `192.168.1.5`).
    - _Internet:_ Use your Public IP (Google "what is my ip"). _Note: You must forward Port 7777 UDP on your router._

### Player B (The Client)

1.  Run the game.
2.  Enter your **Username**.
3.  In the IP Box, type **Player A's IP Address**.
4.  Click the **Client** button.
    - _What happens:_ You connect to Player A and spawn into their world.

---

## Option 2: Dedicated Server (Advanced)

Use this if you want a server running 24/7 that nobody plays on directly.

1.  **Server:** Run the game and click **Server**. (No player spawns, it just listens).
2.  **Player A:** Run game -> Enter Server IP -> Click **Client**.
3.  **Player B:** Run game -> Enter Server IP -> Click **Client**.

---

## Troubleshooting Connection

- **Firewall:** If Player B cannot connect, Player A (Host) should check their Windows/Linux Firewall and allow the game (Port 7777 UDP).
- **Port Forwarding:** If playing over the internet, the Host **MUST** forward UDP Port 7777 in their router settings.
