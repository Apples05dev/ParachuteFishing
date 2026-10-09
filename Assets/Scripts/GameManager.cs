using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton

    [Tooltip("What Y position objects will be spawned at.")]
    [SerializeField] private float _spawnPos = 6.5f;
    [Tooltip("How much time (in seconds) to wait between each object spawn.")]
    [SerializeField] private float _spawnDelay = 2f;

    private int _points;
    private Coroutine _spawnCoroutine;

    private void Awake()
    {
        // Set this object as Singleton
        if (Instance != null)
            Destroy(this);
        else
            Instance = this;
    }

    public void AddPoints(int amount)
    {
        _points += amount;
    }

    public void SpawnObjects(GameObject[] objects)
    {
        // Creates coroutine to spawn objects over time
        if (_spawnCoroutine == null)
            StopCoroutine(_spawnCoroutine);
        _spawnCoroutine = StartCoroutine(SpawnObjectsOverTime(objects));
    }
    
    private IEnumerator SpawnObjectsOverTime(GameObject[] objects)
    {
        WaitForSeconds wait = new(_spawnDelay);
        
        // Loop through each object to spawn
        for (int i = 0; i < objects.Length; i++)
        {
            // spawn object
            Instantiate(objects[i], new Vector3(0, _spawnPos, 0), Quaternion.identity);

            yield return wait;
        }
    }
}
