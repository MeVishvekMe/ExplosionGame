using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour {
    public Camera camera;
    public GameObject Enemy1Prefab;
    public GameObject birbEnemyPrefab;
    public GameObject bigBigPrefab;

    private readonly List<Enemy1Behaviour> living = new();
    public IReadOnlyList<Enemy1Behaviour> Living => living;
    private PlayerMechanics player;
    private int wave;
    private float angle;

    private IEnumerator Start() {
        player = FindAnyObjectByType<PlayerMechanics>();
        angle = Random.Range(0f, 360f);
        while (true) {
            wave++;
            bool rush = wave % 5 == 0;
            int count = Mathf.Min(3 + wave, 24) + (rush ? 3 : 0);
            int cap = Mathf.Min(2 + wave, 14);
            float delay = Mathf.Max(0.55f, 2.15f - wave * 0.15f);
            player.BeginWave(wave, count, rush);
            yield return new WaitForSeconds(1.5f);

            for (int i = 0; i < count; i++) {
                while (CountLiving() >= cap) yield return new WaitForSeconds(0.2f);
                // A rush alternates flanks with lighter targets. Heavies never open a run.
                bool heavy = !rush && wave >= 4 && i % 6 == 3;
                bool flyer = wave >= 2 && (rush ? i % 2 == 1 : i % 4 == 2);
                var prefab = heavy ? bigBigPrefab : flyer ? birbEnemyPrefab : Enemy1Prefab;
                angle += rush ? 180f + Random.Range(-15f, 15f) : Random.Range(85f, 165f);
                Vector2 point = SpawnPoint(angle);
                var enemy = Instantiate(prefab, point, Quaternion.identity).GetComponent<Enemy1Behaviour>();
                living.Add(enemy);
                float pace = Mathf.Min(1.65f, 1f + (wave - 1) * 0.045f);
                enemy.Configure(pace, rush);
                if (i + 1 < count) yield return new WaitForSeconds(delay * (rush ? 0.65f : 1f));
            }
            while (CountLiving() > 0) yield return new WaitForSeconds(0.15f);
            // Give the player a safe breather, even if the last flyer just fired.
            foreach (var shot in GameObject.FindGameObjectsWithTag("EnemyBullet")) Destroy(shot);
            if (wave == 1) {
                foreach (var shot in GameObject.FindGameObjectsWithTag("Bullet")) Destroy(shot);
            }
            player.ClearWave(rush ? 25 : 12);
            if (wave == 1) GameMenu.Instance.OpenDraft();
            yield return new WaitForSeconds(2.25f);
        }
    }

    private int CountLiving() {
        living.RemoveAll(enemy => !enemy);
        return living.Count;
    }

    private Vector2 SpawnPoint(float degrees) {
        Vector2 origin = player.transform.position;
        float radius = Mathf.Clamp(camera.orthographicSize + 6f, 32f, 44f);
        Vector2 best = Vector2.zero;
        float bestDistance = -1;
        for (int i = 0; i < 12; i++) {
            float a = (degrees + i * 30f) * Mathf.Deg2Rad;
            Vector2 point = origin + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
            point.x = Mathf.Clamp(point.x, -190, 190);
            point.y = Mathf.Clamp(point.y, -90, 90);
            float distance = Vector2.Distance(origin, point);
            foreach (var enemy in living) {
                if (enemy) distance = Mathf.Min(distance, Vector2.Distance(point, enemy.transform.position) * 3f);
            }
            if (distance > bestDistance) {
                best = point;
                bestDistance = distance;
            }
            if (distance >= 30f) break;
        }
        return best;
    }
}
