// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

namespace Three.VarjoIntegration.Settings {
    /// <summary>
    /// Enumeration of supported VR headsets for the compatibility settings.
    /// </summary>
    public enum VarjoHeadsetModel {
        /// <summary>
        /// First-generation Varjo VR-1 Headset
        /// </summary>
        VR1,

        /// <summary>
        /// Second-generation Varjo VR-2 Headset (no hand tracking)
        /// </summary>
        VR2,

        /// <summary>
        /// Second-generation Varjo VR-2 Pro Headset with hand tracking.
        /// </summary>
        VR2Pro,

        /// <summary>
        /// Third-generation Varjo VR-3 Headset.
        /// </summary>
        VR3,
        
        /// <summary>
        /// Varjo Aero Headset.
        /// </summary>
        Aero,

        // XR3 and XR4 are added at the end so the stored values of existing projects keep their meaning.

        /// <summary>
        /// Third-generation Varjo XR-3 Headset (same features as VR-3).
        /// </summary>
        XR3,

        /// <summary>
        /// Fourth-generation Varjo XR-4 Headset (no hand tracking offset available yet).
        /// </summary>
        XR4,
    }
}
