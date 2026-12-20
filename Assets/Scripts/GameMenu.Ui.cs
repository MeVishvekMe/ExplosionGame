using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class GameMenu {
    // ------------------------------------------------------------------
    // Root canvas + overlay
    // ------------------------------------------------------------------
    private void BuildUi() {
        if (built) return;
        built = true;

        var canvasGo = new GameObject("MenuCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.layer = 5;
        canvasGo.transform.SetParent(null, false);
        menuCanvas = canvasGo.GetComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 100;
        menuCanvas.pixelPerfect = false;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 100f;

        canvasGo.GetComponent<GraphicRaycaster>().ignoreReversedGraphics = true;

        var canvasRect = (RectTransform)canvasGo.transform;
        overlayRoot = CreateRect("Overlay", canvasRect);
        Stretch(overlayRoot);

        backdropImage = overlayRoot.gameObject.AddComponent<Image>();
        backdropImage.color = Ink;
        backdropImage.raycastTarget = true;
        BuildArena();

        BuildHomePanel();
        BuildSettingsPanel();
        BuildControlsPanel();
        BuildPausedPanel();
        BuildGameOverPanel();
        BuildUtilities();
        BuildPauseButton();

        overlayRoot.gameObject.SetActive(false);
    }

    // Decorative canvas objects only. No gameplay scripts or colliders run in the menu.
    private void BuildArena() {
        arena = CreateRect("Arena", overlayRoot);
        Vector2 center = new Vector2(0.5f, 0.5f);
        SetCentered(arena, center, center, new Vector2(420f, 0f), Vector2.one * 900f);

        RectTransform Art(Transform root, string name, Sprite sprite, Color color, float x, float y, float w, float h, float angle = 0f) {
            var image = CreateImage(root, name, sprite, color);
            image.type = Image.Type.Simple;
            image.preserveAspect = sprite != null;
            SetCentered(image.rectTransform, center, center, new Vector2(x, y), new Vector2(w, h));
            image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
            return image.rectTransform;
        }

        Color floor = Hex("#0B203D");
        Color line = Hex("#194462");
        foreach (float diameter in new[] { 890f, 670f, 450f }) {
            Art(arena, "Boundary", spriteCircle, line, 0, 0, diameter, diameter);
            Art(arena, "Floor", spriteCircle, floor, 0, 0, diameter - 8, diameter - 8);
        }
        for (int i = 0; i < 48; i++) {
            float angle = i * 7.5f;
            Vector2 p = Quaternion.Euler(0, 0, angle) * Vector3.right * 461f;
            bool major = i % 6 == 0;
            Art(arena, "Tick", null, major ? Cyan : line, p.x, p.y, major ? 28 : 10, 4, angle);
        }

        squad = CreateRect("Encounter", arena);
        Stretch(squad);
        void Actor(string name, Sprite sprite, float x, float y, float size, float angle) {
            Art(squad, "Shadow", sprite, Ink, x, y - 14, size, size, angle);
            Art(squad, name, sprite, Color.white, x, y, size, size, angle);
        }

        Actor("BigBig", menuBoss, 215, 220, 328, -9);
        Actor("Chaser", menuEnemy, -269, 238, 139, -147);
        Actor("Chaser", menuEnemy, 326, -163, 122, 94);
        Actor("Chaser", menuEnemy, 183, -330, 88, 65);
        Actor("Player", menuPlayer, -167, -158, 244, -44);
        Art(squad, "Pistol", menuPistol, Color.white, -71, -62, 52, 154, -45);
        shot = Art(squad, "Tracer", null, Yellow, 0, 0, 12, 48, -45);
        rocket = Art(squad, "Rocket", menuRocket, Color.white, 0, 0, 68, 98, 135);
        for (int i = 0; i < 8; i++) {
            float angle = i * 45;
            Vector2 p = Quaternion.Euler(0, 0, angle) * Vector3.right * 47f;
            Art(squad, "Impact", null, i % 2 == 0 ? Yellow : Cream, 103 + p.x, 112 + p.y, 30, 7, angle);
        }
    }

    private void AnimateArena() {
        float t = Time.unscaledTime;
        squad.anchoredPosition = new Vector2(0, 7 * Mathf.Sin(t * 1.6f));
        float travel = Mathf.Repeat(t * 1.6f, 1f);
        shot.anchoredPosition = new Vector2(3, 12) + Vector2.one * (travel * 91);
        rocket.anchoredPosition = new Vector2(-55, 184) - Vector2.one * (Mathf.Repeat(t * 0.55f, 1f) * 165);
    }

    // ------------------------------------------------------------------
    // Home
    // ------------------------------------------------------------------
    private void BuildHomePanel() {
        const float cw = 653f;
        var panel = CreatePanel(Screen.Home, "HomePanel", 768f, 768f, cw, cw);

        CreateHeading(panel, panel.root, "Blast <color=#FF7175>n Dash</color>", 120f, 92f);

        // Primary Play button
        var play = CreateButton(panel.root, "PlayButton", "Play", true, cw, 111f, spriteIconPlay, 42f, 32f, StartGame);
        playButton = play.button;
        AddWidthItem(panel, play.root, cw);

        // Secondary actions
        CreateActionsRow(panel, panel.root, cw);

        CreateMasterSlider(panel);

        var record = CreateRect("Record", panel.root);
        SetPreferredHeight(record, 48f);
        AddWidthItem(panel, record, cw);
        var trophy = CreateImage(record, "Trophy", spriteIconTrophy, Muted);
        SetCentered(trophy.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(28, 28));
        var label = CreateText(record, "Label", "Best score", bodyFont, 28f, Muted, TextAlignmentOptions.Left);
        Stretch(label.rectTransform, 42f);
        homeBestText = CreateText(record, "Score", PlayerPrefs.GetInt(BestKey, 0).ToString(), bodyFont, 32f, Cream, TextAlignmentOptions.Right, FontStyles.Bold);
        Stretch(homeBestText.rectTransform);
    }

    private void CreateMasterSlider(PanelInfo panel) {
        CreateSliderRow(panel, panel.root, "Master volume", 0f, 100f, masterPercent, out var slider, out var label);
        masterControls.Add((slider, label));
        slider.onValueChanged.AddListener(OnMasterChanged);
    }

    private void CreateActionsRow(PanelInfo panel, Transform parent, float width) {
        var row = CreateRect("Actions", parent);
        row.sizeDelta = new Vector2(width, 93f);
        SetPreferredHeight(row, 93f);
        AddWidthItem(panel, row, width);
        var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 19f;
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var settings = CreateButton(row, "SettingsButton", "Settings", false, 300f, 84f, spriteIconGear, 30f, 31f,
            () => OpenSubpage(Screen.Settings));
        settings.root.GetComponent<LayoutElement>().flexibleWidth = 1f;

        var controls = CreateButton(row, "ControlsButton", "Controls", false, 300f, 84f, spriteIconControls, 30f, 33f,
            () => OpenSubpage(Screen.Controls));
        controls.root.GetComponent<LayoutElement>().flexibleWidth = 1f;
    }

    // ------------------------------------------------------------------
    // Settings
    // ------------------------------------------------------------------
    private void BuildSettingsPanel() {
        const float cw = 653f;
        var panel = CreatePanel(Screen.Settings, "SettingsPanel", 653f, 730f, cw, 730f);
        CreateHeading(panel, panel.root, "Settings", 96f, 74f);

        var options = CreateRect("Options", panel.root);
        options.sizeDelta = new Vector2(cw, 608f);
        SetPreferredHeight(options, 608f);
        AddWidthItem(panel, options, cw);
        var layout = options.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.spacing = 30f;
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.childControlWidth = false;
        layout.childForceExpandWidth = false;
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;

        CreateSliderRow(panel, options.transform, "Music", 0f, 100f, musicPercent, out musicSlider, out musicValueText);
        musicSlider.onValueChanged.AddListener(OnMusicChanged);

        CreateSliderRow(panel, options.transform, "Sound effects", 0f, 100f, effectsPercent, out effectsSlider, out effectsValueText);
        effectsSlider.onValueChanged.AddListener(OnEffectsChanged);

        float scale = graphics != null ? graphics.RenderScalePercent : GameGraphics.DefaultRenderScalePercent;
        CreateSliderRow(panel, options.transform, "Render scale", GameGraphics.MinRenderScalePercent,
            GameGraphics.MaxRenderScalePercent, Mathf.Round(scale), out renderScaleSlider, out renderValueText);
        renderScaleSlider.onValueChanged.AddListener(OnRenderScaleChanged);

        CreateToggleRow(panel, options.transform, "Mute all", muted, out muteToggle, out _);
        BindToggle(muteToggle, SetMuted);

        CreateToggleRow(panel, options.transform, "Camera shake", shakeEnabled, out shakeToggle, out _);
        BindToggle(shakeToggle, OnShakeChanged);

        bool bloom = graphics != null ? graphics.BloomEnabled : GameGraphics.DefaultBloom;
        CreateToggleRow(panel, options.transform, "Bloom", bloom, out bloomToggle, out _);
        BindToggle(bloomToggle, OnBloomChanged);

        bool vignette = graphics != null ? graphics.VignetteEnabled : GameGraphics.DefaultVignette;
        CreateToggleRow(panel, options.transform, "Vignette", vignette, out vignetteToggle, out _);
        BindToggle(vignetteToggle, OnVignetteChanged);

        var back = CreateButton(panel.root, "BackButton", "Back", false, cw, 84f, spriteIconBack, 30f, 31f, Back);
        settingsBackButton = back.button;
        AddWidthItem(panel, back.root, cw);
    }

    // ------------------------------------------------------------------
    // Controls
    // ------------------------------------------------------------------
    private void BuildControlsPanel() {
        const float cw = 653f;
        var panel = CreatePanel(Screen.Controls, "ControlsPanel", 653f, 730f, cw, 730f);
        CreateHeading(panel, panel.root, "Controls", 96f, 74f);

        var list = CreateRect("ControlList", panel.root);
        list.sizeDelta = new Vector2(cw, 397f);
        SetPreferredHeight(list, 397f);
        AddWidthItem(panel, list, cw);
        var listLayout = list.gameObject.AddComponent<VerticalLayoutGroup>();
        listLayout.childAlignment = TextAnchor.UpperCenter;
        listLayout.spacing = 16f;
        listLayout.padding = new RectOffset(0, 0, 0, 0);
        listLayout.childControlWidth = false;
        listLayout.childForceExpandWidth = false;
        listLayout.childControlHeight = true;
        listLayout.childForceExpandHeight = false;

        string[,] rows = {
            { "Move", "WASD / Arrows" },
            { "Aim and fire", "Hold left click" },
            { "Dash", "Right click / Space" },
            { "Slash / block shots", "F" },
            { "Pistol / shotgun", "1 / 2" },
            { "Reload", "R" },
            { "Pause", "Esc / P" }
        };

        for (int i = 0; i < rows.GetLength(0); i++) {
            var row = CreateRect("ControlRow" + i, list.transform);
            row.sizeDelta = new Vector2(cw, 43f);
            SetPreferredHeight(row, 43f);
            AddWidthItem(panel, row, cw);

            var label = CreateText(row, "Action", rows[i, 0], bodyFont, 26f, Cream, TextAlignmentOptions.Left, FontStyles.Bold);
            Stretch(label.rectTransform, 0f, 3f, 0f, 0f);

            var value = CreateText(row, "Binding", rows[i, 1], bodyFont, 26f, Cyan, TextAlignmentOptions.Right, FontStyles.Bold);
            Stretch(value.rectTransform, 0f, 3f, 0f, 0f);

            var line = CreateImage(row, "Rule", null, RowLine, false);
            line.rectTransform.anchorMin = new Vector2(0f, 0f);
            line.rectTransform.anchorMax = new Vector2(1f, 0f);
            line.rectTransform.pivot = new Vector2(0.5f, 0f);
            line.rectTransform.sizeDelta = new Vector2(0f, 2f);
            line.rectTransform.anchoredPosition = Vector2.zero;
        }

        var tip = CreateText(panel.root, "Tip",
            "Kills recharge your dash. Every fifth kill grants six seconds of rapid fire with unlimited ammo.",
            bodyFont, 26f, TipSoft, TextAlignmentOptions.Center, FontStyles.Normal, false);
        tip.textWrappingMode = TextWrappingModes.Normal;
        tip.lineSpacing = 8f;
        tip.rectTransform.sizeDelta = new Vector2(cw, 104f);
        SetPreferredHeight(tip.rectTransform, 104f);
        AddWidthItem(panel, tip.rectTransform, cw);

        var back = CreateButton(panel.root, "BackButton", "Back", false, cw, 84f, spriteIconBack, 30f, 31f, Back);
        controlsBackButton = back.button;
        AddWidthItem(panel, back.root, cw);
    }

    // ------------------------------------------------------------------
    // Paused
    // ------------------------------------------------------------------
    private void BuildPausedPanel() {
        const float cw = 730f;
        var panel = CreatePanel(Screen.Paused, "PausedPanel", cw, cw, cw, cw);
        CreateHeading(panel, panel.root, "Paused", 96f, 74f);

        var resume = CreateButton(panel.root, "ResumeButton", "Resume", true, cw, 111f, spriteIconPlay, 42f, 32f, Resume);
        resumeButton = resume.button;
        AddWidthItem(panel, resume.root, cw);

        CreateActionsRow(panel, panel.root, cw);

        CreateMasterSlider(panel);

        var link = CreateLinkButton(panel.root, "MainMenuLink", "Main menu", cw, 52f, GoHome);
        AddWidthItem(panel, (RectTransform)link.transform, cw);
    }

    // ------------------------------------------------------------------
    // Game over
    // ------------------------------------------------------------------
    private void BuildGameOverPanel() {
        const float cw = 730f;
        var panel = CreatePanel(Screen.GameOver, "GameOverPanel", cw, cw, cw, cw);
        CreateHeading(panel, panel.root, "Game over", 96f, 70f);

        var stats = CreateRect("Stats", panel.root);
        stats.sizeDelta = new Vector2(cw, 134f);
        SetPreferredHeight(stats, 134f);
        AddWidthItem(panel, stats, cw);
        var statsLayout = stats.gameObject.AddComponent<HorizontalLayoutGroup>();
        statsLayout.childAlignment = TextAnchor.MiddleCenter;
        statsLayout.spacing = 18f;
        statsLayout.padding = new RectOffset(0, 0, 0, 0);
        statsLayout.childControlWidth = true;
        statsLayout.childControlHeight = true;
        statsLayout.childForceExpandWidth = true;
        statsLayout.childForceExpandHeight = false;

        overWaveText = CreateStatCard(stats.transform, "Wave");
        overScoreText = CreateStatCard(stats.transform, "Score");
        overBestText = CreateStatCard(stats.transform, "Best");

        var retry = CreateButton(panel.root, "RetryButton", "Play again", true, cw, 111f, spriteIconPlay, 42f, 32f, PlayAgain);
        overRetryButton = retry.button;
        AddWidthItem(panel, retry.root, cw);

        var home = CreateButton(panel.root, "HomeButton", "Main menu", false, cw, 84f, null, 30f, 0f, GoHome);
        AddWidthItem(panel, home.root, cw);

        var tip = CreateText(panel.root, "RestartTip", "Press R or Enter to restart", bodyFont, 25f, TipSoft,
            TextAlignmentOptions.Center, FontStyles.Normal, false);
        tip.rectTransform.sizeDelta = new Vector2(cw, 36f);
        SetPreferredHeight(tip.rectTransform, 36f);
        AddWidthItem(panel, tip.rectTransform, cw);
    }

    private TextMeshProUGUI CreateStatCard(Transform parent, string label) {
        var card = CreateRect("Stat" + label, parent);
        card.sizeDelta = new Vector2(231f, 134f);
        var le = card.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = 0f;
        le.minWidth = 0f;
        le.flexibleWidth = 1f;
        le.preferredHeight = 134f;
        le.minHeight = 134f;

        var bg = card.gameObject.AddComponent<Image>();
        bg.sprite = spriteRound;
        bg.type = Image.Type.Sliced;
        bg.color = SliderTrack;
        bg.raycastTarget = false;

        var labelText = CreateText(card, "Label", label, bodyFont, 21f, StatLabel, TextAlignmentOptions.Center, FontStyles.Bold);
        labelText.characterSpacing = 0f;
        labelText.rectTransform.anchorMin = new Vector2(0f, 1f);
        labelText.rectTransform.anchorMax = new Vector2(1f, 1f);
        labelText.rectTransform.pivot = new Vector2(0.5f, 1f);
        labelText.rectTransform.offsetMin = new Vector2(10f, -42f);
        labelText.rectTransform.offsetMax = new Vector2(-10f, -14f);

        var value = CreateText(card, "Value", "0", bodyFont, 54f, Cyan, TextAlignmentOptions.Center,
            FontStyles.Normal, true);
        value.rectTransform.anchorMin = new Vector2(0f, 0f);
        value.rectTransform.anchorMax = new Vector2(1f, 0f);
        value.rectTransform.pivot = new Vector2(0.5f, 0f);
        value.rectTransform.offsetMin = new Vector2(12f, 16f);
        value.rectTransform.offsetMax = new Vector2(-12f, 86f);
        return value;
    }

    // ------------------------------------------------------------------
    // Utilities and in-game pause button
    // ------------------------------------------------------------------
    private void BuildUtilities() {
        var utilities = CreateRect("Utilities", overlayRoot);
        utilities.anchorMin = utilities.anchorMax = new Vector2(1f, 1f);
        utilities.pivot = new Vector2(1f, 1f);
        utilities.anchoredPosition = new Vector2(-38f, -34f);
        utilities.sizeDelta = new Vector2(160f, 78f);
        var layout = utilities.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperRight;
        layout.spacing = 14f;
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        var sound = CreateSquareButton(utilities, "SoundButton", 73f, 5f, spriteIconSound, 38f, () => SetMuted(!muted));
        soundUtilityImage = sound.icon;

        CreateSquareButton(utilities, "FullscreenButton", 73f, 5f, spriteIconFullscreen, 36f, ToggleFullscreen);
    }

    private void BuildPauseButton() {
        var canvasRect = (RectTransform)menuCanvas.transform;
        var pause = CreateSquareButton(canvasRect, "PauseButton", 58f, 5f, spriteIconPause, 26f, Pause);
        pauseButtonRoot = pause.root;
        pauseButtonRoot.anchorMin = pauseButtonRoot.anchorMax = new Vector2(1f, 1f);
        pauseButtonRoot.pivot = new Vector2(1f, 1f);
        pauseButtonRoot.anchoredPosition = new Vector2(-508.8f, -21.1f);
        pauseButtonRoot.sizeDelta = new Vector2(58f, 63f);
        pauseButtonRoot.gameObject.SetActive(false);
    }
}
