using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Setting")]
    public float minSpawnDelay = 3;
    public float maxSpawnDelay = 5;

    [Header("References")]
    public GameObject[] gameObjects;
    void OnEnable()
    {
        Invoke("Spawn", 1f);
    }

    void OnDisable() {
        CancelInvoke();
    }
    void Spawn() {
        GameObject randomObject = gameObjects[Random.Range(0,gameObjects.Length)];
        Instantiate(randomObject, transform.position, Quaternion.identity);
        Invoke("Spawn", Random.Range(minSpawnDelay,maxSpawnDelay));
    }
}
