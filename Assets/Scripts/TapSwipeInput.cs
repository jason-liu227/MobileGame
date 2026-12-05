using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using UnityEngine.InputSystem;

public class TapSwipeInput : MonoBehaviour
{
    public float swipeDp = 50f;
    public float tapMax = 0.3f;

    private PlayerGravity player;

    private readonly List<RaycastResult> uiHits = new();
    private PointerEventData pointerData;

    void Awake()
    {
        player = FindFirstObjectByType<PlayerGravity>();

        if (player == null)
        {
            Debug.LogError("Could not find PlayerGravity!");
        }
    }

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private bool IsOverUI(Vector2 position)
    {
        if (EventSystem.current == null)
            return false;

        if (pointerData == null)
        {
            pointerData = new PointerEventData(EventSystem.current);
        }

        pointerData.Reset();
        pointerData.position = position;

        uiHits.Clear();
        EventSystem.current.RaycastAll(pointerData, uiHits);

        foreach (var hit in uiHits)
        {
            if (hit.module is GraphicRaycaster &&
                hit.gameObject.GetComponentInParent<Selectable>() != null)
            {
                return true;
            }
        }

        return false;
    }

    void Update()
    {
        if (LifecycleGuard.IsPaused || player == null)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            player.FlipGravity();
        }

        foreach (var t in Touch.activeTouches)
        {
            if (t.phase != TouchPhase.Ended)
                continue;

            // Prevent UI interactions from triggering gameplay input.
            if (IsOverUI(t.startScreenPosition) ||
                IsOverUI(t.screenPosition))
            {
                continue;
            }

            float px = swipeDp *
                Mathf.Max(Screen.dpi, 160f) / 160f;

            Vector2 d = t.screenPosition -
                t.startScreenPosition;

            if (d.magnitude >= px)
            {
                Debug.Log("Swipe " + d.normalized);
            }
            else if (t.time - t.startTime < tapMax)
            {
                Debug.Log("Tap");
                player.FlipGravity();
            }
        }
    }
}
