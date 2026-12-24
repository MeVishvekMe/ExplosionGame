using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class GameMenu {
    private struct ButtonRefs {
        public RectTransform root;
        public Button button;
        public Image face;
        public TextMeshProUGUI label;
    }

    private struct SquareRefs {
        public RectTransform root;
        public Button button;
        public Image face;
        public Image icon;
    }

    // ------------------------------------------------------------------
    // Basic factories
    // ------------------------------------------------------------------
    private static RectTransform CreateRect(string name, Transform parent) {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        return rt;
    }

    private static void Stretch(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f) {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    private static void SetCentered(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size) {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private Image CreateImage(Transform parent, string name, Sprite sprite, Color color, bool raycast = false) {
        var rt = CreateRect(name, parent);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = raycast;
        img.type = sprite != null && sprite.border.sqrMagnitude > 0.01f ? Image.Type.Sliced : Image.Type.Simple;
        return img;
    }

    private TextMeshProUGUI CreateText(Transform parent, string name, string content, TMP_FontAsset font, float size,
        Color color, TextAlignmentOptions align, FontStyles style = FontStyles.Normal, bool autoSize = true) {
        var rt = CreateRect(name, parent);
        var text = rt.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = align;
        text.fontStyle = style & ~FontStyles.Bold;
        text.raycastTarget = false;
        text.richText = true;
        text.margin = Vector4.zero;
        text.overflowMode = TextOverflowModes.Overflow;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.enableAutoSizing = autoSize;
        if (autoSize) {
            text.fontSizeMin = Mathf.Min(16f, size);
            text.fontSizeMax = size;
        }
        return text;
    }

    private static LayoutElement SetPreferredHeight(RectTransform rt, float height) {
        var le = rt.gameObject.GetComponent<LayoutElement>();
        if (le == null) le = rt.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;
        return le;
    }

    private static void AddWidthItem(PanelInfo info, RectTransform rt, float initialWidth) {
        rt.sizeDelta = new Vector2(initialWidth, rt.sizeDelta.y);
        info.widthItems.Add(rt);
    }

    private PanelInfo CreatePanel(Screen id, string name, float normalPanelW, float compactPanelW,
        float normalContentW, float compactContentW) {
        var rt = CreateRect(name, overlayRoot);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(normalPanelW, ReferenceHeight);
        rt.anchoredPosition = new Vector2(PanelCenterNormal - ReferenceWidth * 0.5f, 0f);
        var layout = rt.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 26f;
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.childControlWidth = false;
        layout.childForceExpandWidth = false;
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        var info = new PanelInfo {
            root = rt,
            normalPanelWidth = normalPanelW,
            compactPanelWidth = compactPanelW,
            normalContentWidth = normalContentW,
            compactContentWidth = compactContentW
        };
        panels[id] = info;
        return info;
    }

    // ------------------------------------------------------------------
    // Headings, buttons, rows and controls
    // ------------------------------------------------------------------
    private RectTransform CreateHeading(PanelInfo panel, Transform parent, string content, float height, float fontSize = 74f) {
        float width = panel.normalContentWidth;
        var rt = CreateRect("Heading " + content, parent);
        rt.sizeDelta = new Vector2(width, height);
        SetPreferredHeight(rt, height);
        AddWidthItem(panel, rt, width);

        var front = CreateText(rt, "Title", content, bodyFont, fontSize, Cream, TextAlignmentOptions.Center, FontStyles.Bold, true);
        Stretch(front.rectTransform);
        front.textWrappingMode = TextWrappingModes.NoWrap;
        return rt;
    }

    private ButtonRefs CreateButton(Transform parent, string name, string label, bool primary, float width, float height,
        Sprite icon, float fontSize, float iconSize, System.Action onClick) {
        float rootHeight = height;

        var root = CreateRect(name, parent);
        root.sizeDelta = new Vector2(width, rootHeight);
        var le = root.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = width;
        le.preferredHeight = rootHeight;
        le.minHeight = rootHeight;

        var visual = CreateRect("Visual", root);
        Stretch(visual);

        var face = CreateImage(visual, "Face", spriteRound, primary ? Cyan : SliderTrack, true);
        Stretch(face.rectTransform);

        var content = CreateRect("Content", face.transform);
        Stretch(content);
        var h = content.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.childAlignment = TextAnchor.MiddleCenter;
        h.spacing = primary ? 16f : 12f;
        h.padding = new RectOffset(24, 24, 0, 0);
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        if (icon != null) {
            var iconImg = CreateImage(content, "Icon", icon, primary ? PrimaryText : Cyan, false);
            iconImg.preserveAspect = true;
            var ile = iconImg.gameObject.AddComponent<LayoutElement>();
            ile.preferredWidth = iconSize;
            ile.preferredHeight = iconSize;
            ile.minWidth = iconSize;
            ile.minHeight = iconSize;
        }

        var text = CreateText(content, "Label", label, bodyFont, fontSize, primary ? PrimaryText : Cream,
            TextAlignmentOptions.Center, FontStyles.Bold, true);
        text.textWrappingMode = TextWrappingModes.NoWrap;

        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.80f, 0.80f, 0.80f, 1f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.5f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        button.onClick.AddListener(() => onClick());

        var motion = root.gameObject.AddComponent<UiButtonMotion>();
        motion.visual = visual;
        motion.hoverLift = primary ? 3.5f : 3f;
        motion.pressDrop = 3.5f;

        return new ButtonRefs { root = root, button = button, face = face, label = text };
    }

    private Button CreateLinkButton(Transform parent, string name, string label, float width, float height, System.Action onClick) {
        var root = CreateRect(name, parent);
        root.sizeDelta = new Vector2(width, height);
        var le = root.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;
        le.preferredWidth = width;

        var visual = CreateRect("Visual", root);
        Stretch(visual);

        var hit = CreateImage(visual, "Hit", null, new Color(1f, 1f, 1f, 0f), true);
        Stretch(hit.rectTransform);

        var text = CreateText(visual, "Label", label, bodyFont, 30f, LinkColor, TextAlignmentOptions.Center, FontStyles.Normal, false);
        Stretch(text.rectTransform);

        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = hit;
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => onClick());

        var motion = root.gameObject.AddComponent<UiButtonMotion>();
        motion.visual = visual;
        motion.hoverLift = 2f;
        motion.pressDrop = 2f;
        return button;
    }

    private SquareRefs CreateSquareButton(Transform parent, string name, float size, float drop, Sprite icon,
        float iconSize, System.Action onClick) {
        var root = CreateRect(name, parent);
        root.sizeDelta = new Vector2(size, size + drop);
        var le = root.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = size;
        le.preferredHeight = size + drop;
        le.minWidth = size;
        le.minHeight = size + drop;

        var visual = CreateRect("Visual", root);
        Stretch(visual);

        var face = CreateImage(visual, "Face", spriteRound, SliderTrack, true);
        Stretch(face.rectTransform);

        var iconImg = CreateImage(face.transform, "Icon", icon, Cream, false);
        iconImg.preserveAspect = true;
        SetCentered(iconImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
            new Vector2(iconSize, iconSize));

        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = face;
        button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = new Color(0.94f, 0.94f, 0.94f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.5f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        button.onClick.AddListener(() => onClick());

        var motion = root.gameObject.AddComponent<UiButtonMotion>();
        motion.visual = visual;
        motion.hoverLift = 2.5f;
        motion.pressDrop = 2.5f;

        return new SquareRefs { root = root, button = button, face = face, icon = iconImg };
    }

    private RectTransform CreateSliderRow(PanelInfo panel, Transform parent, string label, float min, float max,
        float initial, out Slider slider, out TextMeshProUGUI valueText) {
        float width = panel.normalContentWidth;
        var row = CreateRect("Row " + label, parent);
        row.sizeDelta = new Vector2(width, 84f);
        SetPreferredHeight(row, 84f);
        AddWidthItem(panel, row, width);

        var labelText = CreateText(row, "Label", label, bodyFont, 28f, Cream, TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(labelText.rectTransform, 0f, 0f, 0f, 50f);
        labelText.rectTransform.offsetMin = new Vector2(0f, 50f);
        labelText.rectTransform.offsetMax = new Vector2(0f, 0f);

        valueText = CreateText(row, "Value", Mathf.RoundToInt(initial) + "%", bodyFont, 28f, Cyan,
            TextAlignmentOptions.Right, FontStyles.Bold);
        Stretch(valueText.rectTransform, 0f, 0f, 0f, 50f);
        valueText.rectTransform.offsetMin = new Vector2(0f, 50f);
        valueText.rectTransform.offsetMax = new Vector2(0f, 0f);

        var sliderRoot = CreateRect("Slider", row);
        sliderRoot.anchorMin = new Vector2(0f, 0f);
        sliderRoot.anchorMax = new Vector2(1f, 0f);
        sliderRoot.pivot = new Vector2(0.5f, 0f);
        sliderRoot.sizeDelta = new Vector2(0f, 36f);
        sliderRoot.anchoredPosition = new Vector2(0f, 2f);

        var background = CreateImage(sliderRoot, "Background", spriteRound, SliderTrack, true);
        background.type = Image.Type.Sliced;
        background.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        background.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        background.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        background.rectTransform.sizeDelta = new Vector2(0f, 9f);
        background.rectTransform.anchoredPosition = Vector2.zero;

        var fillArea = CreateRect("Fill Area", sliderRoot);
        fillArea.anchorMin = new Vector2(0f, 0.5f);
        fillArea.anchorMax = new Vector2(1f, 0.5f);
        fillArea.pivot = new Vector2(0.5f, 0.5f);
        fillArea.sizeDelta = new Vector2(0f, 9f);
        fillArea.anchoredPosition = Vector2.zero;

        var fill = CreateImage(fillArea, "Fill", spriteRound, Cyan, false);
        fill.type = Image.Type.Sliced;
        Stretch(fill.rectTransform);

        var handleArea = CreateRect("Handle Slide Area", sliderRoot);
        Stretch(handleArea);

        var handle = CreateImage(handleArea, "Handle", spriteCircle, Color.white, true);
        handle.rectTransform.anchorMin = new Vector2(0f, 0f);
        handle.rectTransform.anchorMax = new Vector2(0f, 1f);
        handle.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        handle.rectTransform.sizeDelta = new Vector2(34f, -2f);
        handle.rectTransform.anchoredPosition = Vector2.zero;

        slider = sliderRoot.gameObject.AddComponent<Slider>();
        slider.transition = Selectable.Transition.None;
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.wholeNumbers = true;
        slider.minValue = min;
        slider.maxValue = max;
        slider.SetValueWithoutNotify(initial);
        slider.value = initial;
        return row;
    }

    private RectTransform CreateToggleRow(PanelInfo panel, Transform parent, string label, bool initial,
        out Toggle toggle, out ToggleVisual visual) {
        float width = panel.normalContentWidth;
        var row = CreateRect("Toggle " + label, parent);
        row.sizeDelta = new Vector2(width, 44f);
        SetPreferredHeight(row, 44f);
        AddWidthItem(panel, row, width);

        var labelText = CreateText(row, "Label", label, bodyFont, 28f, Cream, TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(labelText.rectTransform, 0f, 0f, 96f, 0f);

        var toggleRoot = CreateRect("Switch", row);
        SetCentered(toggleRoot, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(72f, 39f));
        var track = toggleRoot.gameObject.AddComponent<Image>();
        track.sprite = spriteRound;
        track.type = Image.Type.Sliced;
        track.color = initial ? ToggleOn : ToggleOff;
        track.raycastTarget = true;

        var knob = CreateImage(toggleRoot, "Knob", spriteCircle, Color.white, false);
        knob.rectTransform.anchorMin = knob.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        knob.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        knob.rectTransform.sizeDelta = new Vector2(31f, 31f);
        knob.rectTransform.anchoredPosition = new Vector2(initial ? OnKnobX : OffKnobX, 0f);

        toggle = toggleRoot.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = track;
        toggle.graphic = null;
        toggle.transition = Selectable.Transition.None;
        toggle.isOn = initial;

        visual = new ToggleVisual { toggle = toggle, track = track, knob = knob.rectTransform };
        toggleVisuals.Add(visual);
        return row;
    }

    private void BindToggle(Toggle toggle, System.Action<bool> onChanged) {
        toggle.onValueChanged.AddListener(value => {
            if (syncing) return;
            onChanged(value);
        });
    }
}
