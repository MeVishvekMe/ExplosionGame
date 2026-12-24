using UnityEngine;

// Child transforms describe the authored full-size pose.
public sealed class CombatEffect : MonoBehaviour {
    public enum Kind { Tracer, Dash, Burst }
    public Kind kind;
    [Min(.01f)] public float lifetime = .42f;
    public AnimationCurve opacity = AnimationCurve.Linear(0, 1, 1, 0);
    public AnimationCurve expansion = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public SpriteRenderer[] halos;
    [Header("Dash")]
    [Min(.1f)] public float maxLength = 10;
    public float engineOffset = 1.35f;
    public Sprite dashSpark;
    [Header("Burst")]
    public Transform flash, shockwave;
    public Transform[] fragments;
    public float spin = 210;
    [Range(.05f, 1)] public float flashFraction = .4f;

    private SpriteRenderer[] sprites;
    private Color[] colors;
    private Vector3[] offsets;
    private Quaternion[] rotations;
    private Vector3 flashScale, waveScale, baseScale;
    private float age;
    private bool glowing;
    private Transform pilot;
    private Vector3 origin;
    private Transform sparkRoot;
    private SpriteRenderer[] sparks;
    private float dashLength;

    private void Awake() {
        baseScale = transform.localScale;
        if (kind == Kind.Tracer) return;
        sprites = GetComponentsInChildren<SpriteRenderer>(true);
        colors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++) colors[i] = sprites[i].color;
        if (kind == Kind.Dash && dashSpark) CreateDashSparks();
        if (kind != Kind.Burst) return;
        flashScale = flash.localScale;
        waveScale = shockwave.localScale;
        offsets = new Vector3[fragments.Length];
        rotations = new Quaternion[fragments.Length];
        for (int i = 0; i < fragments.Length; i++) {
            offsets[i] = fragments[i].localPosition;
            rotations[i] = fragments[i].localRotation;
        }
    }

    private void OnEnable() {
        age = 0;
        ApplyGlow();
    }

    private void ApplyGlow() {
        glowing = GameGraphics.GlowEnabled;
        foreach (var halo in halos) halo.enabled = glowing;
    }

    public void StartDash(Transform target, Vector2 direction) {
        pilot = target;
        origin = target.position;
        transform.up = direction;
        gameObject.SetActive(true);
        age = 0;
        if (sparkRoot) sparkRoot.gameObject.SetActive(false);
        Follow();
    }

    public void ReleaseDash() {
        if (pilot) Follow();
        pilot = null;
    }

    private void Follow() {
        transform.position = pilot.position - transform.up * engineOffset;
        dashLength = Mathf.Clamp(Vector3.Dot(pilot.position - origin, transform.up), 0, maxLength);
        transform.localScale = Vector3.Scale(baseScale, new Vector3(1, dashLength, 1));
    }

    private void CreateDashSparks() {
        sparkRoot = new GameObject("Dash sparks").transform;
        sparkRoot.SetParent(transform, false);
        sparks = new SpriteRenderer[12];
        for (int i = 0; i < sparks.Length; i++) {
            var spark = sparks[i] = new GameObject("Spark").AddComponent<SpriteRenderer>();
            spark.transform.SetParent(sparkRoot, false);
            spark.sprite = dashSpark;
            spark.sharedMaterial = sprites[0].sharedMaterial;
            spark.sortingLayerID = sprites[0].sortingLayerID;
            spark.sortingOrder = 4;
        }
    }

    private void UpdateDashSparks(float release, float alpha) {
        sparkRoot.gameObject.SetActive(dashLength > 0.01f);
        if (dashLength <= 0.01f) return;
        // Cancel jet stretching so sparks keep their size and stay where they were emitted.
        sparkRoot.localScale = new Vector3(1, 1 / dashLength, 1);
        for (int i = 0; i < sparks.Length; i++) {
            var spark = sparks[i];
            float behind = dashLength - maxLength * (i + 0.5f) / sparks.Length;
            spark.enabled = behind >= 0;
            if (!spark.enabled) continue;
            float side = i % 2 == 0 ? -1 : 1;
            float drift = behind / maxLength + release * 0.55f;
            float spread = 0.65f + drift * (0.8f + 0.26f * (i % 5));
            spark.transform.localPosition = new Vector3(side * spread, -behind - release * 0.8f, 0);
            spark.transform.localRotation = Quaternion.Euler(0, 0, side * (12 + 24 * drift));
            float size = (0.16f + 0.04f * (i % 3)) * (1 - release * 0.5f);
            spark.transform.localScale = new Vector3(size, size * 2.2f, 1);
            spark.color = new Color(0.45f + 0.15f * (i % 4), 0.97f, 1, alpha * (1 - 0.45f * drift));
        }
    }

    private void LateUpdate() {
        if (glowing != GameGraphics.GlowEnabled) ApplyGlow();
        if (kind == Kind.Tracer) return;
        if (pilot) Follow();
        else age += Time.deltaTime;
        float t = age / lifetime;
        if (t >= 1) { gameObject.SetActive(false); return; }
        float alpha = opacity.Evaluate(t);
        if (sparkRoot) UpdateDashSparks(t, alpha);
        for (int i = 0; i < sprites.Length; i++) {
            Color c = colors[i];
            c.a *= alpha;
            sprites[i].color = c;
        }
        if (kind != Kind.Burst) return;
        float distance = expansion.Evaluate(t);
        flash.localScale = flashScale * Mathf.Clamp01(1 - t / flashFraction);
        shockwave.localScale = waveScale * distance;
        for (int i = 0; i < fragments.Length; i++) {
            fragments[i].localPosition = offsets[i] * distance;
            fragments[i].localRotation = rotations[i] * Quaternion.Euler(0, 0, spin * t * (i % 2 == 0 ? 1 : -1));
        }
    }
}
