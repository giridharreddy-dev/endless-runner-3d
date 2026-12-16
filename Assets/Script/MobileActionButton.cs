using UnityEngine;
using UnityEngine.EventSystems;

public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, ICancelHandler
{
    public enum ActionType
    {
        MoveLeft = 0,
        MoveRight = 1,
        Jump = 2,
        Roll = 3
    }

    [SerializeField] private Player player;
    [SerializeField] private ActionType action = ActionType.MoveLeft;
    [SerializeField] private float minTriggerInterval = 0.15f;

    private static float lastAnyTouchTime = -10f;

    private bool isPressed;
    private int activePointerId = int.MinValue;
    private float lastTriggerTime = -10f;

    void Awake()
    {
        if (player == null)
        {
            player = FindObjectOfType<Player>();
        }
    }

    void OnDisable()
    {
        ResetPressState();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            ResetPressState();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null || player.HasEnded || Time.timeScale <= 0f)
        {
            return;
        }

        if (Time.unscaledTime < lastAnyTouchTime)
        {
            lastAnyTouchTime = -10f;
        }

        if (eventData.pointerId >= 0)
        {
            lastAnyTouchTime = Time.unscaledTime;
        }
        else if (Time.unscaledTime - lastAnyTouchTime < 0.85f)
        {
            // Ignore synthetic/compatibility mouse clicks emitted right after a touch tap.
            return;
        }

        if (isPressed && Time.unscaledTime - lastTriggerTime < 1.0f)
        {
            return;
        }

        if (Time.unscaledTime - lastTriggerTime < minTriggerInterval)
        {
            return;
        }

        isPressed = true;
        activePointerId = eventData.pointerId;
        lastTriggerTime = Time.unscaledTime;

        ExecuteAction();

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointerId)
        {
            ResetPressState();
        }
    }

    public void OnCancel(BaseEventData eventData)
    {
        ResetPressState();
    }

    private void ExecuteAction()
    {
        switch (action)
        {
            case ActionType.MoveLeft:
                player.MoveLeft();
                break;
            case ActionType.MoveRight:
                player.MoveRight();
                break;
            case ActionType.Jump:
                player.Jump();
                break;
            case ActionType.Roll:
                player.Roll();
                break;
        }
    }

    private void ResetPressState()
    {
        isPressed = false;
        activePointerId = int.MinValue;
    }
}
