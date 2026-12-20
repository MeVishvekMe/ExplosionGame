using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using UnityEngine.UI;

public class PlayerMechanics : MonoBehaviour {
    private const string BestKey = "ExplosionGame.BestScore";
    private Rigidbody2D body;
    private Animator animator;
    private SpriteRenderer playerSprite;
    private Vector2 movement;
    private Vector2 dashVelocity;
    private float dashRemaining;
    private float dashReadyAt;
    private float nextSlash;
    private float protectedUntil;
    private float health;
    private bool gameOver;
    private int score;
    private int wave;
    private int remaining;
    private int charge;
    private float overdriveUntil;
    private float bannerUntil;
    private TextMeshProUGUI status;
    private TextMeshProUGUI banner;
    private TextMeshProUGUI power;
    private Sprite floorSprite;

    public Camera mainCam;
    public float moveSpeed;
    public float dashSpeed;
    public AudioSource source;
    public AudioClip dashClip;
    public ParticleSystem dashParticleSystem;
    public GameObject dashUI;
    public TextMeshProUGUI scoreText;
    public Slider healthSlider;
    public static bool isMoving { get; private set; }
    public bool Overdrive => Time.time < overdriveUntil;

#if UNITY_WEBGL && !UNITY_EDITOR
    private AudioSource[] effects;
    private float[] baseVolumes;
    [DllImport("__Internal")]
    private static extern void SurvivalState(int ended, int kills, int currentWave, int best);
#endif

    private void Awake() {
        Time.timeScale = 1f;
        isMoving = false;
        body = GetComponent<Rigidbody2D>();
        body.linearDamping = 0f;
        body.freezeRotation = true;
        animator = GetComponent<Animator>();
        playerSprite = GetComponent<SpriteRenderer>();
        health = healthSlider.maxValue;
        healthSlider.value = health;
        dashUI.SetActive(true);
        scoreText.text = "Score  0";
        scoreText.color = Color.white;
        status = Label("Wave", 54, 38);
        power = Label("Power", 112, 28);
        banner = Label("Bonus", 232, 46);
        CreateFloor();
    }

    private void Start() {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLInput.captureAllKeyboardInput = false;
        SurvivalState(0, 0, 1, PlayerPrefs.GetInt(BestKey));
#else
        SetPaused(started ? 0 : 1);
#endif
    }

    private TextMeshProUGUI Label(string title, float top, int size) {
        var label = Instantiate(scoreText, scoreText.canvas.transform, false);
        label.name = title;
        label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(0.5f, 1);
        label.rectTransform.anchoredPosition = new Vector2(0, -top);
        label.rectTransform.sizeDelta = new Vector2(1000, 80);
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = size;
        label.raycastTarget = false;
        label.text = "";
        return label;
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
        floor.sortingOrder = -100;
        floor.drawMode = SpriteDrawMode.Tiled;
        floor.size = new Vector2(400, 200);
        mainCam.backgroundColor = new Color32(15, 25, 45, 255);
    }

    public void BeginWave(int number, int count, bool rush) {
        wave = number;
        remaining = count;
        UpdateStatus();
        ShowBonus(rush ? "RUSH WAVE" : wave == 1 ? "HOLD TO FIRE" : $"WAVE  {wave}", 1.5f);
    }

    private void UpdateStatus() {
        status.text = $"<color=#53EBFF>Wave {wave}</color>    {remaining} left";
    }

    private void ShowBonus(string text, float seconds) {
        banner.text = text;
        banner.color = new Color32(255, 210, 78, 255);
        bannerUntil = Time.time + seconds;
    }

    public void ClearWave(int heal) {
        int restored = Mathf.Min(heal, Mathf.RoundToInt(healthSlider.maxValue - health));
        health += restored;
        healthSlider.value = health;
        dashReadyAt = 0f;
        ShowBonus(restored > 0 ? $"Wave clear   +{restored} HP" : "Wave clear", 2f);
    }

