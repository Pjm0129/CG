using UnityEngine;
using UnityEngine.UI;
using StarterAssets;

[DisallowMultipleComponent]
public class DashCooldownUI : MonoBehaviour
{
    private PlayerDash dash;
    private PlayerHealth health;

    private GameObject canvasObject;
    private Text dashText;

    private void Start()
    {
        dash = GetComponent<PlayerDash>();
        health = GetComponent<PlayerHealth>();

        if (dash == null)
        {
            Debug.LogError(
                "[DashCooldownUI] PlayerDash와 같은 오브젝트에 붙여주세요.",
                this
            );

            enabled = false;
            return;
        }

        CreateUI();
    }

    private void LateUpdate()
    {
        if (dashText == null || dash == null)
            return;

        if (health != null && health.IsDead)
        {
            canvasObject.SetActive(false);
            return;
        }

        if (dash.IsDashing)
        {
            dashText.text = "DASH : DASHING";
            dashText.color = new Color(0.3f, 0.85f, 1f);
        }
        else if (dash.IsDashReady)
        {
            dashText.text = "DASH : READY";
            dashText.color = new Color(0.2f, 0.9f, 0.65f);
        }
        else
        {
            dashText.text =
                "DASH : " +
                dash.CooldownRemaining.ToString("0.0") +
                "s";

            dashText.color = new Color(1f, 0.75f, 0.25f);
        }
    }

    private void CreateUI()
    {
        canvasObject = new GameObject(
            "Dash Cooldown Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler)
        );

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
            "Dash Panel",
            typeof(RectTransform),
            typeof(Image)
        );

        panel.transform.SetParent(canvasObject.transform, false);

        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.035f, 0.05f, 0.09f, 0.9f);
        background.raycastTarget = false;

        RectTransform panelRect =
            panel.GetComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0.5f, 0f);
        panelRect.anchorMax = new Vector2(0.5f, 0f);
        panelRect.pivot = new Vector2(0.5f, 0f);
        panelRect.anchoredPosition = new Vector2(0f, 36f);
        panelRect.sizeDelta = new Vector2(360f, 70f);

        GameObject textObject = new GameObject(
            "Dash Text",
            typeof(RectTransform),
            typeof(Text)
        );

        textObject.transform.SetParent(panel.transform, false);

        dashText = textObject.GetComponent<Text>();
        dashText.font =
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        dashText.fontSize = 28;
        dashText.alignment = TextAnchor.MiddleCenter;
        dashText.text = "DASH : READY";
        dashText.color = new Color(0.2f, 0.9f, 0.65f);
        dashText.raycastTarget = false;

        RectTransform textRect = dashText.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10f, 5f);
        textRect.offsetMax = new Vector2(-10f, -5f);
    }

    private void OnDestroy()
    {
        if (canvasObject != null)
            Destroy(canvasObject);
    }
}