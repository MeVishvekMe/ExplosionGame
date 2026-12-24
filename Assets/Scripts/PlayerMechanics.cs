using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class PlayerMechanics : MonoBehaviour {
    public const string BestKey = "ExplosionGame.RunV2.PrototypeBest";
    private Rigidbody2D body;
    private SpriteRenderer playerSprite;
    private Vector2 movement;
    private float aimRotation;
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
    [SerializeField] private CameraManager cameraManager;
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


#if UNITY_WEBGL && !UNITY_EDITOR
    private AudioSource[] effects;
    private float[] baseVolumes;
#endif

    private void Awake() {
        dashEffect = Instantiate(dashPrefab);
        dashEffect.gameObject.SetActive(false);
        body = GetComponent<Rigidbody2D>();
        body.linearDamping = 0f;
        body.freezeRotation = true;
        aimRotation = body.rotation;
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
        hud.slash.Refresh(nextSlash - Time.time, slashCooldown, hud.readyColor, hud.waitingColor);
    }

    public void EquipDrone(Drone selected, Sprite hull) {
        drone = selected;
        playerSprite.sprite = hull;
        health = new RunHealth(selected.MaxHealth);
        RefreshHealth();
    }

    private void RefreshHealth() => hud.SetHealth(health.Current, health.MaxHealth);

    public void ClearWave(int heal) {
        StopSlash();
        if (mineRing) mineRing.gameObject.SetActive(false);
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
        if (Item.Choice == Upgrade.WideView) cameraManager.EnableWideView();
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
        if (mineRing && mineRing.gameObject.activeSelf && Time.time >= mineEnds)
            mineRing.gameObject.SetActive(false);

        playerSprite.color = Time.time < protectedUntil ? new Color(1, 1, 1, 0.55f) : Color.white;
        bool ready = Time.time >= dashReadyAt && dashRemaining <= 0f;
        movement = GameInput.Movement;
        Vector2 aim = mainCam.ScreenToWorldPoint(GameInput.Pointer) - transform.position;
        if (aim.sqrMagnitude > 0.001f) aimRotation = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg - 90f;

        if ((GameInput.DashPressed || GameInput.Pressed(Key.Space)) && ready) {
            if (Item.Choice == Upgrade.WakeMine) {
                ShowMine(body.position);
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
        if (GameInput.Pressed(Key.F) && Time.time >= nextSlash) {
            StartSlash(aim.sqrMagnitude > 0.001f ? aim.normalized : (Vector2)transform.up);
        }
    }

    private LineRenderer mineRing;
    private SpriteRenderer mineBody;
    private Sprite idleMine, armedMine;

    private void ShowMine(Vector2 center) {
        DrawRing(ref mineRing, center, RunUpgrade.MineRadius, new Color(0.36f, 0.9f, 0.94f, 0.6f));
        if (!mineBody) {
            mineRing.name = "Wake Mine";
            mineRing.widthMultiplier = 0.1f;
            mineBody = new GameObject("Mine body").AddComponent<SpriteRenderer>();
            mineBody.transform.SetParent(mineRing.transform, false);
            mineBody.sortingLayerID = playerSprite.sortingLayerID;
            mineBody.sharedMaterial = playerSprite.sharedMaterial;
            mineBody.sortingOrder = playerSprite.sortingOrder - 1;
            idleMine = CreateMineSprite(Color.white);
            armedMine = CreateMineSprite(Color.yellow);
        }
        mineBody.sprite = idleMine;
        mineRing.gameObject.SetActive(true);
    }

    private static Sprite CreateMineSprite(Color32 lamp) {
        const int size = 128;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true);
        var pixels = new Color32[size * size];
        var coral = new Color32(255, 105, 105, 255);
        var cyan = new Color32(92, 227, 236, 255);
        var navy = new Color32(15, 25, 45, 255);
        for (int i = 0; i < pixels.Length; i++) {
            float x = Mathf.Abs(i % size - 63.5f), y = Mathf.Abs(i / size - 63.5f);
            float r = Mathf.Sqrt(x * x + y * y);
            // Fold into one octant to draw eight round contact studs.
            float along = Mathf.Max(Mathf.Max(x, y), (x + y) * 0.707107f);
            float across = Mathf.Min(Mathf.Min(x, y), Mathf.Abs(x - y) * 0.707107f);
            float stud = Mathf.Sqrt((along - 54) * (along - 54) + across * across);
            pixels[i] = r < 14 ? lamp : r < 20 ? navy : r < 34 ? cyan : r < 39 ? coral
                : stud < 9 ? coral : along < 54 && across < 5 ? cyan : default;
        }
        texture.SetPixels32(pixels);
        texture.Apply(true, true);
        return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f, 48, 0, SpriteMeshType.FullRect);
    }
    private float mineArms, mineEnds;
    private readonly System.Collections.Generic.List<Collider2D> overlaps = new();
    private readonly System.Collections.Generic.HashSet<Enemy1Behaviour> targets = new();

    private bool HitArea(Vector2 center, float radius, bool blockShots, int damage = 1) {
        targets.Clear();
        Physics2D.OverlapCircle(center, radius, ContactFilter2D.noFilter, overlaps);
        foreach (var target in overlaps) {
            var enemy = target.GetComponentInParent<Enemy1Behaviour>();
            if (enemy && targets.Add(enemy)) {
                for (int hit = 0; hit < damage && enemy.enabled; hit++) enemy.Hit();
            }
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
        // Keep body writes on the physics clock so rendering can interpolate between steps.
        body.rotation = aimRotation;
        if (mineRing && mineRing.gameObject.activeSelf && Time.time >= mineArms && Time.time < mineEnds) {
            if (mineBody.sprite != armedMine) {
                mineBody.sprite = armedMine;
                mineRing.startColor = mineRing.endColor = new Color(1f, 1f, 0f, 0.7f);
            }
            if (HitArea(mineRing.transform.position, RunUpgrade.MineRadius, false))
                mineRing.gameObject.SetActive(false);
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
        DisposeSlash();
        if (mineRing) Destroy(mineRing.gameObject);
        if (idleMine) {
            Destroy(idleMine.texture);
            Destroy(idleMine);
            Destroy(armedMine.texture);
            Destroy(armedMine);
        }
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (floorSprite) {
            Destroy(floorSprite.texture);
            Destroy(floorSprite);
        }
    }
}
