using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

public class PlayerMechanics : MonoBehaviour {
    public const string BestKey = "ExplosionGame.RunV2.PrototypeBest";
    private Rigidbody2D body;
    private Animator animator;
    private SpriteRenderer playerSprite;
    private Vector2 movement;
    private Vector2 dashVelocity;
    private float dashRemaining;
    private float dashReadyAt;
    private float nextSlash;
    private float protectedUntil;
    private RunHealth health = new RunHealth();
    private Drone drone = Drone.All[0];
    private bool gameOver;
    private int score;
    private int wave;
    private int remaining;
    public RunUpgrade Item { get; } = new RunUpgrade();
    public GameplayHud hud;
    private Sprite floorSprite;
    private GameGraphics graphics;

    private GameGraphics GraphicsOptions {
        get {
            if (graphics == null) {
                graphics = GetComponent<GameGraphics>();
                if (graphics == null) graphics = gameObject.AddComponent<GameGraphics>();
            }
            return graphics;
        }
    }

    public Camera mainCam;
    public float moveSpeed;
    public float dashSpeed;
    public AudioSource source;
    public AudioClip dashClip;
    public CombatEffect dashPrefab, burstPrefab;
    private CombatEffect dashEffect;
    private readonly CombatEffect[] bursts = new CombatEffect[14];
    private int nextBurst;

    public void Explode(Vector3 point) {
        var burst = bursts[nextBurst];
        if (!burst) burst = bursts[nextBurst] = Instantiate(burstPrefab);
        nextBurst = (nextBurst + 1) % bursts.Length;
        burst.gameObject.SetActive(false);
        burst.transform.position = point;
        burst.gameObject.SetActive(true);
    }
    public static bool isMoving { get; private set; }


#if UNITY_WEBGL && !UNITY_EDITOR
    private AudioSource[] effects;
    private float[] baseVolumes;
#endif

    private void Awake() {
        isMoving = false;
        dashEffect = Instantiate(dashPrefab);
        dashEffect.gameObject.SetActive(false);
        body = GetComponent<Rigidbody2D>();
        body.linearDamping = 0f;
        body.freezeRotation = true;
        animator = GetComponent<Animator>();
        playerSprite = GetComponent<SpriteRenderer>();
        graphics = GraphicsOptions;
        RefreshHealth();
        hud.score.text = "SCORE 0";
        CreateFloor();
    }

    private void CreateFloor() {
        // A repeating grid provides motion cues without adding a large arena texture.
        const int side = 128;
        var tile = new Texture2D(side, side, TextureFormat.RGBA32, true);
        var pixels = new Color32[side * side];
        for (int y = 0; y < side; y++) {
            for (int x = 0; x < side; x++) {
                int dx = Mathf.Abs(x - 64), dy = Mathf.Abs(y - 64);
                bool cross = dx + dy < 6 && (dx <= 1 || dy <= 1);
                pixels[y * side + x] = cross ? new Color32(49, 77, 108, 255)
                    : dx < 1 || dy < 1 ? new Color32(27, 43, 69, 255) : new Color32(15, 25, 45, 255);
            }
        }
        tile.SetPixels32(pixels);
        tile.Apply(true, true);
        floorSprite = Sprite.Create(tile, new Rect(0, 0, side, side), Vector2.one * 0.5f, 16, 0, SpriteMeshType.FullRect);
        var floor = new GameObject("Arena grid").AddComponent<SpriteRenderer>();
        floor.sprite = floorSprite;
        if (playerSprite != null && playerSprite.sharedMaterial != null) floor.sharedMaterial = playerSprite.sharedMaterial;
        floor.sortingOrder = -100;
        floor.drawMode = SpriteDrawMode.Tiled;
        floor.size = new Vector2(400, 200);
        mainCam.backgroundColor = new Color32(15, 25, 45, 255);
    }

    public void BeginWave(int number, int count, bool rush) {
        wave = number;
        remaining = count;
        UpdateStatus();
        hud.Announce(rush ? "RUSH WAVE" : wave == 1 ? "HOLD TO FIRE" : $"WAVE  {wave}", 1.5f);
    }

