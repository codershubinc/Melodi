# Troubleshooting: "No Android Module Loaded" on Linux

## Symptom: Compilation Errors

If you see errors like:

> `error CS0234: The type or namespace name 'AndroidExternalToolsSettings' does not exist in the namespace 'UnityEditor.Android'`

This confirms that the **Android Build Support module is NOT installed** or is corrupted. Unity is trying to compile Android-specific code but cannot find the Android libraries.

## Symptom: "Download failed: There is not enough storage"

If you tried to install the module and saw this error, it is likely because your **`/tmp` directory is full**. Unity downloads temporary files there before installing.

### Fix for Storage / Tmp Issue

1.  **Reboot your computer.** This usually clears the `/tmp` folder on Linux.
2.  **Check disk space:** Ensure you have at least 5-10GB free on your main drive.
3.  **Retry Installation:** Open Unity Hub and try adding the Android Build Support module again.

## 1. Check External Tools

1.  In Unity, go to **Edit -> Preferences**.
2.  Click on **External Tools**.
3.  Scroll down to the **Android** section.
4.  **Are the checkboxes for JDK, SDK, and NDK checked?**
    - **If they are missing entirely:** Unity definitely hasn't loaded the module. Go to Step 2.
    - **If they are there but have errors:** Uncheck "JDK/SDK/NDK installed with Unity" and try to browse to the paths manually if you know them.

## 2. Verify Installation Folder

Since you are on Linux, let's check if the files are actually there.

1.  Open your file manager.
2.  Navigate to your Unity installation. It is usually at:
    `~/Unity/Hub/Editor/6000.2.11f1/Editor/Data/PlaybackEngines/`
3.  **Do you see a folder named `AndroidPlayer`?**
    - **NO:** The installation failed or is in a different location. **Re-install the Editor (Step 3).**
    - **YES:** The files are there, but Unity isn't seeing them. This might be a permissions issue.

## 3. The "Nuclear" Option (Recommended)

Since the link between Hub and Editor seems broken, the fastest fix is often to reinstall the Editor version.

1.  Close Unity.
2.  Open **Unity Hub**.
3.  Go to **Installs**.
4.  Click the **Gear Icon** next to `6000.2.11f1` -> **Uninstall**.
5.  Once gone, click **Install Editor**.
6.  Select `6000.2.11f1` (or the recommended version).
7.  **CRITICAL:** In the modules list, check **Android Build Support** (and OpenJDK/SDK/NDK) **RIGHT NOW**. Do not wait to add it later.
8.  Let it install everything together.

## 4. Linux Specifics

If you installed Unity via **Flatpak** or **Snap**, the modules might be separate packages you need to install from your software center, not from Unity Hub.

- _Recommendation:_ Use the official Unity Hub `.AppImage` or `.deb` from the Unity website for the best experience.
