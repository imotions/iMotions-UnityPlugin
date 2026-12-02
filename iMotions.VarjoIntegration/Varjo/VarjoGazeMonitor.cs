// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using System;

using UnityEngine;

using Varjo.XR;

using Three.VarjoIntegration.Settings;
using Three.iMotions.GazePoint;
using static Varjo.XR.VarjoEyeTracking;

namespace Three.VarjoIntegration {
    /// <summary>
    /// Singleton class to provide gaze data to multiple receivers via an event.
    /// </summary>
    public class VarjoGazeMonitor : MonoBehaviour, IGazePointRecordSource {
        public static VarjoGazeMonitor Instance { get; private set; }

        [Tooltip("Point of view mapper to transform Varjo's eye coordinates to viewport coordinates")]
        [SerializeField] private PointOfViewMapper pointOfView;

        [Tooltip("Check this box to automatically start the Varjo calibration procedure when the application starts.")]
        [SerializeField] bool calibrateOnStart = true;

        public event GazePointDataFrameHandler OnGazePointDataFrame;

        public event Action<VarjoEyeTracking.GazeData> OnGazeData;

        public VarjoEyeTracking.GazeData LatestDataPoint { get; private set; }

        private long? _initialTimestamp;
        private bool gazeIsAllowed;
        private IGazeDataSource alternateSource;
        private int _counter = 0;
        private IDisposable _dataSourceRegistration;

        private bool HasNoAlternateData => alternateSource == null || alternateSource.ReachedEndOfData;

        private void Awake() {
            if (Instance != null && Instance != this) throw new Exception("Multiple VarjoGazeMonitors present");
            Instance = this;

            // register this singleton as the singleton gaze data source
            // this could later be extended to register multiple gaze data sources
            _dataSourceRegistration = GazePointRecordSourceManager.RegisterInstance(this);

            // make sure gaze is allowed in the settings
            this.gazeIsAllowed = VarjoEyeTracking.IsGazeAllowed();
            if (!gazeIsAllowed) {
                Debug.LogWarning("Gaze is disallowed in Varjo settings--only gaze replay will be available. To use live eye data, please update your Varjo settings to use gaze tracking.");
            } else {
                // configure the output filter and output frequency
                VarjoEyeTracking.SetGazeOutputFilterType(VarjoIntegrationSettings.Instance.GazeOutputFilterType);
                VarjoEyeTracking.SetGazeOutputFrequency(VarjoIntegrationSettings.Instance.GazeOutputFrequency);
                if (calibrateOnStart) _Calibrate();
            }
        }

        private void Update() {
            Poll();

            // calibrate when the calibration shortcut key is pressed
            if (Input.GetKeyDown(VarjoIntegrationSettings.Instance.CalibrationShortcut)) _Calibrate();
        }

        private void _Calibrate() {
            VarjoEyeTracking.RequestGazeCalibration(VarjoEyeTracking.GazeCalibrationMode.Fast);
        }

        private void OnDestroy() {
            _dataSourceRegistration?.Dispose();
            Instance = null;
        }

        /// <summary>
        /// Provide an alternate source of gaze data, which will be used instead of the Varjo plugin until the source is empty
        /// </summary>
        /// <param name="src"></param>
        public void InjectAlternateData(IGazeDataSource src) => this.alternateSource = src;

        /// <summary>
        /// Retrieve the most recently acquired gaze data point.
        /// </summary>
        /// <returns></returns>
        public VarjoEyeTracking.GazeData GetCurrentGaze() {
            Poll();
            return LatestDataPoint;
        }

        /// <summary>
        /// Flush all available sources gaze data, including <see cref="VarjoPlugin.GetOldestGazeIfAvailable(ref VarjoPlugin.GazeData)"/>.
        /// Any relevant new <see cref="VarjoPlugin.GazeData"/> objects will be emitted to listeners of the <see cref="OnGazeData"/> event.
        /// </summary>
        public void Poll() {
            if (gazeIsAllowed) FlushPluginQueue(HasNoAlternateData && VarjoEyeTracking.IsGazeAvailable());
            if (!HasNoAlternateData) {
                VisitAlternateSource(alternateSource);
            }
        }

        private void FlushPluginQueue(bool shouldUse) {
            if (shouldUse) {
                // Poll and re-emit all gaze data points since last flush
                var availableFrames = VarjoEyeTracking.GetGazeList(out var gazeDataList);
                for (var i = 0; i < availableFrames; ++i) {
                    _HandleDataFrame(gazeDataList[i]);
                }
            } else {
                // pull the list of latest gaze data but trash it all
                _ = VarjoEyeTracking.GetGazeList(out _);
            }
        }

        private void VisitAlternateSource(IGazeDataSource source) {
            var data = default(VarjoEyeTracking.GazeData);
            while (source.TryGetNextDataPoint(ref data)) {
                _HandleDataFrame(data);
            }
        }

        private void _HandleDataFrame(GazeData frame) {
            if (_initialTimestamp == null) _initialTimestamp = frame.captureTime;
            LatestDataPoint = frame;

            // invoke raw gaze data frame
            OnGazePointDataFrame?.Invoke(LatestDataPoint.ToGazePointRecord(
                _counter++, _initialTimestamp.Value, pointOfView));

            // invoke Varjo-specific event
            OnGazeData?.Invoke(LatestDataPoint);
        }
    }
}