using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public enum SlashStyle { FrostEdge, SolarCleaver, TwinFangs }

public partial class PlayerMechanics {
    [SerializeField] private SlashStyle slashStyle = SlashStyle.FrostEdge;
    private float slashCooldown = 0.67f;
    private Sequence slashSequence;
    private SlashTrail primaryTrail, secondTrail;

    private void StartSlash(Vector2 direction) {
        StopSlash();
        var style = slashStyle;
        bool heavy = style == SlashStyle.SolarCleaver;
        bool twin = style == SlashStyle.TwinFangs;
        slashCooldown = drone.SlashCooldown * (heavy ? 1.55f : twin ? 1.25f : 1f);
        nextSlash = Time.time + slashCooldown;
        float radius = Item.SlashRadius * (heavy ? 1.15f : twin ? 0.85f : 1f);
        primaryTrail ??= new SlashTrail(playerSprite);
        primaryTrail.Prepare(style, false, direction, radius, body.position);
        slashSequence = DOTween.Sequence().SetAutoKill(false);

        void Strike(SlashTrail effect) {
            // Lock aim on input, then anchor each sweep where the player is at impact.
            Vector2 origin = body.position;
            effect.Anchor(origin);
            Vector2 center = origin + direction * 4f;
            HitArea(center, radius, true, heavy ? 2 : 1);
        }

        void AddSweep(SlashTrail effect, float at, float duration) {
            if (at == 0) Strike(effect);
            else slashSequence.InsertCallback(at, () => Strike(effect));
            // Keep the original swing speed and let the trail linger after the tip stops.
            float lifetime = duration + 0.1f;
            slashSequence.Insert(at, DOVirtual.Float(0, 1, lifetime,
                t => effect.Sweep(t, lifetime / duration)).SetEase(Ease.Linear));
        }

        if (heavy) {
            slashSequence.Append(DOVirtual.Float(0, 1, 0.2f, t =>
                primaryTrail.WindUp(body.position, t)).SetEase(Ease.OutQuad));
        }
        AddSweep(primaryTrail, heavy ? 0.2f : 0f, heavy ? 0.34f : twin ? 0.22f : 0.26f);
        if (twin) {
            secondTrail ??= new SlashTrail(playerSprite);
            secondTrail.Prepare(style, true, direction, radius, body.position);
            AddSweep(secondTrail, 0.16f, 0.22f);
        }
        slashSequence.OnComplete(HideSlash);
    }

    private void HideSlash() {
        primaryTrail?.Hide();
        secondTrail?.Hide();
    }

    private void StopSlash() {
        slashSequence?.Kill();
        slashSequence = null;
        HideSlash();
    }

    private void OnDisable() => StopSlash();

    private void DisposeSlash() {
        StopSlash();
        primaryTrail?.Dispose();
        secondTrail?.Dispose();
    }

    private sealed class SlashTrail {
        private readonly Transform root;
        private readonly LineRenderer trail;
        // Batch the soft halo and sparks into one reusable mesh per sweep.
        private readonly Mesh details = new Mesh { name = "Slash glow and sparks" };
        private readonly List<Vector3> points = new(180);
        private readonly List<Color32> colors = new(180);
        private readonly List<int> triangles = new(540);
        private float reach, sign;
        public Color Accent { get; private set; }

        public SlashTrail(SpriteRenderer player) {
            root = new GameObject("Slash").transform;
            trail = root.gameObject.AddComponent<LineRenderer>();
            trail.sharedMaterial = player.sharedMaterial;
            trail.sortingLayerID = player.sortingLayerID;
            trail.sortingOrder = -2;
            trail.positionCount = 36;
            trail.useWorldSpace = false;
            trail.widthCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
            var child = new GameObject("Glow and sparks");
            child.transform.SetParent(root, false);
            details.MarkDynamic();
            child.AddComponent<MeshFilter>().sharedMesh = details;
            var renderer = child.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = trail.sharedMaterial;
            renderer.sortingLayerID = trail.sortingLayerID;
            renderer.sortingOrder = trail.sortingOrder - 1;
            Hide();
        }

        public void Prepare(SlashStyle style, bool reverse, Vector2 aim, float radius, Vector2 origin) {
            sign = reverse ? -1 : 1;
            reach = 4f + radius;
            root.position = origin;
            root.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg - 90f);
            Accent = style switch {
                SlashStyle.SolarCleaver => new Color32(255, 220, 104, 255),
                SlashStyle.TwinFangs when !reverse => new Color32(255, 105, 105, 255),
                _ => new Color32(92, 227, 236, 255)
            };
            trail.widthMultiplier = style == SlashStyle.SolarCleaver ? 2f : 1.15f;
            trail.enabled = false;
            details.Clear();
        }

