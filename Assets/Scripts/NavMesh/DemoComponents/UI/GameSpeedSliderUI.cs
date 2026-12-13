using UnityEngine;
using UnityEngine.UI;

namespace Rts
{
    public class GameSpeedSliderUI
    {
        public const int MIN_STEP = 0;
        public const int MAX_STEP = 14;
        public const int DEFAULT_STEP = 7;
        public const float MIN_SPEED = 0.1f;

        RectTransform speedSliderPanelRect;
        RectTransform speedSliderTrackBgRect;
        RectTransform speedSliderFillAreaRect;
        RectTransform speedSliderHandleAreaRect;
        RectTransform speedSliderHandleRect;
        Text speedSliderLabel;
        Slider gameSpeedSlider;
        Texture2D circleKnobTexture;
        Sprite circleKnobSprite;

        public int gameSpeedStep;
        public float gameSpeed;

        public void InitDefaults()
        {
            gameSpeedStep = DEFAULT_STEP;
            gameSpeed = ComputeGameSpeedFromStep(gameSpeedStep);
        }

        public void Create(Transform parent, Font uiFont)
        {
            GameObject panelGo = new GameObject("GameSpeedSliderPanel");
            panelGo.transform.SetParent(parent, false);
            speedSliderPanelRect = panelGo.AddComponent<RectTransform>();
            speedSliderPanelRect.anchorMin = new Vector2(0.0f, 1.0f);
            speedSliderPanelRect.anchorMax = new Vector2(0.0f, 1.0f);
            speedSliderPanelRect.pivot = new Vector2(0.0f, 1.0f);

            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.8f, 0.8f, 0.8f, 1.0f);

            GameObject labelGo = new GameObject("SpeedLabel");
            labelGo.transform.SetParent(panelGo.transform, false);
            RectTransform labelRect = labelGo.AddComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.0f, 0.5f);
            labelRect.anchorMax = new Vector2(1.0f, 1.0f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            speedSliderLabel = labelGo.AddComponent<Text>();
            speedSliderLabel.font = uiFont;
            speedSliderLabel.color = Color.black;
            speedSliderLabel.alignment = TextAnchor.MiddleCenter;
            speedSliderLabel.raycastTarget = false;
            speedSliderLabel.text = FormatGameSpeedLabel(gameSpeedStep, gameSpeed);

            GameObject sliderGo = new GameObject("SpeedSlider");
            sliderGo.transform.SetParent(panelGo.transform, false);
            RectTransform sliderRect = sliderGo.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.06f, 0.0f);
            sliderRect.anchorMax = new Vector2(0.94f, 0.5f);
            sliderRect.offsetMin = Vector2.zero;
            sliderRect.offsetMax = Vector2.zero;

            GameObject trackBgGo = new GameObject("Background");
            trackBgGo.transform.SetParent(sliderGo.transform, false);
            speedSliderTrackBgRect = trackBgGo.AddComponent<RectTransform>();
            speedSliderTrackBgRect.anchorMin = new Vector2(0.0f, 0.5f);
            speedSliderTrackBgRect.anchorMax = new Vector2(1.0f, 0.5f);
            speedSliderTrackBgRect.pivot = new Vector2(0.5f, 0.5f);
            speedSliderTrackBgRect.anchoredPosition = Vector2.zero;
            speedSliderTrackBgRect.sizeDelta = new Vector2(0.0f, 4.0f);
            Image trackBgImg = trackBgGo.AddComponent<Image>();
            trackBgImg.color = new Color(0.45f, 0.45f, 0.45f, 1.0f);

            GameObject fillAreaGo = new GameObject("Fill Area");
            fillAreaGo.transform.SetParent(sliderGo.transform, false);
            speedSliderFillAreaRect = fillAreaGo.AddComponent<RectTransform>();
            speedSliderFillAreaRect.anchorMin = new Vector2(0.0f, 0.5f);
            speedSliderFillAreaRect.anchorMax = new Vector2(1.0f, 0.5f);
            speedSliderFillAreaRect.pivot = new Vector2(0.5f, 0.5f);
            speedSliderFillAreaRect.anchoredPosition = Vector2.zero;
            speedSliderFillAreaRect.sizeDelta = new Vector2(0.0f, 4.0f);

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
            speedSliderHandleAreaRect = handleAreaGo.AddComponent<RectTransform>();
            speedSliderHandleAreaRect.anchorMin = new Vector2(0.0f, 0.5f);
            speedSliderHandleAreaRect.anchorMax = new Vector2(1.0f, 0.5f);
            speedSliderHandleAreaRect.pivot = new Vector2(0.5f, 0.5f);
            speedSliderHandleAreaRect.anchoredPosition = Vector2.zero;
            speedSliderHandleAreaRect.sizeDelta = new Vector2(0.0f, 12.0f);