    private void UpdateStatus() => hud.SetWave(wave, remaining);

    private void LateUpdate() {
        if (!hud.isActiveAndEnabled) return;
        hud.dash.Refresh(Mathf.Max(dashRemaining, dashReadyAt - Time.time), drone.DashCooldown,
            hud.readyColor, hud.waitingColor);
        hud.slash.Refresh(nextSlash - Time.time, drone.SlashCooldown, hud.readyColor, hud.waitingColor);
    }

    public void EquipDrone(Drone selected, Sprite hull) {
        drone = selected;
        playerSprite.sprite = hull;
        health = new RunHealth(selected.MaxHealth);
        RefreshHealth();
    }

    private void RefreshHealth() => hud.SetHealth(health.Current, health.MaxHealth);

    public void ClearWave(int heal) {
        if (mineRing) mineRing.enabled = false;
        int restored = health.Heal(heal);
        RefreshHealth();
        dashReadyAt = 0f;
        hud.Announce(restored > 0 ? $"Wave clear   +{restored} HP" : "Wave clear", 2f);
    }

    public void RecordKill() {
        if (gameOver) return;
        hud.score.SetText("SCORE {0}", ++score);
        remaining--;
        UpdateStatus();
        dashReadyAt = 0f;
    }

    public void DisplayUpgrade(string title) {
        hud.ShowUpgrade(title);
        hud.Announce(title, 1.5f);
    }

    [Preserve]
    public void SetPaused(int value) {
        if (gameOver) return;
        Time.timeScale = value == 1 ? 0f : 1f;
        AudioListener.pause = value == 1;
    }

    [Preserve]
    public void SetEffects(float volume) {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (effects == null) {
            var all = FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
            var list = new System.Collections.Generic.List<AudioSource>();
            foreach (var audio in all) {
                // Music is handled separately and ignores listener volume/pause.
                if (audio == null || audio.loop || audio.ignoreListenerVolume) continue;
                list.Add(audio);
            }
            effects = list.ToArray();
            baseVolumes = new float[effects.Length];
            for (int i = 0; i < effects.Length; i++) baseVolumes[i] = effects[i].volume;
        }
        for (int i = 0; i < effects.Length; i++) {
            if (effects[i]) effects[i].volume = baseVolumes[i] * Mathf.Clamp01(volume);
        }
#else
        AudioListener.volume = Mathf.Clamp01(volume);
#endif
    }

    [Preserve]
    public void SetShake(int enabledFlag) {
        CameraManager.ShakeEnabled = enabledFlag != 0;
    }

    [Preserve]
    public void SetRenderScalePercent(float percent) {
        GraphicsOptions.SetRenderScalePercent(percent);
    }

    [Preserve]
    public void SetBloom(int enabledFlag) {
        GraphicsOptions.SetBloom(enabledFlag);
    }

    [Preserve]
    public void SetVignette(int enabledFlag) {
        GraphicsOptions.SetVignette(enabledFlag);
    }

