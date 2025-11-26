# How to Use Character Selection

Players can now choose between "Me" and "Mo" before joining the game.

## Setup in Unity Editor

1.  **Select Player Prefab:**
    - Go to `Assets/` and click on your `Player` prefab.
2.  **Configure Sprites:**
    - In the **PlayerNetwork** component, find **Character Sprites**.
    - Set **Size** to **2**.
    - **Element 0:** Drag the sprite for "Me" here.
    - **Element 1:** Drag the sprite for "Mo" here.
3.  **Rebuild:**
    - Build the game again.

## How to Play

1.  Launch the game.
2.  In the Settings menu, you will see a "Choose Character" section.
3.  Select **Me** or **Mo**.
4.  Click **Host** or **Client**.
5.  You will spawn as the selected character!
