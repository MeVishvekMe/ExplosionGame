using UnityEngine.InputSystem;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class HomeCarousel : MonoBehaviour {
    [System.Serializable]
    public class Entry {
        public Button hull;
        public Image thumbnail, border;
        public GameObject caption;
    }

    [Header("Dart, Orbit, Bastion")]
    public Entry[] entries;
    public Image preview;
    public Color selectedColor, idleColor;
    public Button previous, next, play, help, settings, sound, fullscreen, credits, closeCredits;
    public GameObject creditsPanel, main;
    public Image soundIcon;
    public Sprite volumeOn, volumeOff;
    public TextMeshProUGUI best;
    [Header("Motion in canvas units and seconds")]
    [Min(0)] public float slideDuration = 0.24f;
    [Min(0)] public float hoverHeight = 7f;
    [Min(0)] public float hoverFrequency = 0.35f;

    public int Index { get; private set; }
    public Sprite Hull => entries[Index].thumbnail.sprite;

    private Vector2 rest;
    private Tween hover, slide, fade;

    private void Awake() {
        rest = preview.rectTransform.anchoredPosition;
        for (int i = 0; i < entries.Length; i++) {
            int id = i;
            entries[i].hull.onClick.AddListener(() => Select(id));
        }
        previous.onClick.AddListener(() => Select(Index - 1));
        next.onClick.AddListener(() => Select(Index + 1));
        credits.onClick.AddListener(() => ShowCredits(true));
        closeCredits.onClick.AddListener(() => ShowCredits(false));
        RefreshSelection();
    }

    private void OnEnable() {
        if (hoverFrequency > 0 && hoverHeight > 0)
            hover = preview.rectTransform.DOAnchorPosY(rest.y + hoverHeight, .5f / hoverFrequency)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
    }

    private void OnDisable() {
        hover?.Kill();
        slide?.Kill();
        fade?.Kill();
        preview.rectTransform.anchoredPosition = rest;
        preview.canvasRenderer.SetAlpha(1);
    }

    private void ShowCredits(bool open) {
        main.SetActive(!open);
        creditsPanel.SetActive(open);
        (open ? closeCredits : credits).Select();
    }

    private void Select(int requested) {
        int count = entries.Length;
        int selected = (requested + count) % count;
        if (Index != selected) {
            int direction = selected == (Index + 1) % count ? 1 : -1;
            Index = selected;
            RefreshSelection();
            slide?.Kill();
            fade?.Kill();
            preview.rectTransform.anchoredPosition = new Vector2(rest.x + direction * 48f, preview.rectTransform.anchoredPosition.y);
            slide = preview.rectTransform.DOAnchorPosX(rest.x, slideDuration)
                .SetEase(Ease.OutCubic).SetUpdate(true);
            fade = DOVirtual.Float(.4f, 1f, slideDuration, preview.canvasRenderer.SetAlpha).SetUpdate(true);
        }
        play.Select();
    }

    private void RefreshSelection() {
        preview.sprite = Hull;
        for (int i = 0; i < entries.Length; i++) {
            entries[i].caption.SetActive(i == Index);
            entries[i].border.color = i == Index ? selectedColor : idleColor;
        }
    }

    private void Update() {
        if (creditsPanel.activeSelf) {
            if (GameInput.Pressed(Key.Escape)) ShowCredits(false);
            return;
        }
        if (GameInput.Pressed(Key.LeftArrow)) Select(Index - 1);
        if (GameInput.Pressed(Key.RightArrow)) Select(Index + 1);
    }
}
