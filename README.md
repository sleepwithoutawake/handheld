# handheld

A mobile AR project built with Unity and AR Foundation.

## Overview
- Tap on a detected plane to place the `GameBoard` (optional reposition after first placement).
- When an image marker is tracked, an `EnergyCore` is spawned/updated inside the board area.
- `EnergyCore` changes scale and color based on marker orientation.

## Development Environment
- Unity: `6000.3.6f1`
- Main packages:
  - `com.unity.xr.arfoundation 6.3.3`
  - `com.unity.xr.arcore 6.3.3`
  - `com.unity.inputsystem 1.18.0`
  - `com.unity.render-pipelines.universal 17.3.0`

## Project Structure
- `Assets/scripting/BoardPlacement.cs`: Places/moves the board on AR planes.
- `Assets/scripting/BoardMarkerInteraction.cs`: Handles tracked image events and controls `EnergyCore` on the board.
- `Assets/scripting/AutoRotate.cs`: Simple auto-rotation behavior.
- `Assets/XR/`: XR and image tracking assets/settings.
- `Assets/prefab/`: Prefabs such as `GameBoard` and `EnergyCore`.

## Run in Unity Editor
1. Open the project with Unity Hub.
2. Open scene: `Assets/Scenes/SampleScene.unity`.
3. Verify scene references:
   - `BoardPlacement` has `ARRaycastManager` and `GameBoard` prefab assigned.
   - `BoardMarkerInteraction` has `ARTrackedImageManager`, `BoardPlacement`, and `EnergyCore` prefab assigned.
4. Ensure the Reference Image Library used by `ARTrackedImageManager` contains the project marker (see `Assets/XR/marker3.jpg`).
5. Test on an AR-capable Android device (touch simulation can help for partial editor testing).

## Android Build Notes
1. In `File > Build Settings`, select `Android` and click `Switch Platform`.
2. In `Project Settings > XR Plug-in Management`, enable ARCore for Android.
3. Configure package name, minimum SDK, and signing settings, then build APK/AAB.

## Git Workflow
```bash
git add .
git commit -m "your message"
git push
```

## Notes
- Unity-generated folders are ignored via `.gitignore` (`Library/`, `Temp/`, `Logs/`, etc.).
- Avoid committing large build artifacts (APK/AAB). Use GitHub Releases or an artifact store for distribution.
