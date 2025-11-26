# How to Add Background Music

## Step 1: Import Music

1.  Find a music file (`.mp3`, `.wav`, or `.ogg`).
2.  Drag it into your Unity **Project** window (e.g., `Assets/Audio/`).

## Step 2: Create Music Object

1.  Open your **First Scene** (the one with the Network UI).
2.  Right-click in Hierarchy -> **Create Empty**.
3.  Name it `MusicManager`.
4.  Add Component -> **Audio Source**.
5.  Add Component -> **Background Music** (the script we just created).

## Step 3: Configure Audio Source

1.  Select the `MusicManager`.
2.  In the **Audio Source** component:
    - **AudioClip:** Drag your music file here.
    - **Play On Awake:** Checked.
    - **Loop:** Checked.
    - **Volume:** Adjust to a comfortable level (e.g., 0.5).

## Step 4: Test

1.  Play the game.
2.  The music should start.
3.  When you click "Host" or "Client" and the scene changes, the music should **keep playing** without restarting!
