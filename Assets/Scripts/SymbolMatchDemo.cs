
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;

public class SymbolMatchDemo : MonoBehaviour
{
    private readonly string[] symbols =
    {
        "STAR", "DIAMOND", "CIRCLE",
        "SUN", "HEART", "CROWN"
    };

    private readonly Color[] symbolColors =
    {
        new Color(1f, 0.8f, 0.2f),
        new Color(0.3f, 0.8f, 1f),
        new Color(0.4f, 0.9f, 0.6f),
        new Color(1f, 0.65f, 0.2f),
        new Color(1f, 0.4f, 0.55f),
        new Color(0.7f, 0.55f, 1f)
    };

    private TextMeshProUGUI[] reelTexts =
        new TextMeshProUGUI[3];

    private TextMeshProUGUI statusText;
    private TextMeshProUGUI counterText;
    private Button spinButton;

    private bool isSpinning;
    private int roundsPlayed;
    private int matchesFound;

    private void Start()
    {
        SetupEventSystem();
        CreateGameUI();
    }

    // Make sure UI buttons can receive mouse clicks.
    private void SetupEventSystem()
    {
        EventSystem eventSystem =
            FindFirstObjectByType<EventSystem>();

        if (eventSystem == null)
        {
            GameObject eventObject =
                new GameObject("EventSystem");

            eventSystem =
                eventObject.AddComponent<EventSystem>();
        }

        if (eventSystem.GetComponent<BaseInputModule>() == null)
        {
            eventSystem.gameObject
                .AddComponent<StandaloneInputModule>();
        }
    }

    private void CreateGameUI()
    {
        GameObject canvasObject =
            new GameObject("GameCanvas");

        Canvas canvas =
            canvasObject.AddComponent<Canvas>();

        canvas.renderMode =
            RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1280, 720);

        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        Transform root = canvasObject.transform;

        // Background
        GameObject background =
            CreatePanel(root, "Background",
            Vector2.zero, new Vector2(1280, 720),
            new Color(0.055f, 0.075f, 0.13f));

        background.GetComponent<RectTransform>()
            .anchorMin = Vector2.zero;

        background.GetComponent<RectTransform>()
            .anchorMax = Vector2.one;

        background.GetComponent<RectTransform>()
            .offsetMin = Vector2.zero;

        background.GetComponent<RectTransform>()
            .offsetMax = Vector2.zero;

        CreateText(root, "Game Title",
            "SYMBOL MATCH", 48,
            new Vector2(0, 245),
            new Vector2(800, 80),
            Color.white);

        CreateText(root, "Subtitle",
            "Three Reels - Match All Three Symbols",
            22, new Vector2(0, 190),
            new Vector2(800, 45),
            new Color(0.75f, 0.82f, 0.95f));

        // Create three reels.
        for (int i = 0; i < 3; i++)
        {
            float xPosition = (i - 1) * 230;

            GameObject reel = CreatePanel(
                root,
                "Reel " + (i + 1),
                new Vector2(xPosition, 35),
                new Vector2(190, 190),
                new Color(0.14f, 0.19f, 0.29f));

            reelTexts[i] = CreateText(
                reel.transform,
                "Reel Symbol",
                "READY",
                36,
                Vector2.zero,
                new Vector2(175, 150),
                symbolColors[i]);
        }

        statusText = CreateText(
            root,
            "Status",
            "Press SPIN to start!",
            27,
            new Vector2(0, -115),
            new Vector2(900, 55),
            Color.white);

        counterText = CreateText(
            root,
            "Match Counter",
            "Rounds: 0  |  Matches: 0",
            20,
            new Vector2(0, -165),
            new Vector2(700, 45),
            new Color(0.7f, 0.8f, 0.95f));

        CreateSpinButton(root);
    }

    private GameObject CreatePanel(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        GameObject panel = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image));

        panel.transform.SetParent(parent, false);

        RectTransform rect =
            panel.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        panel.GetComponent<Image>().color = color;

        return panel;
    }

    private TextMeshProUGUI CreateText(
        Transform parent,
        string objectName,
        string value,
        float fontSize,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(TextMeshProUGUI));

        textObject.transform.SetParent(parent, false);

        RectTransform rect =
            textObject.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TextMeshProUGUI text =
            textObject.GetComponent<TextMeshProUGUI>();

        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.raycastTarget = false;

        return text;
    }

    private void CreateSpinButton(Transform parent)
    {
        GameObject buttonObject = new GameObject(
            "Spin Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button));

        buttonObject.transform.SetParent(parent, false);

        RectTransform rect =
            buttonObject.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, -255);
        rect.sizeDelta = new Vector2(270, 75);

        Image buttonImage =
            buttonObject.GetComponent<Image>();

        buttonImage.color =
            new Color(0.15f, 0.52f, 0.9f);

        spinButton =
            buttonObject.GetComponent<Button>();

        spinButton.targetGraphic = buttonImage;

        spinButton.onClick.AddListener(StartSpin);

        TextMeshProUGUI buttonLabel = CreateText(
            buttonObject.transform,
            "Button Label",
            "SPIN",
            30,
            Vector2.zero,
            new Vector2(250, 65),
            Color.white);

        buttonLabel.raycastTarget = false;
    }

    private void StartSpin()
    {
        if (!isSpinning)
        {
            StartCoroutine(SpinReels());
        }
    }

    private IEnumerator SpinReels()
    {
        isSpinning = true;
        spinButton.interactable = false;

        statusText.text = "Reels are spinning...";

        int[] finalResults = new int[3];

        // Each reel stops at a different time.
        for (int i = 0; i < 3; i++)
        {
            float duration = 1.2f + (i * 0.55f);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                int randomIndex =
                    Random.Range(0, symbols.Length);

                ShowSymbol(i, randomIndex);

                elapsed += 0.08f;

                yield return new WaitForSeconds(0.08f);
            }

            finalResults[i] =
                Random.Range(0, symbols.Length);

            ShowSymbol(i, finalResults[i]);
        }

        roundsPlayed++;

        bool allMatch =
            finalResults[0] == finalResults[1] &&
            finalResults[1] == finalResults[2];

        if (allMatch)
        {
            matchesFound++;

            statusText.text =
                "ALL THREE MATCH! WELL DONE!";
        }
        else
        {
            statusText.text =
                "No match. Try again!";
        }

        counterText.text =
            "Rounds: " + roundsPlayed +
            "  |  Matches: " + matchesFound;

        isSpinning = false;
        spinButton.interactable = true;
    }

    private void ShowSymbol(int reelIndex, int symbolIndex)
    {
        reelTexts[reelIndex].text =
            symbols[symbolIndex];

        reelTexts[reelIndex].color =
            symbolColors[symbolIndex];
    }
}


