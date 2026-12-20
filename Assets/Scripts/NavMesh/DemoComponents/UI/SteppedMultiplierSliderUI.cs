using UnityEngine;
using UnityEngine.UI;

namespace Rts
{
    public class SteppedMultiplierSliderUI
    {
        public const int MIN_STEP = 0;
        public const int MAX_STEP = 14;
        public const int DEFAULT_STEP = 7;
        public const float MIN_VALUE = 0.1f;

        static readonly float[] StepValues = new float[]
        {
            0.1f, 0.15f, 0.2f, 0.25f, 0.35f, 0.5f, 0.75f,
            1.0f,
            1.5f, 2.0f, 3.0f, 4.0f, 5.0f, 7.5f, 10.0f
        };

        static readonly string[] StepSuffixes = new string[]
        {
            "0.1x", "0.15x", "0.2x", "0.25x", "0.35x", "0.5x", "0.75x",
            "1.0x",
            "1.5x", "2.0x", "3.0x", "4.0x", "5.0x", "7.5x", "10.0x"
        };

        static Texture2D sharedCircleKnobTexture;
        static Sprite sharedCircleKnobSprite;
        static int sharedCircleKnobRefCount;

        string panelName;
        string labelName;
        string sliderName;
        string labelPrefix;

        RectTransform panelRect;
        RectTransform trackBgRect;
        RectTransform fillAreaRect;
        RectTransform handleAreaRect;
        RectTransform handleRect;
        Text label;
        Slider slider;
        bool holdsSharedSpriteRef;

        public int currentStep;
        public float currentValue;
        bool hasPendingChange;
        float pendingValue;

        public SteppedMultiplierSliderUI(string p_panelName, string p_labelName, string p_sliderName, string p_labelPrefix)
        {
            panelName = p_panelName;
            labelName = p_labelName;
            sliderName = p_sliderName;
            labelPrefix = p_labelPrefix;
            holdsSharedSpriteRef = false;
        }

        public void InitDefaults()
        {
            currentStep = DEFAULT_STEP;
            currentValue = ComputeValueFromStep(currentStep);
            hasPendingChange = false;
            pendingValue = currentValue;
        }

        public void Create(Transform parent, Font uiFont)
        {
            GameObject panelGo = new GameObject(panelName);
            panelGo.transform.SetParent(parent, false);
            panelRect = panelGo.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.0f, 1.0f);
            panelRect.anchorMax = new Vector2(0.0f, 1.0f);
            panelRect.pivot = new Vector2(0.0f, 1.0f);

            Image panelBg = panelGo.AddComponent<Image>();
            panelBg.color = new Color(0.8f, 0.8f, 0.8f, 1.0f);

            GameObject labelGo = new GameObject(labelName);
            labelGo.transform.SetParent(panelGo.transform, false);
            RectTransform labelRect = labelGo.AddComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.0f, 0.5f);
            labelRect.anchorMax = new Vector2(1.0f, 1.0f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            label = labelGo.AddComponent<Text>();
            label.font = uiFont;
            label.color = Color.black;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.text = FormatLabel(currentStep);

            GameObject sliderGo = new GameObject(sliderName);
            sliderGo.transform.SetParent(panelGo.transform, false);
            RectTransform sliderRect = sliderGo.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0.06f, 0.0f);
            sliderRect.anchorMax = new Vector2(0.94f, 0.5f);
            sliderRect.offsetMin = Vector2.zero;
            sliderRect.offsetMax = Vector2.zero;

            GameObject trackBgGo = new GameObject("Background");
            trackBgGo.transform.SetParent(sliderGo.transform, false);
            trackBgRect = trackBgGo.AddComponent<RectTransform>();
            trackBgRect.anchorMin = new Vector2(0.0f, 0.5f);
            trackBgRect.anchorMax = new Vector2(1.0f, 0.5f);
            trackBgRect.pivot = new Vector2(0.5f, 0.5f);
            trackBgRect.anchoredPosition = Vector2.zero;
            trackBgRect.sizeDelta = new Vector2(0.0f, 4.0f);
            Image trackBgImg = trackBgGo.AddComponent<Image>();
            trackBgImg.color = new Color(0.45f, 0.45f, 0.45f, 1.0f);

            GameObject fillAreaGo = new GameObject("Fill Area");
            fillAreaGo.transform.SetParent(sliderGo.transform, false);
            fillAreaRect = fillAreaGo.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = new Vector2(0.0f, 0.5f);
            fillAreaRect.anchorMax = new Vector2(1.0f, 0.5f);
            fillAreaRect.pivot = new Vector2(0.5f, 0.5f);
            fillAreaRect.anchoredPosition = Vector2.zero;
            fillAreaRect.sizeDelta = new Vector2(0.0f, 4.0f);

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
            handleAreaRect = handleAreaGo.AddComponent<RectTransform>();
            handleAreaRect.anchorMin = new Vector2(0.0f, 0.5f);
            handleAreaRect.anchorMax = new Vector2(1.0f, 0.5f);
            handleAreaRect.pivot = new Vector2(0.5f, 0.5f);
            handleAreaRect.anchoredPosition = Vector2.zero;
            handleAreaRect.sizeDelta = new Vector2(0.0f, 12.0f);

