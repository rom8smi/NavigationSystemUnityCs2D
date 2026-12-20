using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Rts
{
    public class UISystem
    {
        public readonly FPSCounterUISystem fpsCounterUISystem = new FPSCounterUISystem();
        public readonly NavigationTestsUISystem navigationTestsUISystem = new NavigationTestsUISystem();

        Canvas uiCanvas;
        RectTransform selectionRectTransform;
        Image selectionRectImage;

        public void Create(Camera mainCamera)
        {
            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }

            GameObject canvasGo = new GameObject("MainCanvas");
            uiCanvas = canvasGo.AddComponent<Canvas>();
            uiCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            uiCanvas.worldCamera = mainCamera;
            uiCanvas.planeDistance = 1.0f;
            uiCanvas.sortingOrder = 10;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1.0f;
            canvasGo.AddComponent<GraphicRaycaster>();

            fpsCounterUISystem.Create(canvasGo.transform, uiFont);
            fpsCounterUISystem.SetVisible(false);

            // Translucent selection box
            GameObject selBoxGo = new GameObject("SelectionBox");
            selBoxGo.transform.SetParent(canvasGo.transform, false);
            selectionRectTransform = selBoxGo.AddComponent<RectTransform>();
            selectionRectTransform.anchorMin = Vector2.zero;
            selectionRectTransform.anchorMax = Vector2.zero;
            selectionRectTransform.pivot = Vector2.zero;
            selectionRectImage = selBoxGo.AddComponent<Image>();
            selectionRectImage.color = new Color(1.0f, 1.0f, 1.0f, 0.35f);
            selectionRectImage.raycastTarget = false;
            selBoxGo.SetActive(false);

            navigationTestsUISystem.Create(canvasGo.transform, uiFont);
        }

        public void SetSelectionBox(Vector3 startScreen, Vector3 endScreen, bool visible)
        {
            if (selectionRectImage == null)
            {
                return;
            }

            if (!visible)
            {
                selectionRectImage.gameObject.SetActive(false);
                return;
            }

            float minX = MathUtils.Min(startScreen.x, endScreen.x);
            float maxX = MathUtils.Max(startScreen.x, endScreen.x);
            float minY = MathUtils.Min(startScreen.y, endScreen.y);
            float maxY = MathUtils.Max(startScreen.y, endScreen.y);
            float invScale = uiCanvas.scaleFactor > 0.0001f ? (1.0f / uiCanvas.scaleFactor) : 1.0f;
            selectionRectTransform.anchoredPosition = new Vector2(minX * invScale, minY * invScale);
            selectionRectTransform.sizeDelta = new Vector2((maxX - minX) * invScale, (maxY - minY) * invScale);
            selectionRectImage.gameObject.SetActive(true);
        }

        public bool IsPointerOverUI(Vector3 screenPos, Camera uiCamera)
        {
            return navigationTestsUISystem.IsPointerOverUI(screenPos, uiCamera);
        }

        public void Update(float unscaledDeltaTime, Vector3 screenPos, Camera uiCamera, float scrollDeltaY)
        {
            fpsCounterUISystem.Update(unscaledDeltaTime);
            navigationTestsUISystem.Update(screenPos, uiCamera, scrollDeltaY);
        }

        public void Dispose()
        {
            navigationTestsUISystem.Dispose();
        }
    }
}
