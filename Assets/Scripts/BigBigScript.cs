using UnityEngine;

public class BigBigScript : Enemy1Behaviour {
    public GameObject rocket;
    public Transform firePoint;

    protected override int HitsToKill => 4;
    protected override float SpeedGain => 0.6f;
    protected override GameObject Projectile => rocket;
    protected override Transform Muzzle => firePoint;
    protected override float ShotSpeed => 16f;
}
