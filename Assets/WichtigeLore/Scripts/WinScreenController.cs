using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public class WinScreenController : MonoBehaviour
{
    static bool shown;

    Image background;
    CanvasGroup content;

    public static void Show()
    {
        if (shown) return;
        shown = true;
        new GameObject("WinScreenController").AddComponent<WinScreenController>();
    }

    void Start()
    {
        FirstPersonController fpc = FindFirstObjectByType<FirstPersonController>();
        if (fpc != null) fpc.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (EventSystem.current == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        Build();
        StartCoroutine(FadeIn());
    }

    void Update()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    IEnumerator FadeIn()
    {
        float t = 0f;
        while (t < 1.5f)
        {
            t += Time.deltaTime;
            background.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / 1.0f));
            content.alpha = Mathf.Clamp01((t - 0.5f) / 1.0f);
            yield return null;
        }
        background.color = Color.black;
        content.alpha = 1f;
        content.interactable = true;
        content.blocksRaycasts = true;
    }

    void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(transform, false);
        background = bg.AddComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0f);
        Stretch(background.rectTransform);

        GameObject contentGo = new GameObject("Content");
        contentGo.transform.SetParent(transform, false);
        content = contentGo.AddComponent<CanvasGroup>();
        content.alpha = 0f;
        content.interactable = false;
        content.blocksRaycasts = false;
        Stretch(contentGo.AddComponent<RectTransform>());

        GameObject titleGo = new GameObject("Title");
        titleGo.transform.SetParent(contentGo.transform, false);
        TextMeshProUGUI title = titleGo.AddComponent<TextMeshProUGUI>();
        title.text = "YOU WON";
        title.fontSize = 140;
        title.fontStyle = FontStyles.Bold;
        title.alignment = TextAlignmentOptions.Center;
        title.color = new Color(0.85f, 0.1f, 0.1f);
        RectTransform titleRect = title.rectTransform;
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.sizeDelta = new Vector2(1400f, 220f);
        titleRect.anchoredPosition = new Vector2(0f, 120f);

        GameObject buttonGo = new GameObject("PlayAgainButton");
        buttonGo.transform.SetParent(contentGo.transform, false);
        Image buttonImage = buttonGo.AddComponent<Image>();
        buttonImage.color = new Color(1f, 1f, 1f, 0.9f);
        Button button = buttonGo.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.85f, 0.1f, 0.1f);
        colors.pressedColor = new Color(0.6f, 0.05f, 0.05f);
        button.colors = colors;
        button.onClick.AddListener(PlayAgain);
        RectTransform buttonRect = buttonImage.rectTransform;
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(420f, 100f);
        buttonRect.anchoredPosition = new Vector2(0f, -120f);

        GameObject labelGo = new GameObject("Label");
        labelGo.transform.SetParent(buttonGo.transform, false);
        TextMeshProUGUI label = labelGo.AddComponent<TextMeshProUGUI>();
        label.text = "PLAY AGAIN";
        label.fontSize = 48;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.black;
        label.raycastTarget = false;
        Stretch(label.rectTransform);
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    void PlayAgain()
    {
        shown = false;
        Time.timeScale = 1f;
        GameController.playAgainRequested = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        shown = false;
    }
}
