using UnityEngine;

public class BirbEnemyScript : Enemy1Behaviour {
    public GameObject bullet;
    public Transform firePoint;

    protected override int HitsToKill => 1;
    protected override GameObject Projectile => bullet;
    protected override Transform Muzzle => firePoint;
    protected override float ShotSpeed => 22f;
}
