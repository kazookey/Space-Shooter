using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public GameObject enemyBulletPrefab;
    public float shootIntervalMin = 2f;
    public float shootIntervalMax = 5f;

    void Start()
    {
        Invoke("Shoot", Random.Range(shootIntervalMin, shootIntervalMax));
    }

    void Shoot()
    {
        Instantiate(enemyBulletPrefab, transform.position, Quaternion.identity);
        Invoke("Shoot", Random.Range(shootIntervalMin, shootIntervalMax));
    }
}