    public void RecordKill() {
        if (gameOver) return;
        scoreText.text = $"Score  {++score}";
        remaining--;
        UpdateStatus();
        dashReadyAt = 0f;
        if (++charge == 5) {
            charge = 0;
            overdriveUntil = Time.time + 6f;
        }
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
            effects = FindObjectsByType<AudioSource>();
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
    public void RestartRun() {
        AudioListener.pause = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    private void Update() {
#if !UNITY_WEBGL || UNITY_EDITOR
        if (!gameOver && Input.GetKeyDown(KeyCode.Escape)) SetPaused(Time.timeScale == 0f ? 0 : 1);
        if (gameOver && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return))) RestartRun();
#endif
        if (Time.timeScale == 0f || gameOver) return;
        if (bannerUntil > 0 && Time.time >= bannerUntil) {
            banner.text = "";
            bannerUntil = 0;
        }
        if (Overdrive) {
            overdriveUntil += remaining == 0 ? Time.deltaTime : 0f;
            power.SetText("<color=#FFD24E>Overdrive   {0}s</color>", Mathf.Ceil(overdriveUntil - Time.time));
        } else {
            power.SetText("<color=#A2BDD6>Overdrive   {0} / 5</color>", charge);
        }

        playerSprite.color = Time.time < protectedUntil ? new Color(1, 1, 1, 0.55f) : Color.white;
        bool ready = Time.time >= dashReadyAt && dashRemaining <= 0f;
        if (dashUI.activeSelf != ready) dashUI.SetActive(ready);
        movement = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")), 1f);
        isMoving = movement != Vector2.zero;
        Vector2 aim = (Vector2)mainCam.ScreenToWorldPoint(Input.mousePosition) - body.position;
        if (aim.sqrMagnitude > 0.001f) body.rotation = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg - 90f;

        if ((Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Space)) && ready) {
            dashUI.SetActive(false);
            dashReadyAt = Time.time + 3f;
            protectedUntil = Mathf.Max(protectedUntil, Time.time + 0.35f);
            dashRemaining = 0.2f;
            dashVelocity = aim.normalized * dashSpeed;
            dashParticleSystem.transform.position = transform.position;
            dashParticleSystem.transform.localRotation = Quaternion.Euler(body.rotation + 90f, -90f, 90f);
            dashParticleSystem.Play();
            source.PlayOneShot(dashClip);
        }
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextSlash) {
            nextSlash = Time.time + 0.67f;
            animator.Play("SwordSlashAnimation", 0, 0f);
            Vector2 center = body.position + aim.normalized * 4f;
            foreach (var target in Physics2D.OverlapCircleAll(center, 5f)) {
                if (target.TryGetComponent(out Enemy1Behaviour enemy)) enemy.Hit();
                if (target.CompareTag("EnemyBullet")) Destroy(target.gameObject);
            }
        }
    }

    private void FixedUpdate() {
        body.linearVelocity = dashRemaining > 0f ? dashVelocity : movement * moveSpeed;
        if (dashRemaining > 0f) {
            dashRemaining -= Time.fixedDeltaTime;
            if (dashRemaining <= 0f) dashParticleSystem.Stop();
        }
    }

    private void OnCollisionStay2D(Collision2D other) {
        if (other.gameObject.CompareTag("Enemy")) TakeDamage(6f);
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("EnemyBullet")) {
            Destroy(other.gameObject);
            TakeDamage(5f);
        }
    }

    private void TakeDamage(float damage) {
        if (gameOver || Time.time < protectedUntil) return;
        protectedUntil = Time.time + 0.75f;
        health = Mathf.Max(0f, health - damage);
        healthSlider.value = health;
        if (health > 0f) return;

        gameOver = true;
        Time.timeScale = 0f;
        int best = PlayerPrefs.GetInt(BestKey);
        if (score > best) {
            best = score;
            PlayerPrefs.SetInt(BestKey, best);
            PlayerPrefs.Save();
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        SurvivalState(1, score, wave, best);
#endif
    }

#if !UNITY_WEBGL || UNITY_EDITOR
    private static bool started;
    private void OnGUI() {
        if (Time.timeScale != 0f) return;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * (Screen.height / 720f));
        GUILayout.BeginArea(new Rect(Screen.width * 360f / Screen.height - 175, 210, 350, 300), GUI.skin.box);
        GUILayout.Label(gameOver ? $"GAME OVER   /   Wave {wave}   /   Score {score}" : "EXPLOSION GAME");
        if (GUILayout.Button(gameOver ? "Play again" : started ? "Resume" : "Play", GUILayout.Height(48))) {
            if (gameOver) RestartRun();
            else { started = true; SetPaused(0); }
        }
        foreach (var audio in GetComponents<AudioSource>()) {
            if (!audio.loop) continue;
            audio.ignoreListenerVolume = true;
            GUILayout.Label("Music");
            audio.volume = GUILayout.HorizontalSlider(audio.volume, 0, 1);
        }
        GUILayout.Label("Sound effects");
        SetEffects(GUILayout.HorizontalSlider(AudioListener.volume, 0, 1));
        CameraManager.ShakeEnabled = GUILayout.Toggle(CameraManager.ShakeEnabled, "Camera shake");
        if (GUILayout.Button("Quit")) Application.Quit();
        GUILayout.EndArea();
    }
#endif

    private void OnDestroy() {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (floorSprite) {
            Destroy(floorSprite.texture);
            Destroy(floorSprite);
        }
    }
}
