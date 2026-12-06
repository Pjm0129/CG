using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ItemEffectUI : MonoBehaviour
{
    private PlayerItemEffects speedEffects;
    private PlayerReflectShield reflectShield;
    private PlayerHealth health;

    private GameObject canvasObject;
    private Text effectText;

    private void OnEnable()
    {
        Debug.Log(
            "[ItemEffectUI] 활성화됨: " + gameObject.name,
            this
        );
    }

    private void Start()
    {
        CreateUI();
        FindEffects();

        health = GetComponent<PlayerHealth>();

        if (health == null)
            health = GetComponentInParent<PlayerHealth>();

        Debug.Log("[ItemEffectUI] UI 생성 완료", this);
    }

    private void LateUpdate()
    {
        if (effectText == null)
            return;

        FindEffects();

        if (health != null && health.IsDead)
        {
            canvasObject.SetActive(false);
            return;
        }

        string message = "";

        if (speedEffects != null && speedEffects.IsSpeedActive)
        {
            message =
                "SPEED UP   " +
                speedEffects.SpeedRemainingTime.ToString("0.0") +
                "s";
        }

        if (reflectShield != null && reflectShield.IsActive)
        {
            if (message.Length > 0)
                message += "\n";

            message +=
                "REFLECT    " +
                reflectShield.RemainingTime.ToString("0.0") +
                "s";
        }

        effectText.text = message.Length > 0
            ? message
            : "ITEM EFFECTS\nREADY";
    }

    private void FindEffects()
    {
        if (speedEffects == null)
        {
            speedEffects = GetComponent<PlayerItemEffects>();

            if (speedEffects == null)
                speedEffects = GetComponentInParent<PlayerItemEffects>();

            if (speedEffects == null)
                speedEffects = GetComponentInChildren<PlayerItemEffects>();
        }

        if (reflectShield == null)
        {
            reflectShield = GetComponent<PlayerReflectShield>();

            if (reflectShield == null)
                reflectShield = GetComponentInParent<PlayerReflectShield>();

            if (reflectShield == null)
                reflectShield = GetComponentInChildren<PlayerReflectShield>();
        }
    }

    private void CreateUI()
    {
        canvasObject = new GameObject(
            "Item Effect Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler)
        );

        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 95;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject panel = new GameObject(
            "Item Effect Panel",
            typeof(RectTransform),
            typeof(Image)
        );

        panel.transform.SetParent(canvasObject.transform, false);

        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.035f, 0.05f, 0.09f, 0.95f);
        background.raycastTarget = false;

        RectTransform panelRect =
            panel.GetComponent<RectTransform>();

        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.zero;
        panelRect.pivot = Vector2.zero;
        panelRect.anchoredPosition = new Vector2(36f, 36f);
        panelRect.sizeDelta = new Vector2(380f, 110f);

        GameObject textObject = new GameObject(
            "Effect Time Text",
            typeof(RectTransform),
            typeof(Text)
        );

        textObject.transform.SetParent(panel.transform, false);

        effectText = textObject.GetComponent<Text>();
        effectText.font =
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        effectText.text = "ITEM EFFECTS\nREADY";
        effectText.fontSize = 28;
        effectText.alignment = TextAnchor.MiddleLeft;
        effectText.color = Color.white;
        effectText.raycastTarget = false;

        RectTransform textRect = effectText.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(20f, 10f);
        textRect.offsetMax = new Vector2(-20f, -10f);
    }

    private void OnDestroy()
    {
        if (canvasObject != null)
            Destroy(canvasObject);
    }
}