# iMotions Meta Unity Plugin

This Unity plugin simplifies the process of exporting eye-tracking data and in-app recordings for integration with the iMotions research platform.

## ✅ Features

- ✅ Captures eye-tracking data from Meta Quest PRO headsets using Meta SDK  
- ✅ Records in-app footage using AVPro Movie Capture (not included; see below)  
- ✅ Automatically formats and saves data for iMotions ingestion  
- ✅ Designed for Android builds (e.g. Meta Quest Pro)

## 📂 Export Location

All exported files are saved to the following path on the Android device:

```
storage/Android/data/<your.app.package.name>/files/imotions/
```

> 📌 Note: This location is accessible via `adb pull` or through device file explorers with proper permissions.

## 📦 Installation and Usage

- Unity 6 (6000.0.66f2 or newer, tested on Unity 6000.6.9f1). Meta XR Core SDK 203 and newer need Unity 6.
- Unity 2022.3: use the last version that supports it, the tag `meta-no-watermark-unity2022` of this repository
- Build settings platform set to Android
- Inside Unity go to: "Window/Package Manager"
- Click the "+" sign on top left upper corner
- Then "Add package from disk"
- Navigate into the downloaded iMotions Unity Plugin folder and select the `package.json` file
- Also import the samples from the plugin tab

Follow the iMotions-Unity-Plugin_vMeta Doc for step by step process.

### AVPro Movie Capture

In-app recording uses AVPro Movie Capture from RenderHeads, which is not included in this package. Customers who purchase the iMotions capture module add AVPro Movie Capture to their Unity project themselves: https://renderheads.com/product/avpro-movie-capture/

## 📝 Licensing

This plugin includes third-party components. See [`Third Party Notices.md`](./Third%20Party%20Notices.md) for license details.


## Support
If you contact iMotions support we can help you with:
- Advice on how the Unity plugin can be useful for your research goals and study design
- Troubleshooting specific problems with the plugin

Unfortunately we do not have the resources to help you with:
- Learning programming
- Setting up your computer for software development
- Debugging your programs
- Untangling AI-generated code that does not work

If you need this type of help we recommend finding a colleague or graduate student with some programming knowledge to assist you instead.
