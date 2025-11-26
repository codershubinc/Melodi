# How to Add a Custom Player Image

You can now easily replace the default player sprite with your own custom image.

## Step 1: Import Your Image

1.  Find a `.png` or `.jpg` image you want to use.
2.  Drag and drop it into the **Project** window in Unity (e.g., into `Assets/Sprites/`).
3.  Click on the image in Unity.
4.  In the **Inspector**, change **Texture Type** to **Sprite (2D and UI)**.
5.  Click **Apply**.

## Step 2: Assign to Player Prefab

1.  Open your `Assets/Player.prefab`.
2.  Find the **PlayerNetwork** component in the Inspector.
3.  Locate the **Visual Settings** section.
4.  **Custom Sprite:** Drag your new sprite into this field.
5.  **Use Random Color:** Uncheck this if you want your image to show its original colors (otherwise it will be tinted randomly).

## Step 3: Rebuild

1.  Go to **File -> Build Settings**.
2.  Click **Build**.
3.  Your players will now spawn with the custom image!

---

## Advanced: Multiple Skins?

Currently, this sets one image for _all_ players. If you want players to choose different skins, we would need to add a "Skin Selector" UI and sync the choice over the network. Let me know if you want to add that!
