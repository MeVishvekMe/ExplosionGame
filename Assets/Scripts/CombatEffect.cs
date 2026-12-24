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

    private void Awake() {
        baseScale = transform.localScale;
        if (kind == Kind.Tracer) return;
        sprites = GetComponentsInChildren<SpriteRenderer>(true);
        colors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++) colors[i] = sprites[i].color;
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
        Follow();
    }

    public void ReleaseDash() {
        if (pilot) Follow();
        pilot = null;
    }

    private void Follow() {
        transform.position = pilot.position - transform.up * engineOffset;
        float length = Mathf.Clamp(Vector3.Dot(pilot.position - origin, transform.up), 0, maxLength);
        transform.localScale = Vector3.Scale(baseScale, new Vector3(1, length, 1));
    }

    private void LateUpdate() {
        if (glowing != GameGraphics.GlowEnabled) ApplyGlow();
        if (kind == Kind.Tracer) return;
        if (pilot) Follow();
        else age += Time.deltaTime;
        float t = age / lifetime;
        if (t >= 1) { gameObject.SetActive(false); return; }
        float alpha = opacity.Evaluate(t);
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
