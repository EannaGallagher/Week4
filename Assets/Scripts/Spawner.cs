using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject PrefabToSpawn;
    public float SpawnTime = 1;

    void Start()
    {
        InvokeRepeating("SpawnObject", SpawnTime, SpawnTime);
    }

    void SpawnObject()
    {
        Instantiate(PrefabToSpawn, transform.position, Quaternion.identity);
    }
}
