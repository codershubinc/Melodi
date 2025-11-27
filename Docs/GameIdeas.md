# Game Concepts for "Melodi"

Given your current foundation (2D Multiplayer, Netcode, Android Touch Controls, Procedural Environment), here are 4 game design directions you could take.

## 1. Melodi Arena (Rhythm Combat)

_Leveraging the name "Melodi"_

- **The Hook:** You can only Move or Attack on the **beat** of the music.
- **Gameplay:**
  - The background music has a strong beat.
  - A visual metronome pulses on screen.
  - If you press a button off-beat, your character stumbles (stunned for 0.5s).
  - If you press on-beat, you dash or fire a projectile.
- **Goal:** Hit the opponent 3 times to win the round.

## 2. Stone Breakers (Competitive Gathering)

_Leveraging the procedural stones/walls_

- **The Hook:** The map is filled with breakable stones that hide "Notes" (points).
- **Gameplay:**
  - Players race to smash stones.
  - Some stones are traps (explode and stun you).
  - You can dash into the other player to steal their held Notes before they bank them at a central base.
- **Goal:** Collect the most Notes before the song ends.

## 3. Echo Tag (Stealth/Chase)

_Leveraging the local multiplayer aspect_

- **The Hook:** One player is "The Ghost" (Invisible), the other is "The Hunter".
- **Gameplay:**
  - **The Ghost:** Completely invisible, but every time they move, they emit a "Sound Wave" (visual ripple effect). If they stay still, they are undetectable.
  - **The Hunter:** Has a flashlight cone. If they catch the Ghost in the light, the Ghost is revealed.
- **Goal:** Ghost must survive for 60 seconds. Hunter must tag the Ghost.

## 4. The Tether (Co-op Survival)

_Leveraging the 2 characters "Me" and "Mo"_

- **The Hook:** The two players are physically tied together by a short rope.
- **Gameplay:**
  - The procedural map is a maze of spikes and walls.
  - Players must coordinate movement ("Go left! No, right!") to navigate around obstacles.
  - If the rope stretches too far or hits a sawblade, it snaps and you lose.
- **Goal:** Reach the exit of the maze as fast as possible.

## Recommended Next Steps

Since you already have movement and networking:

1.  **Pick one concept.** (Concept 2 is the easiest to implement with your current "Stone" assets).
2.  **Add a Score Manager:** A simple script to count points/lives.
3.  **Add Interaction:** A button to "Attack" or "Mine".
