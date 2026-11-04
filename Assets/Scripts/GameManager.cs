using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton

    [Tooltip("What Y position objects will be spawned at.")]
    [SerializeField] private float _spawnPos = 6.5f;
    [Tooltip("How much time (in seconds) to wait between each object spawn.")]
    [SerializeField] private float _spawnDelay = 2f;
    private bool _isSpawning;

    [Space(10)]
    [SerializeField] private Fisher _fisher;

    [SerializeField] private GameObject _fish;

    private readonly List<GameObject> _activeObjects = new();
    private Coroutine _spawnCoroutine;

    private int _points;
    public int Points
    {
        get { return _points; }
        set
        {
            _points = value;

            // TODO: Update UI
        }
    }

    private void Awake()
    {
        // Set this object as Singleton
        if (Instance != null)
            Destroy(this);
        else
            Instance = this;
    }

    private void Start()
    {
        _fisher.MoveFishingWindow();
    }

    public void SpawnObjects(GameObject[] objects)
    {
        // Creates coroutine to spawn objects over time
        if (_spawnCoroutine != null)
            StopCoroutine(_spawnCoroutine);
        _spawnCoroutine = StartCoroutine(SpawnObjectsOverTime(objects));
    }
    
    private IEnumerator SpawnObjectsOverTime(GameObject[] objects)
    {
        WaitForSeconds wait = new(_spawnDelay);
        _isSpawning = true;
        
        // Loop through each object to spawn
        for (int i = 0; i < objects.Length; i++)
        {
            // spawn object
            _activeObjects.Add(Instantiate(objects[i], new Vector3(0, _spawnPos, 0), Quaternion.identity));

            yield return wait;
        }

        _isSpawning = false;
    }

    public void TryRemoveObject(GameObject obj)
    {
        if (!_activeObjects.Contains(obj))
        {
            Debug.LogWarning(obj.name + " does not exist within the active objects list. This is not supposed to happen.");
            return;
        }

        _activeObjects.Remove(obj);
        if (_activeObjects.Count == 0 && !_isSpawning)
        {
            _fisher.MoveFishingWindow();
        }

        Destroy(obj); // Usually I'd use object pooling, but I don't think that's necessary when there's only like 10 objects active at once max.
    }
}
