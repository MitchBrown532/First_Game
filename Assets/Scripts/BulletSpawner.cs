using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bullet;
    public float minSpawnTime;
    public float maxSpawnTime;
    public float maxSpawnOffset;

    private float lastSpawnTime = 0f;
    private float randomSpawnTime = 0f;

    void Update()
    {
        if(lastSpawnTime + randomSpawnTime < Time.time)
        {
            randomSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
            Instantiate(bullet, new Vector3(transform.position.x, 1.5f, Random.Range(-maxSpawnOffset, maxSpawnOffset)), Quaternion.identity);

            lastSpawnTime = Time.time;
        }
    }
}