        public void Anchor(Vector2 origin) {
            root.position = origin;
            root.gameObject.SetActive(true);
        }

        public void WindUp(Vector2 origin, float t) {
            Anchor(origin);
            // Gather a short gold arc at the starting edge before the heavy sweep.
            DrawArc(0.22f, 0.22f * (1 - t), t * 0.65f);
        }

        public void Sweep(float t, float lifetimeScale) {
            float progress = Mathf.Clamp01(t * lifetimeScale / 0.68f);
            float head = 1 - (1 - progress) * (1 - progress);
            float tail = Mathf.SmoothStep(0, 0.9f, Mathf.InverseLerp(0.1f, 1, t));
            float fade = Mathf.SmoothStep(1, 0, Mathf.InverseLerp(0.45f, 1, t));
            DrawArc(tail, head, fade, t, lifetimeScale);
            if (t >= 1) Hide();
        }

        private Vector3 Radial(float u) {
            float angle = sign * (160 * u - 80) * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(angle), Mathf.Cos(angle));
        }

        private void Vertex(Vector3 point, Color color, float alpha) {
            color.a = alpha;
            points.Add(point);
            colors.Add(color);
        }

        private void Quad(int a, int b, int c, int d) {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
            triangles.Add(a);
            triangles.Add(c);
            triangles.Add(d);
        }

        private void DrawArc(float tail, float head, float fade, float time = 0, float lifetimeScale = 1) {
            points.Clear();
            colors.Clear();
            triangles.Clear();
            trail.enabled = fade > 0 && head != tail;
            trail.startColor = new Color(Accent.r, Accent.g, Accent.b, 0);
            trail.endColor = Color.Lerp(Accent, Color.white, 0.28f) * new Color(1, 1, 1, fade);
            for (int i = 0; i < trail.positionCount; i++) {
                float along = i / (trail.positionCount - 1f);
                Vector3 radial = Radial(Mathf.Lerp(tail, head, along));
                Vector3 center = radial * (reach - 0.5f);
                trail.SetPosition(i, center);
                if (!GameGraphics.GlowEnabled) continue;
                Vector3 spread = radial * (trail.widthMultiplier * 1.55f * Mathf.Sqrt(along));
                int n = points.Count;
                Vertex(center - spread, Accent, 0);
                Vertex(center, Accent, 0.26f * along * fade);
                Vertex(center + spread, Accent, 0);
                if (i > 0) {
                    Quad(n - 3, n - 2, n + 1, n);
                    Quad(n - 2, n - 1, n + 2, n + 1);
                }
            }
            if (time > 0) DrawSparks(time, lifetimeScale, fade);
            details.Clear();
            if (points.Count == 0) return;
            details.SetVertices(points);
            details.SetColors(colors);
            details.SetTriangles(triangles, 0);
        }

        private void DrawSparks(float time, float lifetimeScale, float fade) {
            const int count = 12;
            for (int i = 0; i < count; i++) {
                float u = (i + 0.5f) / count;
                // Invert the eased sweep so each spark appears as the tip passes.
                float birth = (1 - Mathf.Sqrt(1 - u)) * 0.68f / lifetimeScale;
                float age = (time - birth) / (0.46f + 0.08f * (i % 4));
                if (age <= 0 || age >= 1) continue;
                Vector3 radial = Radial(u);
                Vector3 tangent = new Vector3(radial.y, -radial.x) * sign;
                float drift = (i % 3 == 0 ? -1f : 1f) * (1.2f + 0.3f * (i % 5));
                Vector3 center = radial * (reach - 0.5f + drift * age) + tangent * age;
                float size = (0.09f + 0.025f * (i % 3)) * (1 - age * 0.6f);
                float alpha = fade * Mathf.SmoothStep(1, 0, age);
                Color tint = Color.Lerp(Accent, Color.white, 0.55f);
                int n = points.Count;
                Vertex(center - tangent * size * 2.7f, Accent, 0);
                Vertex(center - radial * size, tint, alpha);
                Vertex(center + tangent * size * 1.6f, tint, alpha);
                Vertex(center + radial * size, tint, alpha);
                Quad(n, n + 1, n + 2, n + 3);
            }
        }

        public void Hide() {
            if (root) root.gameObject.SetActive(false);
        }

        public void Dispose() {
            Destroy(details);
            if (root) Destroy(root.gameObject);
        }
    }
}
