# How to Build for Android

Based on your screenshot, you are missing the **Android Build Support** module. Here is how to fix that and build your game for Android.

## Step 1: Install Android Module

1.  **Close Unity** completely.
2.  Open **Unity Hub**.
3.  Go to the **Installs** tab.
4.  Find the Unity version you are using for Melodi.
5.  Click the **Gear Icon** (or 3 dots) -> **Add Modules**.
6.  Scroll down and check **Android Build Support**.
    - _Make sure to also expand it and check **OpenJDK** and **Android SDK & NDK Tools** if they are not selected._
7.  Click **Install**. This will take a while.

## Step 2: Switch Platform

1.  Open your project in Unity.
2.  Go to **File -> Build Settings**.
3.  Click on **Android** in the list.
4.  Click the **Switch Platform** button (bottom right).
    - _This will re-import your assets for Android, which might take some time._

## Step 3: Player Settings

1.  In Build Settings, click **Player Settings** (bottom left).
2.  Under **Player -> Android (Robot icon)**:
    - **Company Name:** Change this from "DefaultCompany" to something else (e.g., "CodersHub").
    - **Product Name:** Melodi.
    - **Package Name:** Scroll down to "Other Settings" -> "Identification". It should look like `com.CodersHub.Melodi`.
    - **Scripting Backend:** For best performance, use **IL2CPP** (and check **ARM64** under Target Architectures), but **Mono** is faster to build for testing.

## Step 4: Build APK

1.  Go back to **Build Settings**.
2.  Click **Build**.
3.  Choose a folder (e.g., `Builds/Android/`) and name your file `Melodi.apk`.
4.  Unity will generate the APK file.

## Step 5: Testing on Phone

1.  Transfer the `Melodi.apk` to your Android phone (via USB, Google Drive, etc.).
2.  Install it (you may need to enable "Install from Unknown Sources").
3.  **Connecting to Host:**
    - Make sure your Phone and PC are on the **same Wi-Fi**.
    - On PC: Open Command Prompt/Terminal and type `ipconfig` (Windows) or `ip addr` (Linux) to find your **Local IPv4 Address** (e.g., `192.168.1.5`).
    - On Phone: Open Melodi, type that IP address into the "IP Address" field, and click **Client**.
