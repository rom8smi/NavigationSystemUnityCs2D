using UnityEngine;
using UnityEngine.UI;

namespace Rts
{
    public class SceneScaleSliderUI
    {
        public const int MIN_STEP = 0;
        public const int MAX_STEP = 14;
        public const int DEFAULT_STEP = 7;
        public const float MIN_SCALE = 0.1f;
        public const float MAX_SCALE = 10.0f;

        RectTransform scaleSliderPanelRect;
        RectTransform scaleSliderTrackBgRect;
        RectTransform scaleSliderFillAreaRect;
        RectTransform scaleSliderHandleAreaRect;
        RectTransform scaleSliderHandleRect;
        Text scaleSliderLabel;
        Slider sceneScaleSlider;
        Texture2D circleKnobTexture;
        Sprite circleKnobSprite;

        public int sceneScaleStep;
        public float sceneScale;
        bool hasPendingScaleChange;
        float pendingScaleValue;

        public void InitDefaults()
        {
            sceneScaleStep = DEFAULT_STEP;
            sceneScale = ComputeSceneScaleFromStep(sceneScaleStep);
            hasPendingScaleChange = false;
            pendingScaleValue = sceneScale;
        }

        public void Create(Transform parent, Font uiFont)
        {
            GameObject panelGo = new GameObject("SceneScaleSliderPanel");
            panelGo.transform.SetParent(parent, false);
            scaleSliderPanelRect = panelGo.AddComponent<RectTransform>();
            scaleSliderPanelRect.anchorMin = new Vector2(0.0f, 1.0f);
            scaleSliderPanelRect.anchorMax = new Vector2(0.0f, 1.0f);
            scaleSliderPanelRect.pivot = new Vector2(0.0f, 1.0f);

            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.8f, 0.8f, 0.8f, 1.0f);

            GameObject labelGo = new GameObject("ScaleLabel");
            labelGo.transform.SetParent(panelGo.transform, false);
            RectTransform labelRect = labelGo.AddComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.0f, 0.5f);
            labelRect.anchorMax = new Vector2(1.0f, 1.0f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            scaleSliderLabel = labelGo.AddComponent<Text>();
            scaleSliderLabel.font = uiFont;
            scaleSliderLabel.color = Color.black;
            scaleSliderLabel.alignment = TextAnchor.MiddleCenter;
            scaleSliderLabel.raycastTarget = false;
            scaleSliderLabel.text = FormatSceneScaleLabel(sceneScaleStep, sceneScale);

            GameObject sliderGo = new GameObject("ScaleSlider");
            sliderGo.transform.SetParent(panelGo.transform, false);
            RectTransform sliderRect = sliderGo.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.06f, 0.0f);
            sliderRect.anchorMax = new Vector2(0.94f, 0.5f);
            sliderRect.offsetMin = Vector2.zero;
            sliderRect.offsetMax = Vector2.zero;

            GameObject trackBgGo = new GameObject("Background");
            trackBgGo.transform.SetParent(sliderGo.transform, false);
            scaleSliderTrackBgRect = trackBgGo.AddComponent<RectTransform>();
            scaleSliderTrackBgRect.anchorMin = new Vector2(0.0f, 0.5f);
            scaleSliderTrackBgRect.anchorMax = new Vector2(1.0f, 0.5f);
            scaleSliderTrackBgRect.pivot = new Vector2(0.5f, 0.5f);
            scaleSliderTrackBgRect.anchoredPosition = Vector2.zero;
            scaleSliderTrackBgRect.sizeDelta = new Vector2(0.0f, 4.0f);
            Image trackBgImg = trackBgGo.AddComponent<Image>();
            trackBgImg.color = new Color(0.45f, 0.45f, 0.45f, 1.0f);

