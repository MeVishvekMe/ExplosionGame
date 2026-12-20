using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Small hover/press lift for the Unity menu buttons (unscaled so menus animate while paused).</summary>
public sealed class UiButtonMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler {
    public RectTransform visual;
    public float hoverLift = 3f;
    public float pressDrop = 3f;

    private bool hovered;
    private bool pressed;
    private float target;
    private float current;

    private void OnDisable() {
        hovered = false;
        pressed = false;
        target = 0f;
        current = 0f;
        if (visual != null) {
            var p = visual.anchoredPosition;
            p.y = 0f;
            visual.anchoredPosition = p;
        }
    }

    public void OnPointerEnter(PointerEventData eventData) {
        hovered = true;
        RefreshTarget();
    }

    public void OnPointerExit(PointerEventData eventData) {
        hovered = false;
        pressed = false;
        RefreshTarget();
    }

    public void OnPointerDown(PointerEventData eventData) {
        pressed = true;
        RefreshTarget();
    }

    public void OnPointerUp(PointerEventData eventData) {
        pressed = false;
        RefreshTarget();
    }

    private void RefreshTarget() {
        target = pressed ? -pressDrop : hovered ? hoverLift : 0f;
    }

    private void Update() {
        if (visual == null) return;
        float k = 1f - Mathf.Exp(-24f * Time.unscaledDeltaTime);
        current = Mathf.Lerp(current, target, k);
        if (Mathf.Abs(current - target) < 0.01f) current = target;
        var p = visual.anchoredPosition;
        p.y = current;
        visual.anchoredPosition = p;
    }
}
