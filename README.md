# iMotions Varjo Integration v2.1.6

This document provides an overview of the *iMotions Varjo Integration* developed by Three Space Lab, Inc. This software takes the form of a Unity Package Manager package for use alongside the *Varjo XR Plugin for Unity*.

## Version Log

2026-11-13: v2.1.6 Bundle Varjo XR Plugin 3.7.3 (XR-4 support); requires Unity 2021.3 or newer  
2026-11-12: v2.1.5 Add XR-3 and XR-4 to Target Headset Model  
2026-10-27: v2.1.4 Support Unity 2020.3 again, alongside 2021.3 and 2022.3  
2023-04-19: v2.1.3 Update to 2021.3.x
2022-04-26: v2.1.2 Fix GazePoint disconnection errors
2022-04-16: v2.1.1 Fix Hand Tracking Samples
2022-03-10: v2.1.0 Add support for Varjo Aero, HDRP
2021-06-11: v2.0.1 Change magic values, add flatscreen camera  
2021-05-25: v2.0.0 Gaze + collision triggers, UPM package distribution    
2021-05-04: v1.2 Send uncalibrated gaze data  
2021-04-29: v1.1 Support for Unity 2020.3.x  
2019-05-06: v1.0 Initial release, Unity 2018.x  

More details can be found in the [Changelog] below.

## Overview

Our documentation covers the following topics:

