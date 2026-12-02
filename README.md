# iMotions Varjo Integration v2.1.5

Unity package that sends eye tracking data from a Varjo headset to iMotions.
This version is for Unity 2020.3 and for the Varjo VR-1 and VR-2. For newer Unity versions, use [v2.1.6](https://github.com/imotions/iMotions-UnityPlugin/tree/varjo).

## Requirements

- Unity 2020.3, 2021.3, 2022.3 or Unity 6 (tested up to 6000.6)
- Varjo Base 3.1 or newer
- [Git](https://git-scm.com/downloads) installed on the computer (Unity uses it to fetch the package)

## Install

1. Create a new Unity project.
2. In Unity, open "Window" > "Package Manager" ("Window" > "Package Management" > "Package Manager" in Unity 6).
3. Click "+" > "Add package from git URL" ("Install package from git URL" in Unity 6).
4. Paste `https://github.com/imotions/iMotions-UnityPlugin.git#varjo-2.1.5` and click "Add" ("Install" in Unity 6).
   Don't add the Varjo XR Plugin first. The package installs the Varjo XR Plugin and the iMotions Integration Core itself.
5. Wait until the import has finished. A few errors can appear while the bundled packages are still installing; they clear on their own.
   If they don't, save the project and restart Unity.
6. In "Package Manager", select "3SL: iMotions Varjo Integration", open "Samples" and import the set that matches your project's render pipeline:
   - "URP Samples" for a URP project (the default for new projects in Unity 6)
   - "Built-in Render Pipeline Samples" for a Built-in project
   - "HDRP Samples" for an HDRP project

   A sample set for a different render pipeline shows pink.
7. In "Edit" > "Project Settings" > "Player" > "Resolution and Presentation", check "Run In Background".
   Without it, Unity pauses when its window loses focus (for example when you click on iMotions), and iMotions stops receiving gaze data.
