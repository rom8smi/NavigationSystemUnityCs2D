using UnityEngine;
using UnityEngine.Rendering;

namespace Rts
{
    public class DemoCameraController
    {
        public Camera mainCamera;

        public float defaultOrthographicSize;
        public float minOrthographicSize;
        public float maxOrthographicSize;
        public float panDragThresholdPx;

        bool isMiddlePanning;
        bool isRightPanning;
        bool middleStartedOverUI;
        public bool rightStartedOverUI;
        public bool rmbDraggedThisPress;
        Vector3 middleDragStartScreen;
        Vector3 rightDragStartScreen;
        Vector3 lastPanScreen;

        public void Start()
        {
            defaultOrthographicSize = 50.0f;
            minOrthographicSize = 2.5f;
            maxOrthographicSize = 2500.0f;
            panDragThresholdPx = 6.0f;
            ClearPanState();

            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraGo = new GameObject("Main Camera");
                cameraGo.tag = "MainCamera";
                mainCamera = cameraGo.AddComponent<Camera>();
                cameraGo.AddComponent<AudioListener>();
            }

            mainCamera.orthographic = true;
            mainCamera.orthographicSize = defaultOrthographicSize;
            mainCamera.nearClipPlane = 0.2f;
            mainCamera.farClipPlane = 500.0f;
            mainCamera.transform.position = new Vector3(0.0f, 100.0f, 0.0f);
            mainCamera.transform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);