            GameObject handleGo = new GameObject("Handle");
            handleGo.transform.SetParent(handleAreaGo.transform, false);
            speedSliderHandleRect = handleGo.AddComponent<RectTransform>();
            speedSliderHandleRect.anchorMin = new Vector2(0.5f, 0.5f);
            speedSliderHandleRect.anchorMax = new Vector2(0.5f, 0.5f);
            speedSliderHandleRect.pivot = new Vector2(0.5f, 0.5f);
            speedSliderHandleRect.anchoredPosition = Vector2.zero;
            speedSliderHandleRect.sizeDelta = new Vector2(12.0f, 0.0f);
            Image handleImg = handleGo.AddComponent<Image>();
            circleKnobSprite = CreateCircleSprite(64);
            handleImg.sprite = circleKnobSprite;
            handleImg.preserveAspect = true;
            handleImg.color = new Color(0.2f, 0.35f, 0.55f, 1.0f);

            gameSpeedSlider = sliderGo.AddComponent<Slider>();
            gameSpeedSlider.fillRect = fillRect;
            gameSpeedSlider.handleRect = speedSliderHandleRect;
            gameSpeedSlider.targetGraphic = handleImg;
            gameSpeedSlider.direction = Slider.Direction.LeftToRight;
            gameSpeedSlider.minValue = MIN_STEP;
            gameSpeedSlider.maxValue = MAX_STEP;
            gameSpeedSlider.wholeNumbers = true;
            gameSpeedSlider.SetValueWithoutNotify(gameSpeedStep);
            gameSpeedSlider.onValueChanged.AddListener(delegate(float val)
            {
                SetStep(MathUtils.RoundToInt(val));
            });
        }

        public void UpdateLayout(float beginX, float cursorYTopDown, float width, float sliderHeight, int fontSize)
        {
            if (speedSliderPanelRect == null)
            {
                return;
            }

            speedSliderPanelRect.anchoredPosition = new Vector2(beginX, -cursorYTopDown);
            speedSliderPanelRect.sizeDelta = new Vector2(width, sliderHeight);
            if (speedSliderLabel != null)
            {
                speedSliderLabel.fontSize = fontSize;
            }
            float trackHeight = MathUtils.Max(4.0f, 0.14f * sliderHeight);
            float knobSize = MathUtils.Max(12.0f, 0.36f * sliderHeight);
            if (speedSliderTrackBgRect != null)
            {
                speedSliderTrackBgRect.sizeDelta = new Vector2(0.0f, trackHeight);
            }
            if (speedSliderFillAreaRect != null)
            {
                speedSliderFillAreaRect.sizeDelta = new Vector2(0.0f, trackHeight);
            }
            if (speedSliderHandleAreaRect != null)
            {
                speedSliderHandleAreaRect.sizeDelta = new Vector2(0.0f, knobSize);
            }
            if (speedSliderHandleRect != null)
            {
                speedSliderHandleRect.sizeDelta = new Vector2(knobSize, 0.0f);
            }
        }

        public bool IsPointerOver(Vector3 screenPos, Camera uiCamera)
        {
            return speedSliderPanelRect != null &&
                RectTransformUtility.RectangleContainsScreenPoint(speedSliderPanelRect, screenPos, uiCamera);
        }

        public void ProcessScrollWheel(Vector3 screenPos, Camera uiCamera, float wheelDelta)
        {
            if (IsPointerOver(screenPos, uiCamera) && (wheelDelta > 0.001f || wheelDelta < -0.001f))
            {
                int deltaStep = wheelDelta > 0.0f ? 1 : -1;
                SetStep(gameSpeedStep + deltaStep);
            }
        }

        public void SetStep(int step)
        {
            int clamped = MathUtils.Clamp(step, MIN_STEP, MAX_STEP);
            gameSpeedStep = clamped;
            gameSpeed = ComputeGameSpeedFromStep(clamped);
            if (speedSliderLabel != null)
            {
                speedSliderLabel.text = FormatGameSpeedLabel(gameSpeedStep, gameSpeed);
            }
            if (gameSpeedSlider != null && MathUtils.RoundToInt(gameSpeedSlider.value) != gameSpeedStep)
            {
                gameSpeedSlider.SetValueWithoutNotify(gameSpeedStep);
            }
        }

        public static float ComputeGameSpeedFromStep(int step)
        {
            float[] speeds = new float[]
            {
                0.1f, 0.15f, 0.2f, 0.25f, 0.35f, 0.5f, 0.75f,
                1.0f,
                1.5f, 2.0f, 3.0f, 4.0f, 5.0f, 7.5f, 10.0f
            };
            int clamped = MathUtils.Clamp(step, MIN_STEP, MAX_STEP);
            return speeds[clamped];
        }

        public static string FormatGameSpeedLabel(int step, float speed)
        {
            string[] labels = new string[]
            {
                "Speed: 0.1x",
                "Speed: 0.15x",
                "Speed: 0.2x",
                "Speed: 0.25x",
                "Speed: 0.35x",
                "Speed: 0.5x",
                "Speed: 0.75x",
                "Speed: 1.0x",
                "Speed: 1.5x",
                "Speed: 2.0x",
                "Speed: 3.0x",
                "Speed: 4.0x",
                "Speed: 5.0x",
                "Speed: 7.5x",
                "Speed: 10.0x"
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
