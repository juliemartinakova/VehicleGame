using UnityEngine;

public class OncomingSpawner : MonoBehaviour
{
    public GameObject carPrefab;
    public Transform player;
    public float spawnDistance = 120f;   // how far ahead of the player
    public float roadHalfWidth = 3f;     // random left/right position
    public float minDelay = 2f;
    public float maxDelay = 5f;

    void Start()
    {
        Invoke(nameof(Spawn), Random.Range(minDelay, maxDelay));
    }

    void Spawn()
    {
        float x = Random.Range(-roadHalfWidth, roadHalfWidth);
        float y = carPrefab.transform.position.y;
        Vector3 pos = new Vector3(x, y, player.position.z + spawnDistance);

        Instantiate(carPrefab, pos, Quaternion.Euler(0, 180, 0));  // turned around

        Invoke(nameof(Spawn), Random.Range(minDelay, maxDelay));
    }
}