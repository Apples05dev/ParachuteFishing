using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton

    [SerializeField] private int _roundsAmount = 3;
    private int _currentRound = 1;
    [SerializeField] private int _quota = 20;
    [SerializeField] private InterfaceManager _interfaceManager;

    [Space(10)]
    [Tooltip("What Y position objects will be spawned at.")]
    [SerializeField] private float _spawnPos = 6.5f;
    [Tooltip("How much time (in seconds) to wait between each object spawn.")]
    [SerializeField] private float _spawnDelay = 1.5f;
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
            _interfaceManager.UpdateQuotaBar(_points, _quota);
        }
    }
    public bool HasWon { get; private set; } = false;

    private void Awake()
    {
        // Set the new object as Singleton (I need everything to reset when the scene is loaded)
        if (Instance != null)
            Destroy(Instance.gameObject);

        Instance = this;
        DontDestroyOnLoad(this);
    }

    private void Start()
    {
        _fisher.MoveFishingWindow();

        _interfaceManager.UpdateQuotaBar(Points, _quota);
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
            // wait first, then spawn object.
            yield return wait;

            // spawn object
            _activeObjects.Add(Instantiate(objects[i], new Vector3(0, _spawnPos, 0), Quaternion.identity));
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

        // Start a new round if this was the last object.
        if (_activeObjects.Count <= 0 && !_isSpawning)
        {
            EndRound();
        }

        Destroy(obj); // Usually I'd use object pooling, but I don't think that's necessary when there's only like max 10 objects active at once.
    }

    private void EndRound()
    {
        if (_currentRound < _roundsAmount)
        {
            // Start new round
            _currentRound++;
            _fisher.MoveFishingWindow();
            return;
        }

        // End Game
        if (Points > _quota)
            HasWon = true;
        else
            HasWon = false;

        SceneManager.LoadScene("GameOver");
    }
}
