using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// All-in-Unity menu system: home, settings, controls, pause and game-over screens.
/// Uses the scene Home Canvas, builds secondary menus at runtime and persists
/// settings through PlayerPrefs (IndexedDB on WebGL).
/// </summary>
[DisallowMultipleComponent]
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class GameMenu : MonoBehaviour {
    public static GameMenu Instance { get; private set; }

    private enum Screen { Home, Settings, Controls, Paused, GameOver, Draft, Playing }

    // ---- Visual tokens (arcade palette shared with the HUD) ----
    private static readonly Color Ink = Hex("#020921");
    private static readonly Color Night = Hex("#020719");
    private static readonly Color Yellow = Hex("#FFCF40");
    private static readonly Color Cyan = Hex("#60E6EF");
    private static readonly Color Cream = Hex("#FFFAF0");
    private static readonly Color Muted = Hex("#B0C7E7");
    private static readonly Color TipSoft = Hex("#CCDCF8");
    private static readonly Color StatLabel = Hex("#AEC8E4");
    private static readonly Color LinkColor = Hex("#C0D2F1");
    private static readonly Color PrimaryText = Hex("#10142B");
    private static readonly Color ToggleOff = Hex("#263953");
    private static readonly Color ToggleOn = Hex("#069DAD");
    private static readonly Color SliderTrack = Hex("#203352");
    private static readonly Color RowLine = new Color(146f / 255f, 187f / 255f, 250f / 255f, 0.23f);
    private static readonly Color CompactBackdrop = new Color(2f / 255f, 7f / 255f, 27f / 255f, 0.985f);

    private const float OffKnobX = 19.5f;
    private const float OnKnobX = 52.5f;
    private const float PanelCenterNormal = 485f;
    private const float ReferenceWidth = 1920f;
    private const float ReferenceHeight = 1080f;

    // ---- Persistence ----
    private const string MasterKey = "ExplosionGame.Audio.Master";
    private const string MusicKey = "ExplosionGame.Audio.Music";
    private const string EffectsKey = "ExplosionGame.Audio.Effects";
    private const string MutedKey = "ExplosionGame.Audio.Muted";
    private const string ShakeKey = "ExplosionGame.Camera.Shake";
    private const string BestKey = PlayerMechanics.BestKey;

    // ---- Serialized assets (assigned in the editor) ----
    [Header("Fonts & art")]
    public TMP_FontAsset bodyFont;
    public HomeCarousel home;
    public Sprite spriteRound;
    public Sprite spriteCircle;
    public Sprite spriteIconPlay;
    public Sprite spriteIconPause;
    public Sprite spriteIconBack;
    public Sprite spriteIconFullscreen;
    public Sprite spriteIconSound;
    public Sprite spriteIconMute;
    public Sprite spriteIconGear;
    public Sprite spriteIconControls;
    public Sprite spriteIconTrophy;
    public AudioClip musicClip;

    // ---- Runtime state ----
    private static AudioSource persistentMusic;

    private PlayerMechanics player;
    private GameGraphics graphics;
    private Screen screen = Screen.Home;
    private Screen parent = Screen.Home;
    private bool loading;
    private bool built;
    private bool syncing;

    private float masterPercent = 50f;
    private float MasterGain => muted ? 0f : masterPercent / 100f;
    private readonly List<(Slider slider, TextMeshProUGUI label)> masterControls = new();
    private float musicPercent = 25f;
    private float effectsPercent = 75f;
    private bool muted;
    private bool shakeEnabled = true;

    // ---- UI references (created in GameMenu.Ui.cs) ----
    private Canvas menuCanvas;
    private RectTransform overlayRoot;
    private Image backdropImage;
    private Image soundUtilityImage;

    private readonly Dictionary<Screen, PanelInfo> panels = new Dictionary<Screen, PanelInfo>();
    private readonly List<ToggleVisual> toggleVisuals = new List<ToggleVisual>();

    private Button resumeButton;
    private Button overRetryButton;
    private Button settingsBackButton;
    private Button controlsBackButton;

    private TextMeshProUGUI overWaveText;
    private TextMeshProUGUI overScoreText;
    private TextMeshProUGUI overBestText;

    private Slider musicSlider;
    private Slider effectsSlider;
    private Slider renderScaleSlider;
    private TextMeshProUGUI musicValueText;
    private TextMeshProUGUI effectsValueText;
    private TextMeshProUGUI renderValueText;

    private Toggle muteToggle;
    private Toggle shakeToggle;
    private Toggle bloomToggle;
    private Toggle vignetteToggle;

    private sealed class PanelInfo {
        public RectTransform root;
        public float normalPanelWidth;
        public float compactPanelWidth;
        public float normalContentWidth;
        public float compactContentWidth;
        public readonly List<RectTransform> widthItems = new List<RectTransform>();
    }

    private sealed class ToggleVisual {
        public Toggle toggle;
        public Image track;
        public RectTransform knob;
    }



    // ------------------------------------------------------------------
    // Lifecycle
    // ------------------------------------------------------------------
    private void Awake() {
        Instance = this;
        LoadPrefs();
        player = GetComponent<PlayerMechanics>();
        if (player == null) player = FindAnyObjectByType<PlayerMechanics>();
        // Freeze the arena behind the home screen until Play is pressed.
        Time.timeScale = 0f;
        EnsurePersistentMusic();
    }

    private void Start() {
        graphics = player != null ? player.GetComponent<GameGraphics>() : null;
        BuildUi();
        home.play.onClick.AddListener(StartGame);
        home.settings.onClick.AddListener(() => OpenSubpage(Screen.Settings));
        home.help.onClick.AddListener(() => OpenSubpage(Screen.Controls));
        home.sound.onClick.AddListener(() => SetMuted(!muted));
        home.fullscreen.onClick.AddListener(ToggleFullscreen);
        SyncUiFromSavedState();
        ApplyAllSettings();
        if (player != null) player.SetPaused(1);
        ShowScreen(Screen.Home);
    }

    private void OnDestroy() {
        if (Instance == this) Instance = null;
    }

    private void OnApplicationFocus(bool hasFocus) {
        if (!hasFocus && (screen == Screen.Playing || screen == Screen.Draft) && !loading) Pause();
    }

    private void OnApplicationPause(bool paused) {
        if (paused && (screen == Screen.Playing || screen == Screen.Draft) && !loading) Pause();
    }

    private void Update() {
        AnimateToggles();
        if (loading || !built) return;

        bool esc = GameInput.Pressed(Key.Escape);
        bool pKey = GameInput.Pressed(Key.P);
        if (screen == Screen.Draft) {
            if (esc || pKey) Pause();
            else UpdateDraft();
        } else if (screen == Screen.Playing) {
            if (esc || pKey) Pause();
        } else if (screen == Screen.Paused) {
            if (esc || pKey) Resume();
        } else if (screen == Screen.Settings || screen == Screen.Controls) {
            if (esc) Back();
        } else if (screen == Screen.GameOver) {
            if (GameInput.Pressed(Key.R)) GoHome();
        }
    }

    // ------------------------------------------------------------------
    // Preferences
    // ------------------------------------------------------------------
    private void LoadPrefs() {
        masterPercent = Mathf.Clamp(PlayerPrefs.GetFloat(MasterKey, 50f), 0f, 100f);
        musicPercent = Mathf.Clamp(PlayerPrefs.GetFloat(MusicKey, 25f), 0f, 100f);
        effectsPercent = Mathf.Clamp(PlayerPrefs.GetFloat(EffectsKey, 75f), 0f, 100f);
        muted = PlayerPrefs.GetInt(MutedKey, 0) != 0;
        shakeEnabled = PlayerPrefs.GetInt(ShakeKey, 1) != 0;
    }

    private void SaveAudioPrefs() {
        PlayerPrefs.SetFloat(MasterKey, masterPercent);
        PlayerPrefs.SetFloat(MusicKey, musicPercent);
        PlayerPrefs.SetFloat(EffectsKey, effectsPercent);
        PlayerPrefs.SetInt(MutedKey, muted ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void SaveShakePref() {
        PlayerPrefs.SetInt(ShakeKey, shakeEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void SyncUiFromSavedState() {
        syncing = true;
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(musicPercent);
        if (effectsSlider != null) effectsSlider.SetValueWithoutNotify(effectsPercent);
        if (muteToggle != null) muteToggle.SetIsOnWithoutNotify(muted);
        if (shakeToggle != null) shakeToggle.SetIsOnWithoutNotify(shakeEnabled);

        float scale = graphics != null ? graphics.RenderScalePercent : GameGraphics.DefaultRenderScalePercent;
        bool bloom = graphics != null ? graphics.BloomEnabled : GameGraphics.DefaultBloom;
        bool vignette = graphics != null ? graphics.VignetteEnabled : GameGraphics.DefaultVignette;
        if (renderScaleSlider != null) {
            renderScaleSlider.minValue = GameGraphics.MinRenderScalePercent;
            renderScaleSlider.maxValue = GameGraphics.MaxRenderScalePercent;
            renderScaleSlider.SetValueWithoutNotify(Mathf.Round(scale));
        }
        if (bloomToggle != null) bloomToggle.SetIsOnWithoutNotify(bloom);
        if (vignetteToggle != null) vignetteToggle.SetIsOnWithoutNotify(vignette);
        syncing = false;

        UpdateSliderLabels();
        SnapToggleVisuals();
        UpdateSoundIcon();
    }

    private void UpdateSliderLabels() {
        if (musicValueText != null) musicValueText.text = Mathf.RoundToInt(musicPercent) + "%";
        if (effectsValueText != null) effectsValueText.text = Mathf.RoundToInt(effectsPercent) + "%";
        float scale = renderScaleSlider != null ? renderScaleSlider.value : (graphics != null ? graphics.RenderScalePercent : GameGraphics.DefaultRenderScalePercent);
        if (renderValueText != null) renderValueText.text = Mathf.RoundToInt(scale) + "%";
    }

    private void ApplyAllSettings() {
        if (player != null) {
            player.SetEffects(MasterGain * effectsPercent / 100f);
            player.SetShake(shakeEnabled ? 1 : 0);
        } else {
            CameraManager.ShakeEnabled = shakeEnabled;
        }
        if (graphics != null) {
            graphics.EnsureInitialized();
            graphics.SetRenderScalePercent(Mathf.Round(graphics.RenderScalePercent));
            graphics.SetBloom(graphics.BloomEnabled ? 1 : 0);
            graphics.SetVignette(graphics.VignetteEnabled ? 1 : 0);
        }
        ApplyMusicVolume();
        UpdateSoundIcon();
    }

    private void ApplyMusicVolume() {
        if (persistentMusic == null) return;
        persistentMusic.ignoreListenerPause = true;
        persistentMusic.ignoreListenerVolume = true;
        persistentMusic.volume = MasterGain * musicPercent / 100f;
        if (persistentMusic.clip != null && !persistentMusic.isPlaying) persistentMusic.Play();
    }

    private void UpdateSoundIcon() {
        home.soundIcon.sprite = muted ? home.volumeOff : home.volumeOn;
        if (soundUtilityImage == null) return;
        soundUtilityImage.sprite = muted ? spriteIconMute : spriteIconSound;
    }

    // ------------------------------------------------------------------
    // Persistent music (keeps playing across scene reloads and pause)
    // ------------------------------------------------------------------
    private void EnsurePersistentMusic() {
        AudioClip fallbackClip = musicClip;
        if (player != null) {
            foreach (var src in player.GetComponents<AudioSource>()) {
                if (src == null || !src.loop) continue;
                if (fallbackClip == null) fallbackClip = src.clip;
                src.Stop();
                src.enabled = false;
            }
        }
        if (persistentMusic == null) {
            var go = new GameObject("Menu Music");
            DontDestroyOnLoad(go);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = true;
            src.spatialBlend = 0f;
            src.ignoreListenerPause = true;
            src.ignoreListenerVolume = true;
            src.priority = 0;
            src.clip = fallbackClip != null ? fallbackClip : musicClip;
            src.volume = MasterGain * musicPercent / 100f;
            if (src.clip != null) src.Play();
            persistentMusic = src;
        } else {
            if (persistentMusic.clip == null) persistentMusic.clip = fallbackClip != null ? fallbackClip : musicClip;
            persistentMusic.ignoreListenerPause = true;
            persistentMusic.ignoreListenerVolume = true;
            persistentMusic.volume = MasterGain * musicPercent / 100f;
            if (persistentMusic.clip != null && !persistentMusic.isPlaying) persistentMusic.Play();
        }
    }

    // ------------------------------------------------------------------
    // Setting callbacks (wired to UI in GameMenu.Ui.cs)
    // ------------------------------------------------------------------
    private void OnMasterChanged(float value) {
        masterPercent = Mathf.Clamp(value, 0f, 100f);
        foreach (var control in masterControls) {
            control.slider.SetValueWithoutNotify(masterPercent);
            control.label.text = Mathf.RoundToInt(masterPercent) + "%";
        }
        ApplyMusicVolume();
        if (player != null) player.SetEffects(MasterGain * effectsPercent / 100f);
        SaveAudioPrefs();
    }

    private void OnMusicChanged(float value) {
        if (syncing) return;
        musicPercent = Mathf.Clamp(value, 0f, 100f);
        UpdateSliderLabels();
        ApplyMusicVolume();
        SaveAudioPrefs();
    }

    private void OnEffectsChanged(float value) {
        if (syncing) return;
        effectsPercent = Mathf.Clamp(value, 0f, 100f);
        UpdateSliderLabels();
        if (player != null) player.SetEffects(MasterGain * effectsPercent / 100f);
        SaveAudioPrefs();
    }

    private void OnRenderScaleChanged(float value) {
        if (syncing) return;
        int rounded = Mathf.RoundToInt(Mathf.Clamp(value, GameGraphics.MinRenderScalePercent, GameGraphics.MaxRenderScalePercent));
        if (player != null) player.SetRenderScalePercent(rounded);
        else if (graphics != null) graphics.SetRenderScalePercent(rounded);
        if (renderValueText != null) renderValueText.text = rounded + "%";
    }

    private void SetMuted(bool value) {
        muted = value;
        if (muteToggle != null && muteToggle.isOn != muted) {
            syncing = true;
            muteToggle.SetIsOnWithoutNotify(muted);
            syncing = false;
        }
        UpdateSoundIcon();
        if (player != null) player.SetEffects(MasterGain * effectsPercent / 100f);
        ApplyMusicVolume();
        SaveAudioPrefs();
    }

    private void OnShakeChanged(bool value) {
        if (syncing) return;
        shakeEnabled = value;
        if (player != null) player.SetShake(shakeEnabled ? 1 : 0);
        else CameraManager.ShakeEnabled = shakeEnabled;
        SaveShakePref();
    }

    private void OnBloomChanged(bool value) {
        if (syncing) return;
        if (player != null) player.SetBloom(value ? 1 : 0);
        else if (graphics != null) graphics.SetBloom(value ? 1 : 0);
    }

    private void OnVignetteChanged(bool value) {
        if (syncing) return;
        if (player != null) player.SetVignette(value ? 1 : 0);
        else if (graphics != null) graphics.SetVignette(value ? 1 : 0);
    }

    // ------------------------------------------------------------------
    // Screen flow
    // ------------------------------------------------------------------
    private void StartGame() {
        if (loading || screen != Screen.Home) return;
        player.EquipDrone(Drone.All[home.Index], home.Hull);
        AudioListener.pause = false;
        if (player != null) player.SetPaused(0);
        ApplyMusicVolume();
        ShowScreen(Screen.Playing);
    }

    private void Pause() {
        if (loading || (screen != Screen.Playing && screen != Screen.Draft)) return;
        pausedDraft = screen == Screen.Draft;
        if (player != null) player.SetPaused(1);
        ShowScreen(Screen.Paused);
    }

    private void Resume() {
        if (loading || screen != Screen.Paused) return;
        if (pausedDraft) {
            draftArmed = false;
            ShowScreen(Screen.Draft);
            return;
        }
        AudioListener.pause = false;
        if (player != null) player.SetPaused(0);
        ApplyMusicVolume();
        ShowScreen(Screen.Playing);
    }

    private void OpenSubpage(Screen target) {
        if (loading) return;
        parent = screen;
        ShowScreen(target);
    }

    private void Back() {
        if (loading) return;
        if (screen == Screen.Settings || screen == Screen.Controls) ShowScreen(parent);
    }

    private void GoHome() {
        if (loading) return;
        loading = true;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    /// <summary>Called by PlayerMechanics when the player's health reaches zero.</summary>
    public void ShowGameOver(int score, int wave, int best) {
        if (overWaveText != null) overWaveText.text = wave.ToString();
        if (overScoreText != null) overScoreText.text = score.ToString();
        if (overBestText != null) overBestText.text = best.ToString();
        if (loading) return;
        ShowScreen(Screen.GameOver);
    }

    private void ShowScreen(Screen next) {
        screen = next;
        if (draftRoot) draftRoot.gameObject.SetActive(next == Screen.Draft);
        bool playing = next == Screen.Playing;
        home.gameObject.SetActive(next == Screen.Home);
        if (overlayRoot != null) overlayRoot.gameObject.SetActive(!playing && next != Screen.Home);
        player.hud.gameObject.SetActive(playing);
        if (playing) {
            ClearSelection();
            return;
        }

        bool compact = next == Screen.Draft || next == Screen.Paused || next == Screen.GameOver ||
            ((next == Screen.Settings || next == Screen.Controls) && parent == Screen.Paused);
        backdropImage.color = next == Screen.Draft ? new Color(0.01f, 0.03f, 0.12f, 0.83f) : compact ? CompactBackdrop : Ink;


        foreach (var pair in panels) {
            bool active = pair.Key == next;
            pair.Value.root.gameObject.SetActive(active);
            if (active) ConfigurePanel(pair.Value, compact);
        }

        if (next == Screen.Home)
            home.best.text = PlayerPrefs.GetInt(BestKey, 0).ToString();

        SelectDefault(next);
    }

    private void ConfigurePanel(PanelInfo info, bool compact) {
        float panelWidth = compact ? info.compactPanelWidth : info.normalPanelWidth;
        float contentWidth = compact ? info.compactContentWidth : info.normalContentWidth;
        info.root.sizeDelta = new Vector2(panelWidth, ReferenceHeight);
        info.root.anchoredPosition = new Vector2(compact ? 0f : PanelCenterNormal - ReferenceWidth * 0.5f, 0f);
        foreach (var item in info.widthItems) {
            if (item == null) continue;
            var size = item.sizeDelta;
            size.x = contentWidth;
            item.sizeDelta = size;
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(info.root);
    }

    private void SelectDefault(Screen target) {
        Button button = null;
        switch (target) {
            case Screen.Home: button = home.play; break;
            case Screen.Paused: button = resumeButton; break;
            case Screen.GameOver: button = overRetryButton; break;
            case Screen.Settings: button = settingsBackButton; break;
            case Screen.Controls: button = controlsBackButton; break;
        }
        if (EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(button != null ? button.gameObject : null);
    }

    private void ClearSelection() {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    private void ToggleFullscreen() {
        UnityEngine.Screen.fullScreen = !UnityEngine.Screen.fullScreen;
    }

    private void AnimateToggles() {
        float dt = Time.unscaledDeltaTime;
        float k = 1f - Mathf.Exp(-22f * dt);
        float ck = 1f - Mathf.Exp(-16f * dt);
        for (int i = 0; i < toggleVisuals.Count; i++) {
            var v = toggleVisuals[i];
            if (v.toggle == null || v.track == null || v.knob == null) continue;
            bool on = v.toggle.isOn;
            var pos = v.knob.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, on ? OnKnobX : OffKnobX, k);
            pos.y = 0f;
            v.knob.anchoredPosition = pos;
            v.track.color = Color.Lerp(v.track.color, on ? ToggleOn : ToggleOff, ck);
        }
    }

    private void SnapToggleVisuals() {
        for (int i = 0; i < toggleVisuals.Count; i++) {
            var v = toggleVisuals[i];
            if (v.toggle == null || v.track == null || v.knob == null) continue;
            bool on = v.toggle.isOn;
            v.knob.anchoredPosition = new Vector2(on ? OnKnobX : OffKnobX, 0f);
            v.track.color = on ? ToggleOn : ToggleOff;
        }
    }

    private static Color Hex(string html) {
        ColorUtility.TryParseHtmlString(html, out var c);
        return c;
    }
}
