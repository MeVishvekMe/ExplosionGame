using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class Weapon : MonoBehaviour {
    private SpriteRenderer _spriteRenderer;

    public Sprite pistolSprite;
    public Sprite shotgunSprite;
    public Sprite pistolAmmoSprite;
    public Sprite shotgunShellSprite;

    public GameObject bulletPrefab;
    public GameObject firePoint;
    public Image uiImage;

    public float bulletSpeed;
    private Animator _animator;
    private int pistolAmmo = 6;
    private int shotgunAmmo = 2;
    private bool busy;
    private PlayerMechanics player;
    private float nextShot;
    private bool shotgun;
    private int Ammo => shotgun ? shotgunAmmo : pistolAmmo;

    public CameraManager cameraManager;
    public AudioSource source;
    public AudioClip pistolClip;
    public AudioClip shotgunClip;

    public TextMeshProUGUI ammoText;
    private void Start() {
        player = GetComponentInParent<PlayerMechanics>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        RefreshAmmo();
    }

    private void Update() {
        if (busy || Time.timeScale == 0f) return;

        if (Input.GetKeyDown(shotgun ? KeyCode.Alpha1 : KeyCode.Alpha2)) {
            StartCoroutine(Equip());
        } else if (Input.GetKeyDown(KeyCode.R) && Ammo < (shotgun ? 2 : 6)) {
            StartCoroutine(Reload());
        } else if (Input.GetMouseButton(0) && Time.time >= nextShot && Ammo > 0) {
            nextShot = Time.time + (shotgun ? 0.42f : 0.2f) * (player.Overdrive ? 0.5f : 1f);
            Shoot();
            if (Ammo == 0) StartCoroutine(Reload());
        }
    }

    private void RefreshAmmo() {
        uiImage.sprite = shotgun ? shotgunShellSprite : pistolAmmoSprite;
        ammoText.text = Ammo.ToString();
    }

    private void Shoot() {
        Transform muzzle = firePoint.transform;
        int pellets = shotgun ? 5 : 1;
        for (int i = 0; i < pellets; i++) {
            float spread = shotgun ? Random.Range(-15f, 15f) : 0f;
            Quaternion rotation = muzzle.rotation * Quaternion.Euler(0f, 0f, spread);
            GameObject bullet = Instantiate(bulletPrefab, muzzle.position, rotation);
            bullet.GetComponent<Rigidbody2D>().AddForce(bullet.transform.up * bulletSpeed);
            Destroy(bullet, shotgun ? 0.25f : 5f);
        }

        if (!player.Overdrive) {
            if (shotgun) shotgunAmmo--;
            else pistolAmmo--;
        }
        RefreshAmmo();
        source.PlayOneShot(shotgun ? shotgunClip : pistolClip);
        cameraManager.Shake(shotgun ? 4f : 2f);
    }

    private IEnumerator Reload() {
        busy = true;
        _animator.speed = shotgun ? 2.4f : 3f;
        _animator.Play("ReloadAnimation", 0, 0f);
        yield return new WaitForSeconds(shotgun ? 1.25f : 1f);
        if (shotgun) shotgunAmmo = 2;
        else pistolAmmo = 6;
        RefreshAmmo();
        _animator.speed = 1f;
        busy = false;
    }

    private IEnumerator Equip() {
        busy = true;
        _animator.speed = 2f;
        _animator.Play("EquipAnimation", 0, 0f);
        yield return new WaitForSeconds(0.2f);
        shotgun = !shotgun;
        _spriteRenderer.sprite = shotgun ? shotgunSprite : pistolSprite;
        RefreshAmmo();
        yield return new WaitForSeconds(0.4f);
        _animator.speed = 1f;
        busy = false;
    }
}
