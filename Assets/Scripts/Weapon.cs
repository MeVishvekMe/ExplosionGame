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
    private float nextShot, reloadEnd, reloadDuration;

    private void Awake() {
        player = GetComponentInParent<PlayerMechanics>();
    }

    private void Update() {
        if (Time.timeScale == 0f || ReloadRemaining > 0) return;
        if (reloadDuration > 0) {
            Ammo = Capacity;
            reloadDuration = 0;
        }
        if (Input.GetKeyDown(KeyCode.R) && Ammo < Capacity) {
            Reload();
        } else if (Input.GetMouseButton(0) && Time.time >= nextShot && Ammo > 0 &&
                   !player.hud.OverPause(Input.mousePosition)) {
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
        reloadDuration = player.Item.ReloadScale;
        reloadEnd = Time.time + reloadDuration;
    }
}
