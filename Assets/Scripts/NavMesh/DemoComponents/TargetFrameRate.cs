using UnityEngine;

namespace Rts
{
    public class TargetFramerate : MonoBehaviour
    {
        public int targetFrameRate = 60;

        void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;
        }
    }
}