            GameObject fillAreaGo = new GameObject("Fill Area");
            fillAreaGo.transform.SetParent(sliderGo.transform, false);
            scaleSliderFillAreaRect = fillAreaGo.AddComponent<RectTransform>();
            scaleSliderFillAreaRect.anchorMin = new Vector2(0.0f, 0.5f);
            scaleSliderFillAreaRect.anchorMax = new Vector2(1.0f, 0.5f);
            scaleSliderFillAreaRect.pivot = new Vector2(0.5f, 0.5f);
            scaleSliderFillAreaRect.anchoredPosition = Vector2.zero;
            scaleSliderFillAreaRect.sizeDelta = new Vector2(0.0f, 4.0f);

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(fillAreaGo.transform, false);
            RectTransform fillRect = fillGo.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0.0f, 1.0f);
            fillRect.sizeDelta = Vector2.zero;
            Image fillImg = fillGo.AddComponent<Image>();
            fillImg.color = new Color(0.35f, 0.62f, 0.92f, 1.0f);

            GameObject handleAreaGo = new GameObject("Handle Slide Area");
            handleAreaGo.transform.SetParent(sliderGo.transform, false);
            scaleSliderHandleAreaRect = handleAreaGo.AddComponent<RectTransform>();
            scaleSliderHandleAreaRect.anchorMin = new Vector2(0.0f, 0.5f);
            scaleSliderHandleAreaRect.anchorMax = new Vector2(1.0f, 0.5f);
            scaleSliderHandleAreaRect.pivot = new Vector2(0.5f, 0.5f);
            scaleSliderHandleAreaRect.anchoredPosition = Vector2.zero;
            scaleSliderHandleAreaRect.sizeDelta = new Vector2(0.0f, 12.0f);

            GameObject handleGo = new GameObject("Handle");
            handleGo.transform.SetParent(handleAreaGo.transform, false);
            scaleSliderHandleRect = handleGo.AddComponent<RectTransform>();
            scaleSliderHandleRect.anchorMin = new Vector2(0.5f, 0.5f);
            scaleSliderHandleRect.anchorMax = new Vector2(0.5f, 0.5f);
            scaleSliderHandleRect.pivot = new Vector2(0.5f, 0.5f);
            scaleSliderHandleRect.anchoredPosition = Vector2.zero;
            scaleSliderHandleRect.sizeDelta = new Vector2(12.0f, 0.0f);
            Image handleImg = handleGo.AddComponent<Image>();
            circleKnobSprite = CreateCircleSprite(64);
            handleImg.sprite = circleKnobSprite;
            handleImg.preserveAspect = true;
            handleImg.color = new Color(0.2f, 0.35f, 0.55f, 1.0f);

            sceneScaleSlider = sliderGo.AddComponent<Slider>();
            sceneScaleSlider.fillRect = fillRect;
            sceneScaleSlider.handleRect = scaleSliderHandleRect;
            sceneScaleSlider.targetGraphic = handleImg;
            sceneScaleSlider.direction = Slider.Direction.LeftToRight;
            sceneScaleSlider.minValue = MIN_STEP;
            sceneScaleSlider.maxValue = MAX_STEP;
            sceneScaleSlider.wholeNumbers = true;
            sceneScaleSlider.SetValueWithoutNotify(sceneScaleStep);
            sceneScaleSlider.onValueChanged.AddListener(delegate(float val)
            {
                SetStep(MathUtils.RoundToInt(val), true);
            });
        }

        public void UpdateLayout(float beginX, float cursorYTopDown, float width, float sliderHeight, int fontSize)
        {
            if (scaleSliderPanelRect == null)
            {
                return;
            }

            scaleSliderPanelRect.anchoredPosition = new Vector2(beginX, -cursorYTopDown);
            scaleSliderPanelRect.sizeDelta = new Vector2(width, sliderHeight);
            if (scaleSliderLabel != null)
            {
                scaleSliderLabel.fontSize = fontSize;
            }
            float trackHeight = MathUtils.Max(4.0f, 0.14f * sliderHeight);
            float knobSize = MathUtils.Max(12.0f, 0.36f * sliderHeight);
            if (scaleSliderTrackBgRect != null)
            {
                scaleSliderTrackBgRect.sizeDelta = new Vector2(0.0f, trackHeight);
            }
            if (scaleSliderFillAreaRect != null)
            {
                scaleSliderFillAreaRect.sizeDelta = new Vector2(0.0f, trackHeight);
            }
            if (scaleSliderHandleAreaRect != null)
            {
                scaleSliderHandleAreaRect.sizeDelta = new Vector2(0.0f, knobSize);
            }
            if (scaleSliderHandleRect != null)
            {
                scaleSliderHandleRect.sizeDelta = new Vector2(knobSize, 0.0f);
            }
        }

        public bool IsPointerOver(Vector3 screenPos, Camera uiCamera)
        {
            return scaleSliderPanelRect != null &&
                RectTransformUtility.RectangleContainsScreenPoint(scaleSliderPanelRect, screenPos, uiCamera);
        }

        public void ProcessScrollWheel(Vector3 screenPos, Camera uiCamera, float wheelDelta)
        {
            if (IsPointerOver(screenPos, uiCamera) && (wheelDelta > 0.001f || wheelDelta < -0.001f))
            {
                int deltaStep = wheelDelta > 0.0f ? 1 : -1;
                SetStep(sceneScaleStep + deltaStep, true);
            }
        }

        public void SetStep(int step, bool notifyPendingChange)
        {
            int clamped = MathUtils.Clamp(step, MIN_STEP, MAX_STEP);
            bool changed = clamped != sceneScaleStep;
            sceneScaleStep = clamped;
            sceneScale = ComputeSceneScaleFromStep(clamped);
            if (scaleSliderLabel != null)
            {
                scaleSliderLabel.text = FormatSceneScaleLabel(sceneScaleStep, sceneScale);
            }
            if (sceneScaleSlider != null && MathUtils.RoundToInt(sceneScaleSlider.value) != sceneScaleStep)
            {
                sceneScaleSlider.SetValueWithoutNotify(sceneScaleStep);
            }
            if (notifyPendingChange && changed)
            {
                hasPendingScaleChange = true;
                pendingScaleValue = sceneScale;
            }
        }

        public void ResetToDefault()
        {
            hasPendingScaleChange = false;
            SetStep(DEFAULT_STEP, false);
            pendingScaleValue = sceneScale;
        }

        public bool ConsumePendingScaleChange(out float outNewScale)
        {
            if (hasPendingScaleChange)
            {
                hasPendingScaleChange = false;
                outNewScale = pendingScaleValue;
                return true;
            }
            outNewScale = sceneScale;
            return false;
        }

        public static float ComputeSceneScaleFromStep(int step)
        {
            float[] scales = new float[]
            {
                0.1f, 0.15f, 0.2f, 0.25f, 0.35f, 0.5f, 0.75f,
                1.0f,
                1.5f, 2.0f, 3.0f, 4.0f, 5.0f, 7.5f, 10.0f
            };
            int clamped = MathUtils.Clamp(step, MIN_STEP, MAX_STEP);
            return scales[clamped];
        }

        public static string FormatSceneScaleLabel(int step, float scale)
        {
            string[] labels = new string[]
            {
                "Scale: 0.1x",
                "Scale: 0.15x",
                "Scale: 0.2x",
                "Scale: 0.25x",
                "Scale: 0.35x",
                "Scale: 0.5x",
                "Scale: 0.75x",
                "Scale: 1.0x",
                "Scale: 1.5x",
                "Scale: 2.0x",
                "Scale: 3.0x",
                "Scale: 4.0x",
                "Scale: 5.0x",
                "Scale: 7.5x",
                "Scale: 10.0x"
            };
            int clamped = MathUtils.Clamp(step, MIN_STEP, MAX_STEP);
            return labels[clamped];
        }

        Sprite CreateCircleSprite(int resolution)
        {
            circleKnobTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            circleKnobTexture.wrapMode = TextureWrapMode.Clamp;
            circleKnobTexture.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[resolution * resolution];
            float center = 0.5f * (resolution - 1);
            float radius = 0.5f * resolution - 1.5f;

            for (int y = 0; y < resolution; y++)
            {
                float dy = y - center;
                for (int x = 0; x < resolution; x++)
                {
                    float dx = x - center;
                    float dist = MathUtils.Sqrt(dx * dx + dy * dy);
                    float alpha = MathUtils.Clamp01((radius - dist) / 1.5f + 0.5f);
                    pixels[y * resolution + x] = new Color(1.0f, 1.0f, 1.0f, alpha);
                }
            }

            circleKnobTexture.SetPixels(pixels);
            circleKnobTexture.Apply(false, true);

            return Sprite.Create(
                circleKnobTexture,
                new Rect(0.0f, 0.0f, resolution, resolution),
                new Vector2(0.5f, 0.5f));
        }

        public void Dispose()
        {
            if (circleKnobSprite != null)
            {
                UnityEngine.Object.Destroy(circleKnobSprite);
                circleKnobSprite = null;
            }
            if (circleKnobTexture != null)
            {
                UnityEngine.Object.Destroy(circleKnobTexture);
                circleKnobTexture = null;
            }
        }
    }
}