    [Preserve]
    public void RestartRun() {
        AudioListener.pause = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    private void Update() {
        if (Time.timeScale == 0f || gameOver) return;
        if (slashRing && Time.time >= slashEnds) slashRing.enabled = false;
        if (mineRing && Time.time >= mineEnds) mineRing.enabled = false;

        playerSprite.color = Time.time < protectedUntil ? new Color(1, 1, 1, 0.55f) : Color.white;
        bool ready = Time.time >= dashReadyAt && dashRemaining <= 0f;
        movement = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")), 1f);
        isMoving = movement != Vector2.zero;
        Vector2 aim = (Vector2)mainCam.ScreenToWorldPoint(Input.mousePosition) - body.position;
        if (aim.sqrMagnitude > 0.001f) body.rotation = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg - 90f;

        if ((Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Space)) && ready) {
            if (Item.Choice == Upgrade.WakeMine) {
                DrawRing(ref mineRing, body.position, RunUpgrade.MineRadius, Color.white);
                mineArms = Time.time + 0.35f;
                mineEnds = Time.time + 3f;
            }
            dashReadyAt = Time.time + drone.DashCooldown;
            protectedUntil = Mathf.Max(protectedUntil, Time.time + 0.35f);
            dashRemaining = 0.2f;
            dashVelocity = aim.normalized * dashSpeed;
            if (aim.sqrMagnitude > .001f) dashEffect.StartDash(transform, aim.normalized);
            source.PlayOneShot(dashClip);
        }
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextSlash) {
            nextSlash = Time.time + drone.SlashCooldown;
            animator.Play("SwordSlashAnimation", 0, 0f);
            Vector2 center = body.position + aim.normalized * 4f;
            DrawRing(ref slashRing, center, Item.SlashRadius, Color.cyan);
            slashEnds = Time.time + 0.16f;
            HitArea(center, Item.SlashRadius, true);
        }
    }

    private LineRenderer mineRing, slashRing;
    private float mineArms, mineEnds, slashEnds;
    private readonly System.Collections.Generic.List<Collider2D> overlaps = new();
    private readonly System.Collections.Generic.HashSet<Enemy1Behaviour> targets = new();

    private bool HitArea(Vector2 center, float radius, bool blockShots) {
        targets.Clear();
        Physics2D.OverlapCircle(center, radius, ContactFilter2D.noFilter, overlaps);
        foreach (var target in overlaps) {
            var enemy = target.GetComponentInParent<Enemy1Behaviour>();
            if (enemy && enemy.enabled && targets.Add(enemy)) enemy.Hit();
            if (blockShots && target.CompareTag("EnemyBullet")) Destroy(target.gameObject);
        }
        return targets.Count > 0;
    }

    private void DrawRing(ref LineRenderer ring, Vector2 center, float radius, Color color) {
        if (!ring) {
            ring = new GameObject("Ability radius").AddComponent<LineRenderer>();
            ring.sharedMaterial = playerSprite.sharedMaterial;
            ring.sortingOrder = 10;
            ring.loop = true;
            ring.useWorldSpace = false;
            ring.widthMultiplier = 0.18f;
            ring.positionCount = 64;
            for (int i = 0; i < ring.positionCount; i++) {
                float angle = 2f * Mathf.PI * i / ring.positionCount;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
            }
        }
        ring.transform.position = center;
        ring.startColor = ring.endColor = color;
        ring.enabled = true;
    }

    private void FixedUpdate() {
        if (mineRing && mineRing.enabled && Time.time >= mineArms && Time.time < mineEnds) {
            mineRing.startColor = mineRing.endColor = Color.yellow;
            if (HitArea(mineRing.transform.position, RunUpgrade.MineRadius, false))
                mineRing.enabled = false;
        }
        body.linearVelocity = dashRemaining > 0f ? dashVelocity : movement * moveSpeed;
        if (dashRemaining > 0f) {
            dashRemaining -= Time.fixedDeltaTime;
            if (dashRemaining <= 0f) dashEffect.ReleaseDash();
        }
    }

    private void OnCollisionStay2D(Collision2D other) {
        if (other.gameObject.CompareTag("Enemy")) TakeDamage(6);
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("EnemyBullet")) {
            Destroy(other.gameObject);
            TakeDamage(5);
        }
    }

    private void TakeDamage(int damage) {
        if (gameOver || Time.time < protectedUntil) return;
        protectedUntil = Time.time + 0.75f;
        health.Damage(damage);
        RefreshHealth();
        if (health.Current > 0) return;

        gameOver = true;
        Time.timeScale = 0f;
        int best = PlayerPrefs.GetInt(BestKey);
        if (score > best) {
            best = score;
            PlayerPrefs.SetInt(BestKey, best);
            PlayerPrefs.Save();
        }
        if (GameMenu.Instance != null) GameMenu.Instance.ShowGameOver(score, wave, best);
    }

    private void OnDestroy() {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (floorSprite) {
            Destroy(floorSprite.texture);
            Destroy(floorSprite);
        }
    }
}
