using UnityEngine.InputSystem;
using UnityEngine;

public sealed class Weapon : MonoBehaviour {
    public const int Capacity = 6;
    public GameObject bulletPrefab;
    public GameObject firePoint;
    public float bulletSpeed;
    public CameraManager cameraManager;
    public AudioSource source;
    public AudioClip pistolClip;

    public int Ammo { get; private set; } = Capacity;
    public float ReloadRemaining => Mathf.Max(0, reloadEnd - Time.time);
    public float ReloadProgress => reloadDuration > 0 ? 1 - ReloadRemaining / reloadDuration : 0;

    private PlayerMechanics player;
    private SpriteRenderer aimGuide;
    private float nextShot, reloadEnd, reloadDuration;

    private void Awake() {
        player = GetComponentInParent<PlayerMechanics>();
        CreateAimGuide();
    }

    private void CreateAimGuide() {
        // One strip along the muzzle's local up axis, the same direction used by Shoot.
        const int width = 16, spacing = 48, count = 10;
        const int height = spacing * count;
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, true) {
            wrapMode = TextureWrapMode.Clamp
        };
        var pixels = new Color32[width * height];
        for (int y = 0; y < height; y++) {
            float dy = y % spacing - (spacing - 1) * 0.5f;
            for (int x = 0; x < width; x++) {
                float dx = x - (width - 1) * 0.5f;
                if (dx * dx + dy * dy <= 49f)
                    pixels[y * width + x] = new Color32(133, 247, 255, 255);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(true, true);

        var guide = new GameObject("Aim dots");
        guide.layer = firePoint.layer;
        guide.transform.SetParent(firePoint.transform, false);
        aimGuide = guide.AddComponent<SpriteRenderer>();
        aimGuide.sprite = Sprite.Create(texture, new Rect(0, 0, width, height),
            new Vector2(0.5f, 0f), 48f, 0, SpriteMeshType.FullRect);
        var body = player.GetComponent<SpriteRenderer>();
        aimGuide.sharedMaterial = body.sharedMaterial;
        aimGuide.sortingLayerID = body.sortingLayerID;
        aimGuide.sortingOrder = body.sortingOrder - 1;
    }

    private void OnEnable() => aimGuide.enabled = reloadDuration <= 0f;

    private void OnDisable() {
        if (aimGuide) aimGuide.enabled = false;
    }

    private void OnDestroy() {
        if (!aimGuide) return;
        Destroy(aimGuide.sprite.texture);
        Destroy(aimGuide.sprite);
        Destroy(aimGuide.gameObject);
    }

    private void Update() {
        if (Time.timeScale == 0f || ReloadRemaining > 0) return;
        if (reloadDuration > 0) {
            Ammo = Capacity;
            reloadDuration = 0;
            aimGuide.enabled = true;
        }
        if (GameInput.Pressed(Key.R) && Ammo < Capacity) {
            Reload();
        } else if (GameInput.FireHeld && Time.time >= nextShot && Ammo > 0 &&
                   !player.hud.OverPause(GameInput.Pointer)) {
            Shoot();
        }
    }

    private void Shoot() {
        var muzzle = firePoint.transform;
        var bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        bullet.GetComponent<Rigidbody2D>().AddForce(muzzle.up * bulletSpeed);
        Destroy(bullet, 5f);
        nextShot = Time.time + 0.2f;
        source.PlayOneShot(pistolClip);
        cameraManager.Shake(2f);
        if (--Ammo == 0) Reload();
    }

    private void Reload() {
        aimGuide.enabled = false;
        reloadDuration = player.Item.ReloadScale;
        reloadEnd = Time.time + reloadDuration;
    }
}