            Light dirLight = UnityEngine.Object.FindAnyObjectByType<Light>();
            if (dirLight == null)
            {
                GameObject lightGo = new GameObject("Directional Light");
                dirLight = lightGo.AddComponent<Light>();
            }
            dirLight.type = LightType.Directional;
            dirLight.shadows = LightShadows.None;
            dirLight.intensity = 1.0f;
            dirLight.color = Color.white;
            dirLight.transform.position = new Vector3(-100.0f, 3.0f, 0.0f);
            dirLight.transform.rotation = Quaternion.Euler(45.0f, 0.0f, 0.0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.45f, 1.0f);
        }

        public void Reset()
        {
            mainCamera.orthographicSize = defaultOrthographicSize;
            mainCamera.transform.position = new Vector3(0.0f, 100.0f, 0.0f);
            mainCamera.transform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);
            ClearPanState();
        }

        public void FrameWorldBounds(AABB worldBounds)
        {
            float spanX = worldBounds.maxX - worldBounds.minX;
            float spanY = worldBounds.maxY - worldBounds.minY;
            float span = MathUtils.Max(spanX, spanY);
            float centerX = 0.5f * (worldBounds.minX + worldBounds.maxX);
            float centerY = 0.5f * (worldBounds.minY + worldBounds.maxY);

            mainCamera.orthographicSize = MathUtils.Clamp(
                span > 1.0f ? (span * 0.5f) : defaultOrthographicSize,
                minOrthographicSize,
                maxOrthographicSize);
            mainCamera.transform.position = DemoCoordinateUtils.SimToWorld(new Float2(centerX, centerY), 100.0f);
            mainCamera.transform.rotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);
            ClearPanState();
        }

        public void ScaleView(float linearRatio)
        {
            mainCamera.orthographicSize = MathUtils.Clamp(
                mainCamera.orthographicSize * linearRatio,
                minOrthographicSize,
                maxOrthographicSize);
            Vector3 pos = mainCamera.transform.position;
            pos.x *= linearRatio;
            pos.z *= linearRatio;
            mainCamera.transform.position = pos;
        }

        public void ApplyStreamingFollow(Float2 deltaSim)
        {
            if (!isMiddlePanning && !isRightPanning)
            {
                Vector3 pos = mainCamera.transform.position;
                Vector3 deltaWorld = DemoCoordinateUtils.SimToWorld(deltaSim, 0.0f);
                pos.x += deltaWorld.x;
                pos.z += deltaWorld.z;
                mainCamera.transform.position = pos;
            }
        }

        public void ClearPanState()
        {
            isMiddlePanning = false;
            isRightPanning = false;
            middleStartedOverUI = false;
            rightStartedOverUI = false;
            rmbDraggedThisPress = false;
        }

        public void Update(bool pointerOverUI, bool controlSelectedAgents, float dt)
        {
            float scrollDelta = Input.mouseScrollDelta.y;
            if (!pointerOverUI && (scrollDelta > 0.001f || scrollDelta < -0.001f))
            {
                Vector3 worldBefore = DemoCoordinateUtils.ScreenToUnityWorldXz(mainCamera, Input.mousePosition);
                float factor = 1.0f - scrollDelta * 0.12f;
                float newSize = MathUtils.Clamp(mainCamera.orthographicSize * factor, minOrthographicSize, maxOrthographicSize);
                if (MathUtils.Abs(newSize - mainCamera.orthographicSize) > 0.0001f)
                {
                    mainCamera.orthographicSize = newSize;
                    Vector3 worldAfter = DemoCoordinateUtils.ScreenToUnityWorldXz(mainCamera, Input.mousePosition);
                    Vector3 shift = worldBefore - worldAfter;
                    Vector3 pos = mainCamera.transform.position;
                    pos.x += shift.x;
                    pos.z += shift.z;
                    mainCamera.transform.position = pos;
                }
            }

            // Middle mouse pan
            if (Input.GetMouseButtonDown(2))
            {
                middleStartedOverUI = pointerOverUI;
                isMiddlePanning = !middleStartedOverUI;
                middleDragStartScreen = Input.mousePosition;
                lastPanScreen = Input.mousePosition;
            }
            if (Input.GetMouseButton(2) && isMiddlePanning)
            {
                Vector3 prevWorld = DemoCoordinateUtils.ScreenToUnityWorldXz(mainCamera, lastPanScreen);
                Vector3 curWorld = DemoCoordinateUtils.ScreenToUnityWorldXz(mainCamera, Input.mousePosition);
                Vector3 diff = prevWorld - curWorld;
                Vector3 pos = mainCamera.transform.position;
                pos.x += diff.x;
                pos.z += diff.z;
                mainCamera.transform.position = pos;
                lastPanScreen = Input.mousePosition;
            }
            if (Input.GetMouseButtonUp(2))
            {
                isMiddlePanning = false;
                middleStartedOverUI = false;
            }

            // Right mouse drag pan (> 6px threshold)
            if (Input.GetMouseButtonDown(1))
            {
                rightStartedOverUI = pointerOverUI;
                isRightPanning = false;
                rmbDraggedThisPress = false;
                rightDragStartScreen = Input.mousePosition;
                lastPanScreen = Input.mousePosition;
            }
            if (Input.GetMouseButton(1) && !rightStartedOverUI)
            {
                if (!isRightPanning)
                {
                    float dx = Input.mousePosition.x - rightDragStartScreen.x;
                    float dy = Input.mousePosition.y - rightDragStartScreen.y;
                    if (dx * dx + dy * dy > panDragThresholdPx * panDragThresholdPx)
                    {
                        isRightPanning = true;
                        rmbDraggedThisPress = true;
                        lastPanScreen = Input.mousePosition;
                    }
                }
                else
                {
                    Vector3 prevWorld = DemoCoordinateUtils.ScreenToUnityWorldXz(mainCamera, lastPanScreen);
                    Vector3 curWorld = DemoCoordinateUtils.ScreenToUnityWorldXz(mainCamera, Input.mousePosition);
                    Vector3 diff = prevWorld - curWorld;
                    Vector3 pos = mainCamera.transform.position;
                    pos.x += diff.x;
                    pos.z += diff.z;
                    mainCamera.transform.position = pos;
                    lastPanScreen = Input.mousePosition;
                }
            }
            if (Input.GetMouseButtonUp(1))
            {
                isRightPanning = false;
            }

            // WASD / Arrow keyboard pan when controlling camera
            if (!controlSelectedAgents)
            {
                float panX = 0.0f;
                float panZ = 0.0f;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                {
                    panX -= 1.0f;
                }
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                {
                    panX += 1.0f;
                }
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
                {
                    panZ += 1.0f;
                }
                if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
                {
                    panZ -= 1.0f;
                }

                if (panX != 0.0f || panZ != 0.0f)
                {
                    float panSpeed = mainCamera.orthographicSize * 2.0f * 0.7f * dt;
                    Vector3 pos = mainCamera.transform.position;
                    pos.x += panX * panSpeed;
                    pos.z += panZ * panSpeed;
                    mainCamera.transform.position = pos;
                }
            }
        }
    }
}
