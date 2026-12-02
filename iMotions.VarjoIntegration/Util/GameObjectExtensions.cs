// Copyright (C) Three Space Lab, Inc. All rights reserved.
// This file is subject to the terms and conditions defined in
// the 'LICENSE.txt' file included with this code package.

using UnityEngine;

#if THREE_HAVE_TESTING_UTIL && UNITY_INCLUDE_TESTS
using ThreeSpace.Common.Util;
#endif

namespace Three.VarjoIntegration {
    public static class GameObjectExtensions {
        public static void DontDestroyOnLoad(this GameObject go) {
#if THREE_HAVE_TESTING_UTIL && UNITY_INCLUDE_TESTS
            DontDestroyOnLoadManager.DontDestroyOnLoad(go);
#else       
            UnityEngine.Object.DontDestroyOnLoad(go);
#endif
        }
    }
}