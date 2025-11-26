# How to Use Random Player Skins

You can now assign multiple images, and the game will randomly pick one for each player when they join.

## Steps

1.  **Select Player Prefab:**
    - Go to `Assets/` and click on your `Player` prefab.
2.  **Find PlayerNetwork Component:**
    - Look for the **Visual Settings** section.
3.  **Add Sprites:**
    - Locate the **Character Sprites** list.
    - Click the `+` button (or drag the "Size" number up) to add slots.
    - Drag your different character images (Sprites) into these slots.
    - _Example: Add 3 slots and drag "Alien", "Robot", and "Cowboy" sprites into them._
4.  **Disable Random Color:**
    - Ensure **Use Random Color** is unchecked if you want the sprites to look normal.
    - Check it if you want to tint the sprites with random colors (e.g., for team colors later).
5.  **Build & Play:**
    - Rebuild the game.
    - When players join, they will automatically get one of the skins from the list!
