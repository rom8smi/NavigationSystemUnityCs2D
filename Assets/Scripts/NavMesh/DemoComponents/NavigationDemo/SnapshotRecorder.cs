using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Rts
{
    public class SnapshotRecorder
    {
        public bool isRecording;
        public int recordingSessionCounter;
        public int frameIndex;
        public int framesSinceLastCapture;
        public int captureEveryNFrames;
        public string currentFolderPath;

        public SnapshotRecorder()
        {
            isRecording = false;
            recordingSessionCounter = 0;
            frameIndex = 0;
            framesSinceLastCapture = 0;
            captureEveryNFrames = 6;
            currentFolderPath = "";
        }

        public void ToggleRecording(string sceneName)
        {
            if (isRecording)
            {
                StopRecording();
            }
            else
            {
                StartRecording(sceneName);
            }
        }

        public void StartRecording(string sceneName)
        {
            recordingSessionCounter++;
            currentFolderPath = CreateRecordingFolderPath(sceneName, recordingSessionCounter);

            try
            {
                Directory.CreateDirectory(currentFolderPath);
            }
            catch (Exception ex)
            {
                isRecording = false;
                UnityEngine.Debug.Log("SnapshotRecorder: failed to create folder " + currentFolderPath + " (" + ex.Message + ")");
                return;
            }

            frameIndex = 0;
            framesSinceLastCapture = captureEveryNFrames;
            isRecording = true;
            UnityEngine.Debug.Log("SnapshotRecorder: started recording to " + currentFolderPath);
        }

        public void StopRecording()
        {
            if (isRecording)
            {
                isRecording = false;
                UnityEngine.Debug.Log(
                    "SnapshotRecorder: stopped recording (" +
                    frameIndex.ToString(CultureInfo.InvariantCulture) +
                    " frames saved in " +
                    currentFolderPath +
                    ")");
            }
        }

        public void ClearRecordings()
        {
            if (isRecording)
            {
                StopRecording();
            }

            try
            {
                if (Directory.Exists("recordings"))
                {
                    Directory.Delete("recordings", true);
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.Log("SnapshotRecorder: failed to clear recordings folder (" + ex.Message + ")");
                return;
            }

            recordingSessionCounter = 0;
            frameIndex = 0;
            currentFolderPath = "";
            UnityEngine.Debug.Log("SnapshotRecorder: cleared recordings folder");
        }

        public void Update()
        {
            if (!isRecording)
            {
                return;
            }

            framesSinceLastCapture++;
            if (framesSinceLastCapture >= captureEveryNFrames)
            {
                framesSinceLastCapture = 0;
                frameIndex++;

                string frameFile = System.IO.Path.Combine(
                    currentFolderPath,
                    "frame_" + frameIndex.ToString("D5", CultureInfo.InvariantCulture) + ".png");
                UnityEngine.ScreenCapture.CaptureScreenshot(frameFile);
            }
        }

        public static string CreateRecordingFolderPath(string sceneName, int sessionCounter)
        {
            StringBuilder sanitized = new StringBuilder();
            int sceneNameLength = sceneName.Length;
            for (int i = 0; i < sceneNameLength; i++)
            {
                char c = sceneName[i];
                bool isUpper = (c >= 'A' && c <= 'Z');
                bool isLower = (c >= 'a' && c <= 'z');
                bool isDigit = (c >= '0' && c <= '9');
                if (isUpper)
                {
                    sanitized.Append((char)(c - 'A' + 'a'));
                }
                else if (isLower || isDigit || c == '_' || c == '-')
                {
                    sanitized.Append(c);
                }
                else
                {
                    sanitized.Append('_');
                }
            }
            if (sanitized.Length == 0)
            {
                sanitized.Append("scene");
            }

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
            return "recordings/recording_" + sanitized.ToString() + "_" + timestamp + "_" +
                   sessionCounter.ToString("D3", CultureInfo.InvariantCulture);
        }
    }
}
