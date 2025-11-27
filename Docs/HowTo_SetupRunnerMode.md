# How to Setup the "Two Halves" Runner Mode

I have implemented the scripts for the split-screen runner mode. Follow these steps to activate it in Unity.

## 1. Create the Obstacle Prefab

1.  Right-click in the Hierarchy -> **2D Object** -> **Sprites** -> **Square**.
2.  Name it `MovingObstacle`.
3.  Change its **Color** to Red (so it looks dangerous).
4.  Add Component: **Box Collider 2D**.
    - Check **Is Trigger**.
5.  Add Component: **Network Object**.
6.  Add Component: **Moving Obstacle** (Script).
7.  Drag this object from the Hierarchy into your `Assets/Prefabs` folder to make it a Prefab.
8.  Delete it from the scene.

## 2. Register the Prefab

1.  Select your **NetworkManager** object in the scene.
2.  Find the **NetworkPrefabs** list.
3.  Click **+** and drag your `MovingObstacle` prefab into the slot.
    - _Note: If you forget this, the obstacles won't spawn on clients!_

## 3. Add the Spawner

1.  Select the **NetworkManager** (or create a new empty object called `GameManager`).
2.  Add Component: **Obstacle Spawner** (Script).
3.  Drag your `MovingObstacle` prefab into the **Obstacle Prefab** slot.
4.  Adjust settings if needed (Spawn Interval, Speed).

## 4. Play!

- **Host** starts in the **Top Lane**.
- **Client** starts in the **Bottom Lane**.
- Obstacles move Right -> Left.
- **Score** increases over time.
- **Hitting an obstacle** reduces score by 10.
