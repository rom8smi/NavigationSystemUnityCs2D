using UnityEngine;
using UnityEngine.UI;

namespace Rts
{
    public class FPSCounterUISystem
    {
        Text fpsText;
        float fpsTimeAccumulator;
        int fpsFrameCount;

        public void Create(Transform canvasTransform, Font uiFont)
        {
            fpsTimeAccumulator = 0.0f;
            fpsFrameCount = 0;

            GameObject fpsGo = new GameObject("FpsCounter");
            fpsGo.transform.SetParent(canvasTransform, false);
            RectTransform fpsRect = fpsGo.AddComponent<RectTransform>();
            fpsRect.anchorMin = new Vector2(0.0f, 1.0f);
            fpsRect.anchorMax = new Vector2(0.0f, 1.0f);
            fpsRect.pivot = new Vector2(0.0f, 1.0f);
            fpsRect.anchoredPosition = new Vector2(8.0f, -8.0f);
            fpsRect.sizeDelta = new Vector2(160.0f, 50.0f);

            fpsText = fpsGo.AddComponent<Text>();
            fpsText.font = uiFont;
            fpsText.fontSize = 28;
            fpsText.color = Color.white;
            fpsText.alignment = TextAnchor.UpperLeft;
            fpsText.raycastTarget = false;
            fpsText.text = "0 FPS";
        }

        public void Update(float dt)
        {
            fpsTimeAccumulator += dt;
            fpsFrameCount++;
            if (fpsTimeAccumulator >= 0.5f)
            {
                int fps = MathUtils.RoundToInt(fpsFrameCount / fpsTimeAccumulator);
                if (fpsText != null)
                {
                    fpsText.text = fps.ToString() + " FPS";
                }
                fpsTimeAccumulator = 0.0f;
                fpsFrameCount = 0;
            }
        }
    }
}