* [Adding the *iMotions Varjo Integration* to a Unity project](#adding-the-integration-to-a-project)
* [Understanding the behavior and output of the gaze data server](#gaze-data-server)
* [Using realtime gaze data within an application without breaking iMotions support](#using-gaze-data-for-application-features)
* [Using *Gaze* and *Collision Triggers* with the iMotions *External Events API*](#triggers)

## Adding the integration to a project

### Prerequisites

__System prerequisites__

Make sure you are running the latest version of __Varjo Base__, which you can download directly from Varjo by logging into your account. Make sure to check your installed __Varjo Base__ version in the _System_ tab of Varjo Base if you already have it installed. You must have version _3.1.0.0_ or newer--if it reads _2.x.x.x_, you must fully uninstall it and redownload the latest version from Varjo, as this older version cannot update automatically. The latest version as of this writing is Varjo Base _3.5.0.5_.

__Unity prerequisites__

Please ensure that you are using a supported Unity version. This integration supports Unity 2021.3, 2022.3 and Unity 6 (tested up to 6000.6). Unity 2020.3 is no longer supported, because the bundled Varjo XR Plugin 3.7.3 requires Unity 2021.3 or newer; use v2.1.5 for Unity 2020.3. Other versions may work but are not explicitly supported.

A supported Varjo Plugin version is included with this package and will be automatically installed when this package is imported. The included version is _3.7.3_. If you wish to update to a newer version of the Varjo XR Plugin for Unity, this may work, but is not guaranteed.

The Varjo plugin integrates with the Unity `XR Plugin Management` framework. This plugin includes prefabs demonstrating usage of this integration with head-tracking-only applications on Varjo headsets. See below for details.

__*[optional]* Hand Tracking (Ultraleap)__:  
For hand tracking you will need to install the Ultraleap SDK for Unity modified by Varjo for your target headset. Please note that although the Varjo instructions indicate support for hand tracking on the _VR-2 Pro_ headset, as of the time of writing the modules they provide are incompatible with the latest Varjo plugin, and the latest Unity, so we can only guarantee hand tracking support for the _VR-3_ headset. The instructions from Varjo [here](https://developer.varjo.com/docs/unity-xr-sdk/hand-tracking-with-varjo-xr-plugin) are modified below. We currently provide our own fork of the Varjo XR-3 / VR-3 hand tracking repository due to the use of now-obsolete unity APIs.

1. Close your Unity project
2. Download the Unity plugin for your headset:
    - [Varjo XR-3 / VR-3 Ultraleap SDK for Unity](https://github.com/threespace/XR3-VR3-UnityModules)
    - _Note that due to a deprecated Unity API, we link our own fork of the Varjo Ultraleap modules. You can also try the [original Varjo XR-3 / VR-3 Ultraleap SDK for Unity](https://github.com/varjocom/XR3-VR3-UnityModules) which may have been updated since the time of writing._
3. Copy the _Assets_ folder from the SDK to your project folder

Varjo's instructions continue with instructions for configuring the `Leap XR Service Provider` and the `Device offset mode`, which you may safely ignore. The *iMotions Varjo Integration* handles the hand tracking offset automatically through the `Varjo Hand Tracking` component to make sure the hand tracking matches up with the user's actual hands. This is already configured in the `[Varjo + iMotions (XRRig + Hand Tracking)]` prefab.

### Steps

The *iMotions Varjo Integration* is distributed as a Unity Package Manager package. This is new with v2.x, so if you are upgrading from a previous version of this integration package, this will be different from the old installation instructions.

__Install the package:__

1. In Unity, open the Package Manager window.
1. Click the __+__ icon in the top left and select __Add package from tarball__.
1. Navigate to the `com.threespacelab.imotions.varjointegration-v2.1.x.tgz` file you extracted alongside this README and click __Open__.

__Import Samples:__

1. In the package manager window, select `3SL: iMotions Varjo Integration` from the left.
1. Click the `Samples` dropdown window in the panel on the right.
1. Click __Import__ next to the samples you wish to import. Note that there are separate bundles of samples for the built-in render pipeline, HDRP, and hand-tracking for each of the supported render pipelines.
1. Open any of the sample scenes under `Assets → Samples → 3SL_ iMotions Varjo Integration → 2.1.x`

Your project should now be ready to go.

__Use the Prefabs:__

To use the prefabs independently of the sample scenes, you must still import the appropriate samples, as described above. Most of the prefabs are specific to the render pipeline you have chosen.
Each of the sample folders has a `Prefabs` subfolder which contains the prefabs for that sample set--you can use these in your own scenes as desired. 

Additionally, under `Packages → 3SL: iMotions Varjo Integration → Prefabs` you can find `[Varjo Gaze Server]`, and under `Packages → 3SL: iMotions Varjo Integration → Prefabs → Extras` you can find `[Gaze Data Replay]`, which is explained further below.

### Configuring the *iMotions Varjo Integration*

Plugin-wide settings are provided through the Unity `Project Settings` Menu (Navigate to `Edit → Project Settings`) under the header `3SL → iMotions Varjo Integration`. Here you can configure the behaviour of the plugin across the application. The available settings are:

__Calibration Shortcut:__ Set this to any key you wish to use to start Varjo's full eye tracking calibration sequence. Defaults to `F1`.  

__Gaze Output Filter Type:__ This setting allows you to control Varjo's built-in gaze smoothing (filtering). Defaults to "None" which disables smoothing and sends raw gaze data. You can set this to "Standard" to enable Varjo's gaze smoothing.

__Gaze Output Frequency:__ This setting allows you to control what eye tracking frequency to request from Varjo. The options are 100Hz, 200Hz, or "Maximum Supported"--note that only the VR-3, XR-3, XR-4 and Aero headsets support 200Hz eye tracking, and the settings window will display an error if you select an incompatible eye tracking frequency for the current target headset.

__Target Headset Model:__ This setting allows you to specify the target headset for your application. This is used by the plugin to determine which features should be made available. For instance, hand tracking is only available on the VR-3 and XR-3, and 200Hz eye tracking only on the VR-3, XR-3, XR-4 and Aero, so targeting a different headset will either disable the feature or warn you if you attempt to use unsupported features.

__Enable Hand Tracking:__ Choose whether or not to enable hand tracking for this project. Note that this option is only available if your headset target is VR-3 or XR-3. If enabling this setting causes compiler errors, make sure you follow the instructions for installing the [Varjo XR-3 / VR-3 Ultraleap SDK for Unity](#prerequisites).

### Testing

You can press "play" at any time to start your Unity project. You should see a message appear in the console stating that the TCP server is now listening for clients.

For convenience, we also provide a file of recorded gaze data that you can replay in place of real-time data. This can be useful for debugging your project without having to wear and calibrate the headset. If you would like to use this tool, follow these steps.

If you are using the `[Varjo + iMotions (XRRig)]` prefab:

1. Find the `[Gaze Data Replay]` child of the root of `[Varjo + iMotions (XRRig)]` in your scene (or the variant you are using).
1. Set the `[Gaze Data Replay]` GameObject active to enable the `Varjo Proto Replayer` component.
1. If desired, check the `Play On Start` and/or `Loop` options on the `[Gaze Data Replay]` instance.
1. Press "Play" to start your Unity project. If you have selected `Play On Start`, recorded gaze data should immediately begin playing. Otherwise, press the toggle key (`P` by default) to start playing the data.

If you are not using the `[Varjo + iMotions (XRRig)]` prefab:

1. In your `Project` tab, navigate to the `Packages → 3SL: iMotions Varjo Integration → Prefabs → Extras` folder. You should see the `[Gaze Data Replay]` prefab.
1. Drag and drop the `[Gaze Data Replay]` anywhere in your scene.
1. If desired, check the `Play On Start` and/or `Loop` options on the `[Gaze Data Replay]` instance.
1. Press "Play" to start your Unity project. If you have selected `Play On Start`, recorded gaze data should immediately begin playing. Otherwise, press the toggle key (`P` by default) to start playing the data.

The replay system will function regardless of whether a Varjo HMD is connected. Note that if the Varjo software is active and the HMD is in standby mode, you will experience a low framerate in the Unity Editor. To resolve this, either end the Varjo process or press one of the buttons on the HMD to bring it out of standby.

### Building

Simply follow the normal Unity steps to create a build of your project.

You should see a firewall prompt the first time you run a build that includes the gaze server. We recommend granting firewall permissions on both private and public networks. If these permissions are accidentally denied, we recommend starting *Windows Defender Firewall with Advanced Security* and modifying the `Inbound Rules`.

If you are unable to connect iMotions to your build, check the build's `Player.log` file ([see manual](https://docs.unity3d.com/Manual/LogFiles.html)) for socket exceptions. Note that the TCP server will not be able to start if its specified socket is already in use; this often happens when the Unity Editor has recently launched a server on the same port. If this issue occurs, try closing the Unity Editor, waiting for a short time, and reopening your build.

## Gaze data server

### Implementation of GazePoint

We implement a partial version of the [GazePoint API v2.0](https://www.gazept.com/dl/Gazepoint_API_v2.0.pdf) to broadcast gaze data in a format that iMotions can interpret.

Our server currently ignores configuration messages. It will maintain the same behavior regardless of any `<SET ... />` mesages sent by the client.

Each GazePoint record emitted by our server begins with `<REC ` and ends with `.>\r\n`. These messages are sent as ASCII-encoded strings.

#### Timing

Each GazePoint record has a counter attribute, `CNT`, which is intended to inform the client in the event that records are missing or out-of-order. We initialize a counter at zero when the server is started and increment it every time a gaze data point is passed to the server. This increment is applied regardless of whether the data point is valid or any clients are connected.

The GazePoint API specifies a `TIME` attribute denominated in seconds; however, iMotions expects this attribute to instead be denominated in milliseconds. The Varjo plugin emits data points with a `captureTime` field, which is a 64-bit integer denominated in nanoseconds.  Our software records the `captureTime` of the first valid data point as our `initialCaptureTime`. In converting each data point to GazePoint format, we subtract the `initalCaptureTime` from that record's `captureTime` and convert the result to milliseconds; we later write this value as a string with seven significant digits. The timestamps for debugging data played back through the `Varjo Proto Replayer` will replace any real eye data if any is being captured. Real eye data will resume when mock eye data playback finishes.

#### Point of Gaze

GazePoint uses fractional screen coordinates for point-of-gaze information. We compute point-of-gaze for each eye with reference to a first-person screen camera in order to populate the following attributes:

* Left eye PoG (`LPOGX`, `LPOGY`, `LPOGV`)
* Right eye PoG (`RPOGX`, `RPOGY`, `RPOGV`)
* "Best" eye PoG (`BPOGX`, `BPOGY`, `BPOGV`), based on the combined `GazeData.gaze` ray

Note that the GazePoint y-coordinate increases from top to bottom of the screen, whereas Unity screen coordinates increase from bottom to top. We correct this by taking `y = 1-y` when converting between formats.

The first-person screen camera is represented in your Unity scene by a `PointOfViewMapper` component, such as the one attached to the provided `[Varjo PoV Camera]` prefab. The Unity camera on the `[Varjo PoV Camera]` prefab defaults to a 60 degree vertical field of view, which is somewhat larger than the field of view of the VR-1 HMD and may not be vertically centered. Feel free to adjust the FoV or orientation of this camera if you would like a tighter fit around your users' actual field of view.

In order to compute screen-space point-of-gaze for each eye, we first compute 3D point-of-gaze and then project the 3D coordinates into camera space. This requires us to choose a point in 3D space along each eye gaze vector. The `PointOfViewMapper` exposes an `assumedEyeFocusDistance` field, in meters relative to the user, to use as a default per-eye focus distance. Furthermore, if the `useMeasuredFocusDistance` flag is enabled, the `PointOfViewMapper` will use the combined `focusDistance` reported by the Varjo plugin to infer dynamic per-eye distances when that `focusDistance` is available, falling back to `assumedEyeFocusDistance` otherwise. 

#### Attributes containing partial dummy data

* "Left Eye 3D Data" attributes (`LEYEX`, `LEYEY`, `LEYEZ`, `LPUPILD`, `LPUPILV`)
* "Right Eye 3D Data" attributes  (`REYEX`, `REYEY`, `REYEZ`, `RPUPILD`, `RPUPILV`)
  * The positional data here is relative to a camera focal point; the Varjo plugin does not provide this information, so we use dummy data.
  * The pupil dilation attributes, `LPUPILD` and `RPUPILD`, are denominated in meters. The Varjo plugin provides `leftPupilSize` and `rightPupilSize` fields; to quote Varjo's documentation, these are "the values for the size of the pupil between 0 and 1 calculated from knowing largest and smallest possible pupil size on VR-1." At the moment we multiply these value by a magic number to output "plausible" pupil sizes, which are used to populate `LPUPILD` and `RPUPILD`

#### Attributes containing full dummy data

* "Left Eye Pupil" attributes (`LPCX`, `LPCY`, `LPD`, `LPS`, `LPV`)
* "Right Eye Pupil" attributes (`RPCX`, `RPCY`, `RPD`, `RPS`, `RPV`)
  * These attributes relate to the position and scale of each pupil within a camera image; the Varjo plugin does not provide this information, so we use dummy data.

#### Omitted attributes

The following attributes are not included in the XML emitted by our server:

* "Time Tick" (`TIME_TICK`)
  * This is the CPU time tick at capture time, which is not provided by the Varjo plugin.
* "Fixation POG" attributes (`FPOGX`, `FPOGY`, `FPOGD`, `FPOGID`, `FPOGV`)
  * This would require some fixation filter to be implemented within each supporting program. It is also not especially meaningful given a 6DoF viewpoint in a 3D environment.
* "Cursor position" attributes (`CX`, `CY`, `CS`)
  * While easily added, the position of the cursor is generally not relevant for use with an HMD.
* "User data" (`USER`)
  * This is custom user-provided data.

## Using gaze data for application features

This section will provide a brief overview of how the *iMotions Varjo Integration* handles gaze data, how this differs from the behavior of the underlying *Varjo Plugin for Unity*, and how developers using our integration should retrieve gaze data for real-time use within an application.

### Characteristics of the Varjo plugin

The Varjo plugin provides two methods for acquiring gaze data:

```{csharp}
[DllImport("VarjoUnity")] public static extern GazeData GetGaze();
[DllImport("VarjoUnity")] public static extern int GetGazeList(out List<GazeData> data);
```

* `GetGaze` returns the most recent `GazeData` frame. However, calling `GetGaze` appears to completely clear the queue used by `GetGazeList`.
* `GetGazeList` will return all as-yet unconsumed `GazeData` frames from a queue internal to the Varjo plugin. This internal queue is global, so a given `GazeData` frame will be returned by `GetGazeList` *at most once* across your entire program.

For cases in which you just need a "current" gaze value to evaluate some logic on each frame (e.g. showing a dot where the user is looking), `GetGaze` may be sufficient. However, the Varjo system will typically collect several gaze points per Unity `Update` cycle, and research and analytics it is desirable to gather all the data without omissions.

### Our gaze API: VarjoGazeMonitor

To provide a reliable basis for eye-tracking applications, we provide a singleton component class: `VarjoGazeMonitor`. `VarjoGazeMonitor` acts as a layer on top of the Varjo plugin that polls `VarjoEyeTracking.GetGazeList` and re-emits `GazeData` objects for any number of consumers.

Furthermore, `VarjoGazeMonitor` supports the injection of synthetic or recorded gaze data points in place of realtime data from the Varjo plugin. This allows a developer to test eye-tracking functionality without having to wear and calibrate the headset.

By default, `VarjoGazeMonitor` polls the VarjoEyeTracking queue once per Unity `Update`. You can call `VarjoGazeMonitor.Instance.Poll()` from your own code if you would like to emit events more frequently. Note however that `VarjoGazeMonitor` is not currently designed to be thread-safe.

### Usage guidelines

When working with gaze data, we strongly recommend the following usage:

* Use `VarjoGazeMonitor.Instance.GetCurrentGaze()` in place of `VarjoEyeTracking.GetGaze()` or `VarjoEyeTracking.GetGazeList()`.
* Subscribe to `VarjoGazeMonitor.Instance.OnGazeData` to receive each gaze data point when it is polled. (More than one data point may be emitted per `Update`, but this method is always invoked on the Unity main thread.)
* Never call `VarjoEyeTracking.GetGaze` or `VarjoEyeTracking.GetGazeList` from your own code, as this will cause `VarjoGazeMonitor` to miss frames of gaze data.

## Triggers

Starting with `v2.0`, the *iMotions Varjo Integration* includes a set of features which allow for logging of deeper interactions with the virtual environment in the form of the `Trigger` system.

The `Trigger` system uses the __iMotions External Events API__. To set up your iMotions project to support this input, in your iMotions study configuration, under the __Sensors__ tab, check __External Events API__.

There are two types of triggers included in the package: `Gaze` and `Collision`. Both use the `Discrete Marker (version 2)` event type in iMotions. All events are sent as `Discrete Marker` type events, rather than `RecordingSegment{Start,End}` to allow users to analyze Enter and Exit events separately.

Each trigger event is sent via UDP to _iMotions_. The target host and port for these datagrams may be configured on the `External Event Server` component which is attached to the `[Varjo Gaze Server]` GameObject under each `[Varjo + iMotions (...)]` prefab provided.

### Gaze Triggers

Gaze triggers use the discrete marker name format

```
GAZE:<eventType>:<targetName>
```

where `eventType` is either `ENTER` or `EXIT`, and `targetName` can be specified by the developer in the `Trigger Name` field under each `Varjo Gaze Trigger` component.

An example Gaze Trigger event:

```
M;2;;;GAZE:ENTER:BlueCube;;D;\r\n
```

where the marker name that would appear in _iMotions_ is `GAZE:ENTER:BlueCube`.


__Setting up a Gaze trigger__:

For gaze trigger events to be emitted, you must first make sure you have a `Varjo Gaze Trigger Event Source` somewhere in your scene. In all the prefabs provided, this is included on the `[Varjo PoV Camera]` prefab within all the `[Varjo + iMotions (...)]` prefabs.

For the triggers:

1. Pick the object you want to designate as a gaze target.
1. Find or add a `Collider` (e.g. `Sphere Collider`, `Box Collider`, etc.) component to specify the region of space appropriate for this gaze target.
1. Add a `Varjo Gaze Trigger` component to the same `GameObject` that has the `Collider`
1. _[optional]_ Change the default `Trigger Name` to whatever you like. This string will be used in the _Live Markers_ section of the _Annotations_ interface in iMotions.

### Collision Triggers

Collision triggers use the discrete marker name format

```
COLLISION:<eventType>:<eventSourceName>:<triggerName>
```

where `eventType` is either `ENTER` or `EXIT`, `eventSourceName` is specified in the `Event Source Name` field of the `Collision Trigger Event Source` component, and `triggerName` is specified in the `Trigger Name` field of the `Collision Trigger` component.

An example collision trigger event message:

```
M;2;;;COLLISION:EXIT:LeftIndexFingerTip:BlueCube;;D;\r\n
```

where the marker name that would appear in _iMotions_ is

```
COLLISION:EXIT:LeftIndexFingerTip:BlueCube
```

__Setting up a Collision trigger:__

The Collision Trigger system also requires two components: `Collision Trigger Event Source` and `Collision Trigger`. The `Collision Trigger Event Source` must be attached to the player. In the samples provided, the SteamVR controllers are given a `Cursor` component which emits collision trigger events, and in the hand tracking sample, there is a `Collision Trigger Event Source` attached to the tips of each index finger.

__Note:__ the `Collision Trigger` utilizes Unity's `OnTriggerEnter` and `OnTriggerExit` messages--these events will only fire under specific conditions so make sure to carefully read the below instructions on configuring the `Collider` and `Rigidbody` components on the `Collision Trigger Event Source` GameObject.

For the trigger event source:

1. Find or create the GameObject you wish to emit trigger events. If you are using controllers, this could be attached to the `XRRig → Controllers → LeftHand/RightHand` GameObjects, as in the controller samples, or using the LeapMotion `Attachment Hands` GameObjects, as in the hand-tracking samples, or anything else you can imagine.
1. Add a collider component (e.g. `Sphere Collider`, `Box Collider`, etc.). Check the `Is Trigger` checkbox.
1. Add a `Rigidbody` component. Make sure `Use Gravity` is unchecked and `Is Kinematic` is checked.
1. Add the `Collision Trigger Event Source` component.
1. Fill in the `Event Source Name` field to specify the string that will be used to identify collision events from this source in the iMotions interface.

For the triggers: 

1. Pick the object in the scene you want to designate as a collision target.
1. Find or add a `Collider` (e.g. `Sphere Collider`, `Box Collider`, etc.) component to specify the region of space appropriate for thie collision target.
1. Add a `Collision Trigger` component to the same `GameObject` that has the `Collider`
1. _[optional]_ Change the default `Trigger Name` to whatever you like. This string will be used in the _Live Markers_ section of the _Annotations_ interface in iMotions.

## Changelog

### Version v2.1.6 (2026-11-13)

- Bundle Varjo XR Plugin 3.7.3 instead of 2.3.0. 3.7.3 adds support for the Varjo XR-4 headset and needs Varjo Base 4.6 or newer. Projects that have 2.3.0 installed are updated to 3.7.3 when they open.
- Requires Unity 2021.3 or newer (the minimum for Varjo XR Plugin 3.7.3). Unity 2020.3 projects should stay on v2.1.5.
- Varjo XR Plugin 3.7.3 also installs AR Foundation 5.1.3 (com.unity.xr.arfoundation) from the Unity registry.
- Bundled iMotions Integration Core 1.0.4 is signed.

### Version v2.1.5 (2026-11-12)

- Add XR-3 and XR-4 to Target Headset Model. XR-3 has the same features as VR-3 (200Hz, hand tracking). XR-4 allows 200Hz; hand tracking is not available for XR-4 yet.
- Install the bundled packages (iMotions Core, Varjo XR Plugin) one after the other. Adding them at the same time gave an "exclusive access ... already running" error in the Console.
- Copy the bundled packages to the project's Packages folder and install them from there instead of from Library/PackageCache ("This package is installed in an invalid location" in Unity 6, and "invalid dependencies" after deleting Library). Projects set up by an older version are moved over when they open.
- Remove the leftover Prefabs/HDRP.meta (its folder is empty and not in the package), which gave a ".meta file exists but its folder can't be found" warning on import.
- Bundled Varjo XR Plugin 2.3.0: remove the unused `using UnityEngine.Experimental.XR;` from Runtime/VarjoLoader.cs. That namespace no longer exists in Unity 6.6, where it gave error CS0234 and nothing compiled.
- Add "URP Samples" (Universal Render Pipeline, the default for new Unity 6 projects). The Built-in and HDRP samples show pink in a URP project.
- Built-in Render Pipeline Samples: the scene objects use the sample's own Default material instead of Unity's built-in Default-Material.

### Version v2.1.4 (2026-10-27)

- Support Unity 2020.3 again: Microsoft.Bcl.AsyncInterfaces is only installed on Unity versions before 2021.2
- Use the matching PrefabStageUtility API for each Unity version

### Version v2.1.3 (2023-04-19)

- Update to Unity 2021.3

### Version v2.1.2 (2022-04-26)

- Fix GazePoint disconnection issues (hopefully)
- Update README

### Version v2.1.1 (2022-04-15)

- Fix hand tracking prefabs for BIRP and HDRP

### Version v2.1.0 (2022-03-15)

- Add support for Aero
- Add support for HDRP
- Upgrade to Varjo Base 3.5
- Auto-installer for varjo and imotions core

### Version v2.0.1 (2019-06-11)

- Remove magic value for pupil diameter scaling
- Change dummy data for _{L,R}PC{X,Y}_ GazePoint records to values sensible for the iMotions eye-finder
- Take _{L,R}PV_ records from `VarjoEyeTracking.GazeData.{left,right}Status != VarjoEyeTracking.GazeStatus.Invalid` so the eye finder will give a per-eye binary eye validity preview
- Add flatscreen camera to example prefabs and use it for PoV mappings
- Update README

### Version v2.0.0 (2019-05-25)

- Change from `.unitypackage` distribution to `.tgz` UPM package.
- Add support for UDP Varjo external event API
  - Add `VarjoGazeTrigger` and `CollisionTrigger`

### Version v1.2 (2019-05-04) 

- Don't check if gaze is calibrated. Sends uncalibrated data at around 10Hz until calibrated.

### Version v1.1 (2019-04-29)

- Update to Unity 2020.3.x
- Update to Varjo XR Plugin 2.0.1
- Change recorded eye data playback timestamps (injected data now use continuous timestamps)
- Change default server IP to 127.0.0.1