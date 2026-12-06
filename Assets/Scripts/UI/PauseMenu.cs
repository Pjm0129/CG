using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using StarterAssets;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerHealth))]
public class PauseMenu : MonoBehaviour
{
    private PlayerHealth health;
    private PlayerInput playerInput;
    private ThirdPersonController movement;
    private PlayerDash dash;
    private StarterAssetsInputs starterInputs;

    private GameObject canvasObject;
    private GameObject pausePanel;

    private bool isPaused;
    private float previousTimeScale;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;

    private bool inputWasActive;
    private bool movementWasEnabled;
    private bool dashWasEnabled;
    private bool previousCursorLocked;
    private bool previousLookEnabled;

    private void Start()
    {
        health = GetComponent<PlayerHealth>();
        playerInput = GetComponent<PlayerInput>();
        movement = GetComponent<ThirdPersonController>();
        dash = GetComponent<PlayerDash>();
        starterInputs = GetComponent<StarterAssetsInputs>();

        BuildUI();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused || health == null || health.IsDead)
            return;

        if (Time.timeScale <= 0f)
            return;

        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        if (movement != null)
        {
            movementWasEnabled = movement.enabled;
            movement.enabled = false;
        }

        if (dash != null)
        {
            dashWasEnabled = dash.enabled;
            dash.enabled = false;
        }

        if (playerInput != null)
        {
            inputWasActive = playerInput.inputIsActive;

            if (inputWasActive)
                playerInput.DeactivateInput();
        }

        if (starterInputs != null)
        {
            previousCursorLocked = starterInputs.cursorLocked;
            previousLookEnabled = starterInputs.cursorInputForLook;

            starterInputs.cursorLocked = false;
            starterInputs.cursorInputForLook = false;
            starterInputs.look = Vector2.zero;
        }

        EnsureEventSystem();

        isPaused = true;
        pausePanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        if (health == null || health.IsDead)
        {
            isPaused = false;
            pausePanel.SetActive(false);
            return;
        }

        isPaused = false;
        pausePanel.SetActive(false);

        RestorePlayer();
        Time.timeScale = previousTimeScale;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void OnResumeButtonClicked()
    {
        if (!isPaused || health == null || health.IsDead)
            return;

        GameSoundManager.Play(GameSound.Click);
        ResumeGame();
    }

    private void RestorePlayer()
    {
        if (playerInput != null && inputWasActive)
            playerInput.ActivateInput();

        if (movement != null)
            movement.enabled = movementWasEnabled;

        if (dash != null)
            dash.enabled = dashWasEnabled;

        if (starterInputs != null)
        {
            starterInputs.cursorLocked = previousCursorLocked;
            starterInputs.cursorInputForLook = previousLookEnabled;
            starterInputs.look = Vector2.zero;
        }

        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void BuildUI()
    {
        canvasObject = new GameObject(
            "Pause Menu Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject panelObject = new GameObject(
            "Pause Overlay",
            typeof(RectTransform),
            typeof(Image)
        );

        panelObject.transform.SetParent(
            canvasObject.transform,
            false
        );

        RectTransform panelRect =
            panelObject.GetComponent<RectTransform>();

        Stretch(panelRect);

        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.78f);
        panelImage.raycastTarget = true;

        pausePanel = panelObject;

        Font font = Resources.GetBuiltinResource<Font>(
            "LegacyRuntime.ttf"
        );

        Text title = MakeText(
            "Pause Title",
            panelObject.transform,
            "PAUSED",
            72,
            font
        );

        Place(
            title.rectTransform,
            new Vector2(0f, 120f),
            new Vector2(700f, 110f)
        );

        Text description = MakeText(
            "Pause Description",
            panelObject.transform,
            "Press ESC to resume",
            28,
            font
        );

        Place(
            description.rectTransform,
            new Vector2(0f, 25f),
            new Vector2(700f, 60f)
        );

        GameObject buttonObject = new GameObject(
            "Resume Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        buttonObject.transform.SetParent(
            panelObject.transform,
            false
        );

        Place(
            buttonObject.GetComponent<RectTransform>(),
            new Vector2(0f, -90f),
            new Vector2(320f, 80f)
        );

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.12f, 0.55f, 0.43f);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(OnResumeButtonClicked);

        Text buttonText = MakeText(
            "Resume Label",
            buttonObject.transform,
            "RESUME",
            32,
            font
        );

        Stretch(buttonText.rectTransform);

        pausePanel.SetActive(false);
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current != null)
            return;

        GameObject events = new GameObject(
            "Pause EventSystem",
            typeof(EventSystem),
            typeof(InputSystemUIInputModule)
        );

        events.transform.SetParent(
            canvasObject.transform,
            false
        );
    }

    private Text MakeText(
        string objectName,
        Transform parent,
        string value,
        int fontSize,
        Font font)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Text)
        );

        obj.transform.SetParent(parent, false);

        Text text = obj.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;

        return text;
    }

    private void Place(
        RectTransform rect,
        Vector2 position,
        Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void OnDestroy()
    {
        if (isPaused && health != null && !health.IsDead)
        {
            RestorePlayer();
            Time.timeScale = previousTimeScale;
        }

        if (canvasObject != null)
            Destroy(canvasObject);
    }
}