            GameObject handleGo = new GameObject("Handle");
            handleGo.transform.SetParent(handleAreaGo.transform, false);
            handleRect = handleGo.AddComponent<RectTransform>();
            handleRect.anchorMin = new Vector2(0.5f, 0.5f);
            handleRect.anchorMax = new Vector2(0.5f, 0.5f);
            handleRect.pivot = new Vector2(0.5f, 0.5f);
            handleRect.anchoredPosition = Vector2.zero;
            handleRect.sizeDelta = new Vector2(12.0f, 0.0f);
            Image handleImg = handleGo.AddComponent<Image>();
            handleImg.sprite = AcquireSharedCircleSprite(64);
            holdsSharedSpriteRef = true;
            handleImg.preserveAspect = true;
            handleImg.color = new Color(0.2f, 0.35f, 0.55f, 1.0f);

            slider = sliderGo.AddComponent<Slider>();
            slider.fillRect = fillRect;
            slider.handleRect = handleRect;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = MIN_STEP;
            slider.maxValue = MAX_STEP;
            slider.wholeNumbers = true;
            slider.SetValueWithoutNotify(currentStep);
            slider.onValueChanged.AddListener(delegate(float val)
            {
                SetStep(MathUtils.RoundToInt(val), true);
            });
        }

        public void UpdateLayout(float beginX, float cursorYTopDown, float width, float sliderHeight, int fontSize)
        {
            if (panelRect == null)
            {
                return;
            }

            panelRect.anchoredPosition = new Vector2(beginX, -cursorYTopDown);
            panelRect.sizeDelta = new Vector2(width, sliderHeight);
            if (label != null)
            {
                label.fontSize = fontSize;
            }
            float trackHeight = MathUtils.Max(4.0f, 0.14f * sliderHeight);
            float knobSize = MathUtils.Max(12.0f, 0.36f * sliderHeight);
            if (trackBgRect != null)
            {
                trackBgRect.sizeDelta = new Vector2(0.0f, trackHeight);
            }
            if (fillAreaRect != null)
            {
                fillAreaRect.sizeDelta = new Vector2(0.0f, trackHeight);
            }
            if (handleAreaRect != null)
            {
                handleAreaRect.sizeDelta = new Vector2(0.0f, knobSize);
            }
            if (handleRect != null)
            {
                handleRect.sizeDelta = new Vector2(knobSize, 0.0f);
            }
        }

        public bool IsPointerOver(Vector3 screenPos, Camera uiCamera)
        {
            return panelRect != null &&
                RectTransformUtility.RectangleContainsScreenPoint(panelRect, screenPos, uiCamera);
        }

        public void ProcessScrollWheel(Vector3 screenPos, Camera uiCamera, float wheelDelta)
        {
            if (IsPointerOver(screenPos, uiCamera) && (wheelDelta > 0.001f || wheelDelta < -0.001f))
            {
                int deltaStep = wheelDelta > 0.0f ? 1 : -1;
                SetStep(currentStep + deltaStep, true);
            }
        }

        public void SetStep(int step, bool notifyPendingChange)
        {
            int clamped = MathUtils.Clamp(step, MIN_STEP, MAX_STEP);
            bool changed = clamped != currentStep;
            currentStep = clamped;
            currentValue = ComputeValueFromStep(clamped);
            if (label != null)
            {
                label.text = FormatLabel(currentStep);
            }
            if (slider != null && MathUtils.RoundToInt(slider.value) != currentStep)
            {
                slider.SetValueWithoutNotify(currentStep);
            }
            if (notifyPendingChange && changed)
            {
                hasPendingChange = true;
                pendingValue = currentValue;
            }
        }

        public bool ConsumePendingChange(out float outNewValue)
        {
            if (hasPendingChange)
            {
                hasPendingChange = false;
                outNewValue = pendingValue;
                return true;
            }
            outNewValue = currentValue;
            return false;
        }

        public static float ComputeValueFromStep(int step)
        {
            int clamped = MathUtils.Clamp(step, MIN_STEP, MAX_STEP);
            return StepValues[clamped];
        }

        public string FormatLabel(int step)
        {
            int clamped = MathUtils.Clamp(step, MIN_STEP, MAX_STEP);
            return labelPrefix + StepSuffixes[clamped];
        }

        static Sprite AcquireSharedCircleSprite(int resolution)
        {
            if (sharedCircleKnobSprite == null || sharedCircleKnobTexture == null)
            {
                sharedCircleKnobTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
                sharedCircleKnobTexture.wrapMode = TextureWrapMode.Clamp;
                sharedCircleKnobTexture.filterMode = FilterMode.Bilinear;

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

                sharedCircleKnobTexture.SetPixels(pixels);
                sharedCircleKnobTexture.Apply(false, true);

                sharedCircleKnobSprite = Sprite.Create(
                    sharedCircleKnobTexture,
                    new Rect(0.0f, 0.0f, resolution, resolution),
                    new Vector2(0.5f, 0.5f));
            }
            sharedCircleKnobRefCount++;
            return sharedCircleKnobSprite;
        }

        public void Dispose()
        {
            if (holdsSharedSpriteRef)
            {
                holdsSharedSpriteRef = false;
                sharedCircleKnobRefCount--;
                if (sharedCircleKnobRefCount <= 0)
                {
                    sharedCircleKnobRefCount = 0;
                    if (sharedCircleKnobSprite != null)
                    {
                        UnityEngine.Object.Destroy(sharedCircleKnobSprite);
                        sharedCircleKnobSprite = null;
                    }
                    if (sharedCircleKnobTexture != null)
                    {
                        UnityEngine.Object.Destroy(sharedCircleKnobTexture);
                        sharedCircleKnobTexture = null;
                    }
                }
            }
        }
    }
}
