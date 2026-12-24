using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Small hover/press lift for the Unity menu buttons (unscaled so menus animate while paused).</summary>
public sealed class UiButtonMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler {
    public RectTransform visual;
    public float hoverLift = 3f;
    public float pressDrop = 3f;

    private bool hovered;
    private bool pressed;
    [Min(0)] public float duration = .11f;
    private Tween motion;

    private void OnDisable() {
        hovered = false;
        pressed = false;
        motion?.Kill();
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
        motion?.Kill();
        float target = pressed ? -pressDrop : hovered ? hoverLift : 0;
        motion = visual.DOAnchorPosY(target, duration).SetEase(Ease.OutQuad).SetUpdate(true);
    }
}
