using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UIButton = UnityEngine.UI.Button;

public class SoundToggleButton : MonoBehaviour
{
    [SerializeField] private Text label;
    [SerializeField] private Image background;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private static readonly Color FallbackActiveColor = new Color(1f, 1f, 1f, 0.22f);
    private static readonly Color FallbackMutedColor = new Color(0.85f, 0.2f, 0.2f, 0.35f);

    private UIButton uiButton;

    void Awake()
    {
        uiButton = GetComponent<UIButton>();
        if (label == null)
        {
            label = GetComponentInChildren<Text>(true);
        }
        if (background == null)
        {
            background = GetComponent<Image>();
        }
        if (soundOnSprite == null)
        {
            soundOnSprite = Resources.Load<Sprite>("UI/SoundOnBtn");
        }
        if (soundOffSprite == null)
        {
            soundOffSprite = Resources.Load<Sprite>("UI/SoundOffBtn");
        }
        if (uiButton != null)
        {
            uiButton.onClick.AddListener(HandleClick);
        }
    }

    void OnEnable()
    {
        SoundManager.OnMuteChanged += HandleMuteChanged;
        UpdateVisual(SoundManager.IsMuted);
    }

    void OnDisable()
    {
        SoundManager.OnMuteChanged -= HandleMuteChanged;
    }

    void OnDestroy()
    {
        if (uiButton != null)
        {
            uiButton.onClick.RemoveListener(HandleClick);
        }
    }

    private void HandleClick()
    {
        SoundManager.ToggleMute();
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private void HandleMuteChanged(bool muted)
    {
        UpdateVisual(muted);
    }

    private void UpdateVisual(bool muted)
    {
        if (label != null)
        {
            label.text = muted ? "OFF" : "ON";
        }
        if (background != null)
        {
            Sprite targetSprite = muted ? soundOffSprite : soundOnSprite;
            if (targetSprite != null)
            {
                background.sprite = targetSprite;
                background.type = Image.Type.Simple;
                background.color = Color.white;
            }
            else
            {
                background.color = muted ? FallbackMutedColor : FallbackActiveColor;
            }
        }
    }
}
