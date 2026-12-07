using UnityEngine;
using UnityEngine.UI;

namespace UnityStandardAssets.Characters.FirstPerson
{
    public class StaminaBarController : MonoBehaviour
    {
        public Vector2 size = new Vector2(420f, 12f);
        public float distanceFromBottom = 40f;
        public Color fillColor = new Color(0.9f, 0.9f, 0.85f, 0.9f);
        public Color exhaustedColor = new Color(0.85f, 0.1f, 0.1f, 0.9f);
        public Color backgroundColor = new Color(0f, 0f, 0f, 0.55f);

        FirstPersonController controller;
        RectTransform fill;
        Image fillImage;
        GameObject canvasObject;

        void Start()
        {
            controller = GetComponent<FirstPersonController>();

            canvasObject = new GameObject("StaminaCanvas");
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject bg = new GameObject("StaminaBackground");
            bg.transform.SetParent(canvasObject.transform, false);
            Image bgImage = bg.AddComponent<Image>();
            bgImage.color = backgroundColor;
            bgImage.raycastTarget = false;
            RectTransform bgRect = bgImage.rectTransform;
            bgRect.anchorMin = new Vector2(0.5f, 0f);
            bgRect.anchorMax = new Vector2(0.5f, 0f);
            bgRect.pivot = new Vector2(0.5f, 0f);
            bgRect.sizeDelta = size + new Vector2(6f, 6f);
            bgRect.anchoredPosition = new Vector2(0f, distanceFromBottom);

            GameObject fg = new GameObject("StaminaFill");
            fg.transform.SetParent(bg.transform, false);
            fillImage = fg.AddComponent<Image>();
            fillImage.color = fillColor;
            fillImage.raycastTarget = false;
            fill = fillImage.rectTransform;
            fill.anchorMin = new Vector2(0f, 0f);
            fill.anchorMax = new Vector2(1f, 1f);
            fill.offsetMin = new Vector2(3f, 3f);
            fill.offsetMax = new Vector2(-3f, -3f);
        }

        void LateUpdate()
        {
            if (controller == null || fill == null) return;

            canvasObject.SetActive(controller.enabled);

            float value = Mathf.Clamp01(controller.Stamina01);
            fill.anchorMax = new Vector2(value, 1f);
            fill.gameObject.SetActive(value > 0.02f);
            fillImage.color = controller.IsExhausted ? exhaustedColor : fillColor;
        }
    }
}
