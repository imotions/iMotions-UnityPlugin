using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Three.iMotions.GazePoint;
using Three.VarjoIntegration.GazePoint;
using Varjo.XR;
using static Varjo.XR.VarjoEyeTracking;

namespace Three.VarjoIntegration {
    internal static class GazeDataExtensions {
        //private const double PUPIL_MAGIC_NUMBER = 0.017;
        private const double PUPIL_MAGIC_NUMBER = 1;

        public static GazePointDTO ToGazePointRecord(this VarjoEyeTracking.GazeData gazeData,
            int count, long firstCaptureTimeNS, PointOfViewMapper pov
        ) {
            PointOfGaze leftPoG;
            PointOfGaze rightPoG;

            // Use focus distance in computing per-eye PoG if the focus distance is available
            if (gazeData.leftStatus == GazeEyeStatus.Invalid || gazeData.rightStatus == GazeEyeStatus.Invalid) {
                leftPoG = MakePoG(gazeData.leftStatus, gazeData.left, pov);
                rightPoG = MakePoG(gazeData.rightStatus, gazeData.right, pov);
            } else {
                leftPoG = MakePoG(gazeData.left, gazeData.focusDistance, gazeData.gaze, pov);
                rightPoG = MakePoG(gazeData.right, gazeData.focusDistance, gazeData.gaze, pov);
            }

            var bestPoG = MakePoG(gazeData.status, gazeData.gaze, pov);

            PupilOnCamera lpupil = PupilOnCamera.MakeDummy(PupilOnCamera.Eye.Left, gazeData.leftStatus != GazeEyeStatus.Invalid),
                rpupil = PupilOnCamera.MakeDummy(PupilOnCamera.Eye.Right, gazeData.rightStatus != GazeEyeStatus.Invalid);
            
            EyeLocation3D leye = EyeLocation3D.DummyWithPupilSize(GetPlausiblePupilSize(gazeData.leftPupilSize)),
                reye = EyeLocation3D.DummyWithPupilSize(GetPlausiblePupilSize(gazeData.rightPupilSize));

            var record = new GazePointDTO {
                CNT = count,
                // Use ms here rather than the GazePoint spec's seconds
                TIME = NanosecondsToMilliseconds(gazeData.captureTime - firstCaptureTimeNS),

                LPOGX = leftPoG.position.x,
                LPOGY = leftPoG.position.y,
                LPOGV = leftPoG.isValid ? 1 : 0,

                RPOGX = rightPoG.position.x,
                RPOGY = rightPoG.position.y,
                RPOGV = rightPoG.isValid ? 1 : 0,

                BPOGX = bestPoG.position.x,
                BPOGY = bestPoG.position.y,
                BPOGV = bestPoG.isValid ? 1 : 0,

                LPCX = lpupil.pupilPosition.x,
                LPCY = lpupil.pupilPosition.y,
                LPD = lpupil.pupilDiameter,
                LPS = lpupil.scaleFactor,
                LPV = lpupil.isValid ? 1 : 0,

                RPCX = rpupil.pupilPosition.x,
                RPCY = rpupil.pupilPosition.y,
                RPD = rpupil.pupilDiameter,
                RPS = rpupil.scaleFactor,
                RPV = rpupil.isValid ? 1 : 0,

                LEYEX = leye.position.x,
                LEYEY = leye.position.y,
                LEYEZ = leye.position.z,
                LPUPILD = leye.pupilDiameter,
                LPUPILV = leye.isValid ? 1 : 0,

                REYEX = reye.position.x,
                REYEY = reye.position.y,
                REYEZ = reye.position.z,
                RPUPILD = reye.pupilDiameter,
                RPUPILV = reye.isValid ? 1 : 0,

                USER = null,
            };

            return record;
        }
        
        private static float GetPlausiblePupilSize(double varjoPupilSize)
            => (float)(PUPIL_MAGIC_NUMBER * varjoPupilSize);
        private static float NanosecondsToSeconds(long nanoseconds)
            => nanoseconds == 0 ? 0 : 1e-9f * nanoseconds;
        private static float NanosecondsToMilliseconds(long nanoseconds)
            => nanoseconds == 0 ? 0 : 1e-6f * nanoseconds;

        private static PointOfGaze MakePoG(GazeStatus status, GazeRay gazeRay, PointOfViewMapper pointOfView) {
            if (status == GazeStatus.Invalid) return PointOfGaze.Invalid;
            var screenVec = pointOfView.GetViewportCoordinates(gazeRay.GetPositionVector(), gazeRay.GetDirectionVector());
            return new PointOfGaze(screenVec.x, 1f - screenVec.y, true);
        }

        private static PointOfGaze MakePoG(GazeRay gazeRay, double focusDistance, GazeRay focusRay, PointOfViewMapper pointOfView) {
            var screenVec = pointOfView.GetViewportCoordinates(gazeRay.GetPositionVector(), gazeRay.GetDirectionVector(), (float)focusDistance, focusRay.GetDirectionVector());
            return new PointOfGaze(screenVec.x, 1f - screenVec.y, true);
        }

        private static PointOfGaze MakePoG(GazeEyeStatus status, GazeRay gazeRay, PointOfViewMapper pointOfView) {
            if (status == GazeEyeStatus.Invalid) return PointOfGaze.Invalid;
            var screenVec = pointOfView.GetViewportCoordinates(gazeRay.GetPositionVector(), gazeRay.GetDirectionVector());
            return new PointOfGaze(screenVec.x, 1f - screenVec.y, true);
        }
    }
}
