---
title: Move the Camera and Read the Scene
sidebar_position: 5.5
description: Pick a mouse navigation scheme (Quaternar, Blender, Autodesk Fusion, Unity, VBS4 editor), orbit and zoom around the point under the cursor, and read the colour, depth and world position under the cursor in a receiver's view.
---

# Move the Camera and Read the Scene

A receiver's view (see [Stream to a 3D Monitor](./stream-to-a-3d-monitor.md#1-add-a-receiver))
shows the session through the receiver's camera. The mouse and keys move that camera. Under the
cursor, the Visualizer reads the picture's colour and depth, so it can:

- orbit and zoom around the point you point at, not around empty space;
- show what the source app really sends there: colour, distance and position in the room.

## 1. Pick a mouse navigation scheme

1. Click **Settings** (gear, bottom of the left rail) › **Keybindings**.
2. Under **Mouse Navigation**, pick a **Scheme**. Hover a scheme for what it does and how it
   differs from the application it is named after.
3. The mouse map and the keyboard map below the combo show the scheme's buttons and keys.

| Scheme | Orbit | Pan | Zoom (wheel) | Look around |
|---|---|---|---|---|
| **Quaternar** (default) | Left drag on free space, around the point under the cursor | Middle drag | Toward the point under the cursor | Right drag |
| **Blender** | Middle drag, around the view centre | Shift + middle drag | Toward the view centre | Right drag |
| **Autodesk Fusion** | Shift + middle drag, around the point under the cursor | Middle drag | Toward the point under the cursor | Right drag |
| **Unity** | Alt + left drag, around the view centre | Middle drag | Toward the view centre | Right drag |
| **VBS4 editor** | — | Middle drag | Toward the point under the cursor | Right drag |

- **Every scheme:**
  - The plain left button does the same thing: on free space it orbits, over an app volume or a
    panel it acts on that volume or panel.
  - The keys fly the camera (by default **W A S D** move, **R / F** up and down, **Q / E** turn,
    **Shift** faster).
  - The simulated hand stays on **Space** (hold) and **H** (toggle).
- **Extra gestures per scheme:**
  - **Quaternar:** Ctrl + middle drag dollies, and a middle double-click fixes the orbit point
    where you clicked.
  - **Blender:** Alt + middle click centres the view on the point under the cursor.
  - **Autodesk Fusion:** a middle double-click frames the point under the cursor.
- **Keys:** to rebind a key, click it in the keyboard map and press the new key. Picking another
  scheme after that asks whether to keep your keys.
- **VBS4 editor:** its middle-drag pan and wheel zoom are placeholders until they are checked
  against VBS4.

## 2. Orbit and zoom around what you point at

- **The orbit point** is the scene point under the cursor when the drag starts. It stays where it
  was on screen while you orbit, even when the scene under the cursor changes during the drag.
- **The wheel** moves the camera 15 % of the way toward the point under the cursor per notch. It
  never passes the point: it stops 0.1 m in front of it.
- **Where there is no depth** (empty background, or a source that sends colour only), the camera
  orbits and zooms around a point along the cursor's direction, at the last orbit distance (3 m at
  first).
  - A receiver whose stream has no depth at all says so once, in a notification.
  - For orbit and zoom around real geometry, the source app must send depth.
- **A camera path** running in **Controls** › **Paths** locks the mouse out, as it locks out the
  keys.

## 3. Read colour, depth and position under the cursor

1. In the receiver's view, turn on the **crosshair** button in the toolbar above the picture.
   - It is off in the **Basic** UI mode and on from **Developer**, until you switch it.
2. Point at the picture. A strip under it shows, for the eye under the cursor:

   | Field | What it is |
   |---|---|
   | Source · eye · pixel | The receiver, **L** or **R**, and the pixel in that eye's image |
   | Swatch, hex, RGBA | The colour as the source sent it, before the view's display settings |
   | depth | Metres along the camera's view direction, and the stored raw value |
   | world | The point in room coordinates (metres, Y up) |

   - **No depth:** nothing in depth under the cursor, for example the background.
   - **No depth stream:** the source sends no depth.
   - **Off image:** the cursor is beside the picture.
   - A distance is never shown as 0 m.
3. Right-click the strip to copy what it shows. The strip keeps the last reading while the pointer
   is on it:
   - **Copy all** copies the line as text.
   - **Copy world point as camera pose** copies the point as camera pose JSON: **Controls** ›
     **Paste a camera pose** moves the camera there.

- **Freshness:** the reading follows the cursor one or two frames behind. The Visualizer never
  waits for it, so the picture does not slow down.
- **Paused stream:** while the stream is paused, the world point stays on the scene point under
  the cursor, even when you move the camera.
- **Depth resolution:** the depth is the nearest one in a 3 × 3 pixel area around the cursor. On
  an edge it answers with the surface in front, not with a distance between the two surfaces.
