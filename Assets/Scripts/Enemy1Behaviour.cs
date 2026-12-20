using UnityEngine;

public class Enemy1Behaviour : MonoBehaviour {
    public float moveSpeed;
    public ParticleSystem destroyPS;

    protected virtual int HitsToKill => 2;
    protected virtual float SpeedGain => 0f;
    protected virtual GameObject Projectile => null;
    protected virtual Transform Muzzle => null;
    protected virtual float ShotSpeed => 0f;

    private PlayerMechanics player;
    private EnemyDestroyPlayer audioPlayer;
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private Color original;
    private float shotTimer;
    private float strafe;
    private int hits;

    protected void Awake() {
        player = FindAnyObjectByType<PlayerMechanics>();
        audioPlayer = FindAnyObjectByType<EnemyDestroyPlayer>();
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        original = sprite.color;
        strafe = Random.value < 0.5f ? 1f : -1f;
        shotTimer = Random.Range(2.6f, 4.1f);
    }

    public void Configure(float pace, bool rush) {
        moveSpeed *= pace * (rush ? 1.1f : 1f);
    }

    protected void OnCollisionEnter2D(Collision2D collision) {
        if (!collision.gameObject.CompareTag("Bullet")) return;
        Destroy(collision.gameObject);
        Hit();
    }

    public void Hit() {
        if (!enabled) return;
        if (++hits < HitsToKill) {
            transform.localScale += Vector3.one * 0.15f;
            moveSpeed += SpeedGain;
            return;
        }

        enabled = false;
        var effect = Instantiate(destroyPS, transform.position, Quaternion.identity);
        effect.Play();
        Destroy(effect.gameObject, 2f);
        player.RecordKill();
        audioPlayer.playAudio();
        Destroy(gameObject);
    }

    protected void FixedUpdate() {
        Vector2 delta = (Vector2)player.transform.position - body.position;
        Vector2 direction = delta.normalized;
        body.rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        if (!Projectile) {
            body.linearVelocity = direction * moveSpeed;
            return;
        }

        // Ranged enemies circle at a distance and telegraph their next shot.
        float range = delta.magnitude;
        float approach = Mathf.Clamp((range - 17f) / 7f, -0.6f, 1f);
        body.linearVelocity = (direction * approach + Vector2.Perpendicular(direction) * (strafe * 0.38f)) * moveSpeed;
        if (range > 35f || range < 7f) {
            shotTimer = Mathf.Max(0.65f, shotTimer);
            sprite.color = original;
            return;
        }
        shotTimer -= Time.fixedDeltaTime;
        sprite.color = shotTimer < 0.55f ? new Color(1f, 0.55f, 0.2f) : original;
        if (shotTimer > 0f) return;
        shotTimer = Random.Range(2.7f, 4.3f);
        strafe *= -1f;
        var shot = Instantiate(Projectile, Muzzle.position, Muzzle.rotation);
        shot.GetComponent<Rigidbody2D>().linearVelocity = direction * ShotSpeed;
        Destroy(shot, 3f);
    }
}
