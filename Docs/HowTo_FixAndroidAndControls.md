# How to Fix "No Android Module" & Add Touch Controls

## Part 1: Fixing the Module Issue

Since you have installed the module but Unity doesn't see it, it is a **caching issue**.

1.  **Restart Your Computer:** This is the most reliable way to force Unity Hub and the Editor to re-sync.
2.  **Check Unity Hub Again:** After restart, open Hub -> Installs. Ensure "Android Build Support" still says "Installed".
3.  **Open Project:** Launch Melodi.
4.  **Build Settings:** Check if Android is now available.

## Part 2: Adding Touch Controls (Required for Android!)

Your game currently only uses Keyboard (WASD). I have added the code for Touch Controls, but you need to set up the UI.

### 1. Create the UI Canvas

1.  In the Hierarchy, right-click -> **UI -> Canvas**.
2.  Set **UI Scale Mode** to **Scale With Screen Size**.

### 2. Create Buttons

1.  Right-click Canvas -> **UI -> Image** (Name it "Btn_Up").
2.  Move it to the bottom-left or right of the screen.
3.  Add Component -> **MobileMoveButton**.
4.  **Set Direction:**
    - For Up Button: X=0, Y=1
    - For Down Button: X=0, Y=-1
    - For Left Button: X=-1, Y=0
    - For Right Button: X=1, Y=0
5.  Repeat for all 4 directions.

### 3. Test

- You can test this in the Editor by clicking the buttons with your mouse. The player should move!
