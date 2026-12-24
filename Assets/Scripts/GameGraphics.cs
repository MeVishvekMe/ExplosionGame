using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Applies and persists low-cost graphics options: URP render scale plus Bloom and Vignette toggles.
/// The Unity menu owns persistence through PlayerPrefs (IndexedDB on WebGL).
/// </summary>
[DisallowMultipleComponent]
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class GameGraphics : MonoBehaviour {
    public const float MinRenderScalePercent = 50f;
    public const float MaxRenderScalePercent = 100f;
    public const float DefaultRenderScalePercent = 100f;
    public const bool DefaultBloom = true;
    public const bool DefaultVignette = true;

    private const string RenderScaleKey = "ExplosionGame.Graphics.RenderScale";
    private const string BloomKey = "ExplosionGame.Graphics.Bloom";
    private const string VignetteKey = "ExplosionGame.Graphics.Vignette";

    private UniversalRenderPipelineAsset urpAsset;
    private Volume volume;
    private Bloom bloom;
    private Vignette vignette;
    private float renderScalePercent = DefaultRenderScalePercent;
    private bool bloomEnabled = DefaultBloom;
    private bool vignetteEnabled = DefaultVignette;
    private bool initialized;

    public float RenderScalePercent => renderScalePercent;
    public static bool GlowEnabled { get; private set; } = true;
    public bool BloomEnabled => bloomEnabled;
    public bool VignetteEnabled => vignetteEnabled;

    private void Awake() {
        EnsureInitialized();
        LoadSavedPreferences();
        ApplyAll();
    }

    public void EnsureInitialized() {
        if (initialized) return;
        initialized = true;

        urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urpAsset == null) urpAsset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
        if (urpAsset == null && GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset defaultAsset)
            urpAsset = defaultAsset;

        volume = FindAnyObjectByType<Volume>(FindObjectsInactive.Include);
        if (volume != null) {
            var runtimeProfile = volume.profile;
            if (runtimeProfile != null) {
                runtimeProfile.TryGet(out bloom);
                runtimeProfile.TryGet(out vignette);
            }
        }
    }

    public void LoadSavedPreferences() {
        renderScalePercent = Mathf.Clamp(
            PlayerPrefs.GetFloat(RenderScaleKey, DefaultRenderScalePercent),
            MinRenderScalePercent, MaxRenderScalePercent);
        bloomEnabled = PlayerPrefs.GetInt(BloomKey, DefaultBloom ? 1 : 0) != 0;
        vignetteEnabled = PlayerPrefs.GetInt(VignetteKey, DefaultVignette ? 1 : 0) != 0;
    }

    public void ApplyAll() {
        ApplyRenderScale();
        ApplyEffects();
    }

    public void SetRenderScalePercent(float percent) {
        EnsureInitialized();
        float clamped = Mathf.Clamp(percent, MinRenderScalePercent, MaxRenderScalePercent);
        if (Mathf.Approximately(renderScalePercent, clamped)) return;
        renderScalePercent = clamped;
        ApplyRenderScale();
        SavePreferences();
    }

    public void SetBloom(int enabledFlag) {
        EnsureInitialized();
        bool enabled = enabledFlag != 0;
        if (bloomEnabled == enabled) return;
        bloomEnabled = enabled;
        ApplyEffects();
        SavePreferences();
    }

    public void SetVignette(int enabledFlag) {
        EnsureInitialized();
        bool enabled = enabledFlag != 0;
        if (vignetteEnabled == enabled) return;
        vignetteEnabled = enabled;
        ApplyEffects();
        SavePreferences();
    }

    private void ApplyRenderScale() {
        if (urpAsset == null) return;
        urpAsset.renderScale = Mathf.Clamp(renderScalePercent / 100f, 0.5f, 1f);
    }

    private void OnApplicationQuit() {
        // Runtime edits to the URP asset can survive stopping Play Mode in the Editor.
        if (Application.isEditor && urpAsset != null) urpAsset.renderScale = 1f;
    }

    private void ApplyEffects() {
        GlowEnabled = bloomEnabled;
        if (bloom != null) bloom.active = bloomEnabled;
        if (vignette != null) vignette.active = vignetteEnabled;
    }

    private void SavePreferences() {
        PlayerPrefs.SetFloat(RenderScaleKey, renderScalePercent);
        PlayerPrefs.SetInt(BloomKey, bloomEnabled ? 1 : 0);
        PlayerPrefs.SetInt(VignetteKey, vignetteEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }
}
