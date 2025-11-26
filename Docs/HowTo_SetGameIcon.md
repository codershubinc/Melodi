# How to Set the Game Icon

You want to use `modu.png` as your game icon. Here is how to set it up.

## Step 1: Import the Icon

1.  **Locate your file:** Find `modu.png` on your computer.
2.  **Import:** Drag and drop `modu.png` into the **Assets** folder in the Unity Project window.
3.  **Configure:** Click on the image in Unity. In the Inspector, ensure **Texture Type** is set to **Sprite (2D and UI)** or **Default**. Click **Apply**.

## Step 2: Assign the Icon

1.  Go to **File -> Build Settings**.
2.  Click **Player Settings** (bottom left).
3.  Select **Player** in the left sidebar.
4.  **Default Icon:**
    - Locate the **Default Icon** field at the top.
    - Drag `modu.png` from your Assets folder into this square box.

## Step 3: Android Specific Icon (Optional)

If you want a specific look for Android (Adaptive Icons):

1.  In Player Settings, scroll down to the **Android Settings** tab (Robot icon).
2.  Expand **Icon**.
3.  Under **Adaptive Icon**, you can assign `modu.png` to the **Foreground** and a color or image for the **Background**.

## Step 4: Build

1.  Close Player Settings.
2.  Click **Build**.
3.  Your installed app will now show the Modu icon!
