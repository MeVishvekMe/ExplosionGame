using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameplayHud : MonoBehaviour {
    [System.Serializable]
    public class Ability {
        public TextMeshProUGUI status;
        public Image ring;
        public HangarGraphic border;
        [System.NonSerialized] private int lastTick = -1;

        public void Refresh(float remaining, float duration, Color ready, Color waiting) {
            int tick = Mathf.Max(0, Mathf.CeilToInt(remaining * 10));
            ring.fillAmount = Mathf.Clamp01(1 - remaining / duration);
            if (lastTick == tick) return;
            lastTick = tick;
            status.color = border.color = tick == 0 ? ready : waiting;
            if (tick == 0) status.text = "READY";
            else status.SetText("{0}.{1}s", (float)(tick / 10), tick % 10);
        }
    }

    public Weapon weapon;
    public Button pause;
    public TextMeshProUGUI score, wave, remaining, banner, health, ammo, item;
    public RectTransform hpFill, reloadFill;
    [Header("Local radar")]
    public EnemySpawnManager spawner;
    public Transform pilot;
    public RectTransform radar, heading;
    public RectTransform[] contacts;
    [Min(1)] public float radarHalfWidth = 65f;
    public Ability dash, slash;
    public Color readyColor, waitingColor;
    public GameObject upgradeIcon;
    private int lastAmmo = -1, lastReload = -1;
    [Min(0)] public float announcementDuration = .18f;
    private Tween entrance;
    private float bannerEnd;

    private void OnDisable() {
        entrance?.Kill();
        banner.alpha = 1;
    }

    public bool OverPause(Vector2 pointer) =>
        RectTransformUtility.RectangleContainsScreenPoint((RectTransform)pause.transform, pointer);

    public void SetHealth(int current, int max) {
        health.SetText("HP {0}/{1}", (float)current, max);
        hpFill.anchorMax = new Vector2((float)current / max, 1);
    }

    public void SetWave(int number, int left) {
        wave.text = $"WAVE {number:00}";
        remaining.SetText("{0} LEFT", left);
    }

    public void Announce(string message, float duration) {
        entrance?.Kill();
        banner.text = message;
        banner.alpha = 0;
        entrance = DOVirtual.Float(0, 1, announcementDuration, value => banner.alpha = value)
            .SetEase(Ease.OutQuad);
        bannerEnd = Time.time + duration;
    }

    public void ShowUpgrade(string title) {
        item.text = title;
        upgradeIcon.SetActive(true);
    }

    private void UpdateRadar() {
        Vector2 bounds = radar.rect.size * 0.5f;
        float scale = bounds.x / radarHalfWidth;
        heading.rotation = pilot.rotation;
        int shown = 0;
        var enemies = spawner.Living;
        for (int i = 0; i < enemies.Count && shown < contacts.Length; i++) {
            var enemy = enemies[i];
            if (!enemy || !enemy.enabled) continue;
            Vector2 point = (enemy.transform.position - pilot.position) * scale;
            // Keep distant enemies on the edge, preserving their bearing.
            float extent = Mathf.Max(Mathf.Abs(point.x) / bounds.x, Mathf.Abs(point.y) / bounds.y);
            var dot = contacts[shown++];
            dot.anchoredPosition = point / Mathf.Max(1, extent);
            if (!dot.gameObject.activeSelf) dot.gameObject.SetActive(true);
        }
        for (; shown < contacts.Length; shown++) {
            var dot = contacts[shown].gameObject;
            if (dot.activeSelf) dot.SetActive(false);
        }
    }

    private void LateUpdate() {
        UpdateRadar();
        if (bannerEnd > 0 && Time.time >= bannerEnd) {
            banner.text = "";
            bannerEnd = 0;
        }
        int tick = Mathf.CeilToInt(weapon.ReloadRemaining * 10);
        float fraction = tick > 0 ? weapon.ReloadProgress : (float)weapon.Ammo / Weapon.Capacity;
        reloadFill.anchorMax = new Vector2(fraction, 1);
        if (tick == lastReload && lastAmmo == weapon.Ammo) return;
        lastAmmo = weapon.Ammo;
        lastReload = tick;
        if (tick > 0) ammo.SetText("LOAD {0}.{1}s", (float)(tick / 10), tick % 10);
        else ammo.SetText("{0}/{1}", (float)weapon.Ammo, Weapon.Capacity);
    }
}
