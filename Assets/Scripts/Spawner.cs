using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Settings")]
    public float minimumSpawnDelay;
    public float maximumSpawnDelay;

    [Header("References")]
    public GameObject[] gameObjects;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke(nameof(Spawn), Random.Range(minimumSpawnDelay, maximumSpawnDelay));
    }

    void Spawn()
    {
        GameObject randomObject = gameObjects[Random.Range(0, gameObjects.Length)];
        Instantiate(randomObject, transform.position, Quaternion.identity);
        Invoke(nameof(Spawn), Random.Range(minimumSpawnDelay, maximumSpawnDelay));
    }
}
