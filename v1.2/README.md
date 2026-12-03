# README

This document provides an overview of the *iMotions Vive Pro Eye integration* developed by CoVR Solutions. This software takes the form of a Unity package for use alongside the *Vive SRanipal Eye SDK for Unity*.

Our documentation covers the following topics:

* Adding the *iMotions Vive Pro Eye integration* to a Unity project
* Understanding the behavior and output of the gaze data server
* Using realtime gaze data within an application

## Adding the integration to a project

### Prerequisites

If you have not previously used a Vive Pro Eye with your computer, follow the [official instructions](https://www.vive.com/eu/support/vive-pro-eye/category_howto/installing-eye-tracking-software.html) to install the Vive SRanipal eye tracking software. We suggest confirming that your eye tracking is fully functional before moving on to Unity.

The minimum supported Unity version for the *Vive SRanipal Eye SDK* is 2017.4.17. Please ensure that you are using this or a newer version.

Before adding the integration plugin, first prepare your project by installing the SRanipal Eye SDK for Unity. The integration plugin was developed for use with version 1.0.1.0 of the SDK; please note that later versions of the SDK may include breaking changes. You can download the SDK at [this page](https://developer.vive.com/resources/knowledgebase/vive-sranipal-sdk/); after unzipping the SDK, locate the `Vive-SRanipal-Unity-Plugin.unitypackage` file and import it into your Unity project.

The *iMotions Vive Pro Eye integration* uses C# 6 language features. Make sure your project's `Scripting Runtime Version` is set to `.NET 4.x Equivalent`. This is the default in Unity 2018.3 and newer. You can view or edit this setting in the `Project Settings` window under `Player/Other Settings`.

#### Note on SteamVR

The SteamVR Unity Plugin is not required to use the Vive Pro Eye with eye tracking and head tracking in Unity. However, you may want to add it to your project to allow the use of handheld controllers or Vive trackers.

If you would like to include the SteamVR plugin, you can import its unitypackage before or after importing ours. If you experience script errors after importing the SteamVR plugin, double-check that your `Scripting Runtime Version` is set to `.NET 4.x Equivalent` as this may have been overwritten.

We have included two additional prefabs that integrate version 1.2.3 of the SteamVR plugin. The `[ViveSR + iMotions + SteamVR (CameraRig)]` prefab uses the basic SteamVR CameraRig, which provides simple access to controller tracking. The `[ViveSR + iMotions + SteamVR (Player)]` prefab incorporates the Player from the SteamVR Interaction System, which allows the use of SteamVR's teleporting and hand interaction systems out-of-the-box.

The *iMotions Vive Pro Eye integration* is also compatible with version 2 of the SteamVR plugin, but prefabs are not provided for this version.

### Steps for setting up your project

1. (Optional) If desired, import the SteamVR Unity Plugin v1.2.3.
1. Import the Vive SRanipal Eye SDK for Unity.
1. In your `PlayerSettings` menu, under the `XR Settings` tab, ensure that `Virtual Reality Supported` is checked and `OpenVR` is present in the list of SDKs. Under the `Other Settings` tab, ensure that `Scripting Runtime Version` is set to `.NET 4.x Equivalent`.
1. Import the `iMotions-ViveProEye-integration.unitypackage` file into your project.
1. In your `Project` tab, navigate to the `CoVR/ViveSRIntegration-Extras/Example` folder and open the `Example-iMotions-ViveSR` scene.
1. Press the play button and verify that everything is working as expected.

Your project should now be ready to go. If you have imported the SteamVR Unity Plugin, you may also want to open the `Example-iMotions-ViveSR-SteamVR` scene under `CoVR/ViveSRIntegration-Extras/Example-SteamVR` for an example of teleportation.

You can use either example scene as a starting point. If you want to set up your own scene from scratch, you can do so with the following steps:

1. Create a new scene.
1. In your `Project` tab, navigate to the `CoVR/ViveSRIntegration/Prefabs` folder. You should see the `[ViveSR + iMotions]` prefab.
1. Drag and drop the `[ViveSR + iMotions]` prefab into your scene.
1. Double-check that the `[ViveSR + iMotions]` object is at position (0,0,0), if desired, and that the default Unity `Main Camera` is disabled or deleted.

### Testing

You can press "play" at any time to start your Unity scene. You should see a message appear in the console stating that the TCP server is now listening for clients.

For convenience, we also provide a file of recorded gaze data that you can replay in place of real-time data. This can be useful for debugging your project without having to wear and calibrate the headset. If you would like to use this tool, follow these steps:

1. Find the `[ViveSR + iMotions]` object (or SteamVR variant) in your scene.
1. In the Hierarchy tab, select the `[ViveSR Gaze Data Replay]` object under `[ViveSR + iMotions]`.
1. Tick the checkbox in the Inspector tab to enable the `[ViveSR Gaze Data Replay]`.
1. If desired, check the `Play On Start` and/or `Loop` options on the `ViveSR Replayer` component.
1. Press "Play" to start your Unity scene. If you have selected `Play On Start`, recorded gaze data should immediately begin playing. Otherwise, press the toggle key (`P` by default) to start playing the data.

The replay system will function regardless of whether a Vive Pro Eye HMD is connected.

### Building

Simply follow the normal Unity steps to create a build of your project.

You should see a firewall prompt the first time you run a build that includes the gaze server. We recommend granting firewall permissions on both private and public networks. If these permissions are accidentally denied, we recommend starting *Windows Defender Firewall with Advanced Security* and modifying the `Inbound Rules`.

If you are unable to connect iMotions to your build, check the build's `output_log.txt` file ([see manual](https://docs.unity3d.com/Manual/LogFiles.html)) for socket exceptions. Note that the TCP server will not be able to start if its specified socket is already in use; this often happens when the Unity Editor has recently launched a server on the same port. If this issue occurs, try closing the Unity Editor, waiting for a short time, and reopening your build.

## Gaze data server

### Implementation of GazePoint

We implement a partial version of the [GazePoint API v2.0](www.gazept.com/dl/Gazepoint_API_v2.0.pdf) to broadcast gaze data in a format that iMotions can interpret.

Our server currently ignores configuration messages. It will maintain the same behavior regardless of any `<SET ... />` mesages sent by the client.

Each GazePoint record emitted by our server begins with `<REC ` and ends with `.>\r\n`. These messages are sent as ASCII-encoded strings.

#### Timing

Each GazePoint record has a counter attribute, `CNT`, which is intended to inform the client in the event that records are missing or out-of-order. We initialize a counter at zero when the server is started and increment it every time a gaze data point is passed to the server. This increment is applied regardless of whether the data point is valid or any clients are connected.

The GazePoint API specifies a `TIME` attribute denominated in seconds; however, iMotions expects this attribute to instead be denominated in milliseconds. The SRanipal plugin emits data points with a `timestamp` field, which is a 32-bit integer. (A comment in the SRanipal code indicates that this should be in milliseconds, but the values appear to be in nanoseconds.)  Our software records the `timestamp` of the first data point as our `firstTimestamp`. In converting each data point to GazePoint format, we subtract the `firstTimestamp` from that record's `timestamp` and convert the result to milliseconds; we later write this value as a string with seven significant digits.

#### Point of Gaze

GazePoint uses fractional screen coordinates for point-of-gaze information. We compute point-of-gaze for each eye with reference to a first-person screen camera in order to populate the following attributes:

* Left eye PoG (`LPOGX`, `LPOGY`, `LPOGV`)
* Right eye PoG (`RPOGX`, `RPOGY`, `RPOGV`)
* "Best" eye PoG (`BPOGX`, `BPOGY`, `BPOGV`), based on the `VerboseData.combined` object

Note that the GazePoint y-coordinate increases from top to bottom of the screen, whereas Unity screen coordinates increase from bottom to top. We correct this by taking `y = 1-y` when converting between formats.

The first-person screen camera is represented in your Unity scene by a `PointOfViewMapper` component, such as the one attached to the provided `Screen Camera` under the `[ViveSR + iMotions]` prefab. The Unity camera on the `Screen Camera` object defaults to a 60 degree vertical field of view, which is somewhat larger than the field of view of the Vive Pro HMD and may not be vertically centered. Feel free to adjust the FoV or orientation of this camera if you would like a tighter fit around your users' actual field of view.

If your application is not running in borderless fullscreen mode, there will be a discrepancy between the reported point-of-gaze coordinates and the position of visual elements in a screen-capture video. To prevent this issue, our example scenes and prefabs include an *EnableFullScreen* script which forces Unity to run in borderless fullscreen at maximum resolution.

In order to compute screen-space point-of-gaze for each eye, we first compute 3D point-of-gaze and then project the 3D coordinates into camera space. This requires us to choose a point in 3D space along each eye gaze vector. The `PointOfViewMapper` exposes an `assumedEyeFocusDistance` field, in meters relative to the user, to use as a default per-eye focus distance. Furthermore, if the `useMeasuredFocusDistance` flag is enabled, the `PointOfViewMapper` will use the combined `ConvergenceDistance` reported by the SRanipal plugin to infer dynamic per-eye distances when that `ConvergenceDistance` is available, falling back to `assumedEyeFocusDistance` otherwise. 

#### Attributes containing partial dummy data

* "Left Eye 3D Data" attributes (`LEYEX`, `LEYEY`, `LEYEZ`, `LPUPILD`, `LPUPILV`)
* "Right Eye 3D Data" attributes  (`REYEX`, `REYEY`, `REYEZ`, `RPUPILD`, `RPUPILV`)
  * The positional data here is relative to a camera focal point; the SRanipal plugin does not provide this information, so we use dummy data.
  * The pupil dilation attributes, `LPUPILD` and `RPUPILD`, are denominated in meters. The SRanipal plugin reports pupil diameters in millimeters, so we convert these values to meters and pass them along.

#### Attributes containing full dummy data

* "Left Eye Pupil" attributes (`LPCX`, `LPCY`, `LPD`, `LPS`, `LPV`)
* "Right Eye Pupil" attributes (`RPCX`, `RPCY`, `RPD`, `RPS`, `RPV`)
  * These attributes relate to the position and scale of each pupil within a camera image; the SRanipal plugin does not provide this information, so we use dummy data.

#### Omitted attributes

The following attributes are not included in the XML emitted by our server:

* "Time Tick" (`TIME_TICK`)
  * This is the CPU time tick at capture time, which is not provided by the SRanipal plugin.
* "Fixation POG" attributes (`FPOGX`, `FPOGY`, `FPOGD`, `FPOGID`, `FPOGV`)
  * This would require some fixation filter to be implemented within each supporting program. It is also not especially meaningful given a 6DoF viewpoint in a 3D environment.
* "Cursor position" attributes (`CX`, `CY`, `CS`)
  * While easily added, the position of the cursor is generally not relevant for use with an HMD.
* "User data" (`USER`)
  * This is custom user-provided data.

## Using gaze data for application features

This section will provide a brief overview of how the *iMotions Vive Pro Eye integration* handles gaze data, how this differs from the behavior of the underlying *Vive SRanipal Eye SDK for Unity*, and how developers using our integration should retrieve gaze data for real-time use within an application.

### Characteristics of the Vive SRanipal Eye SDK

The SRanipal API provides one core method for acquiring gaze data:

```{csharp}
[DllImport("SRanipal")] public static extern Error GetEyeData(ref EyeData data);
```

Polling this method is the only available mechanism of fetching gaze data. Furthermore, note that it is **not thread-safe**: calling the method from two threads at roughly the same time will freeze the host process.

### Our gaze API: ViveSRGazeMonitor

To provide an event-oriented basis for eye-tracking applications, we provide a singleton component class: `ViveSRGazeMonitor`. `ViveSRGazeMonitor` acts as a layer on top of the SRanipal plugin that polls `SRanipal_Eye.GetEyeData` and re-emits `EyeData` objects for any number of consumers.

Furthermore, `ViveSRGazeMonitor` supports the injection of synthetic or recorded gaze data points in place of realtime data from the SRanipal plugin. This allows a developer to gaze-based features without having to wear and calibrate the headset.

An instance of `ViveSRGazeMonitor` comes attached to the `[ViveSR + iMotions]` prefab. Referencing the `ViveSRGazeMonitor.Instance` property will create a new `ViveSRGazeMonitor` if none already exists.

#### Sample polling strategy

`ViveSRGazeMonitor` can be configured to poll `GetEyeData` in one of three ways:

* On a dedicated thread
* On the main Unity thread during the Update cycle
* On the main Unity thread during the FixedUpdate cycle

The default option is to use the dedicated thread. The polling strategy can be changed by editing the `ViveSRGazeMonitor` instancce in your scene.

The dedicated thread will capture gaze data at the full 120Hz, with occasional dropped samples. It will maintain this sampling rate independent of the performance of your Unity scene, and has a negligible impact on performance itself. The downside is that, as mentioned above, only one thread can call `GetEyeData` at a time without freezing the Unity process; therefore, every part of your application that consumes gaze data **must** receive it from the `ViveSRGazeMonitor` through either the `LatestEyeData` property or the `OnEyeData` event.

Polling on the Unity Update cycle will capture at most one gaze data sample per graphics frame. This means that at most 90Hz will be captured while using the Vive Pro Eye. Furthermore, if the frame rate is reduced (for example, in a graphically intensive scene) then the sample frequency will be reduced proportionally.

Polling on the FixedUpdate cycle will capture at most one gaze data sample per Unity physics tick. By default, this cycle runs at 50Hz. It can be configured to run at higher frequency based on a project setting (`Edit > Project Settings > Time > Fixed Timestep`). Setting `Fixed Timestep` to around 0.005 (200Hz) will capture about 120Hz of gaze data. However, this will also have a serious impact on the performance of your application, since other code (such as the physics system) will also be running more frequently.