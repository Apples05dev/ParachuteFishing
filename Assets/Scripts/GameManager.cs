using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum PlayerCharacter
{
    Catcher,
    Fisher
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton

    public PlayerCharacter ActiveCharacter { get; private set; }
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

    [SerializeField] private InterfaceManager _interfaceManager;
    [SerializeField] private Fisher _fisher;
    [SerializeField] private Catcher _catcher;

    [Space(10)]
    [SerializeField] private int _baitAmount = 3;
    [SerializeField] private int _quota = 20;

    [Space(10)]
    [Tooltip("What Y position objects will be spawned at.")]
    [SerializeField] private float _spawnPos = 6.5f;
    [Tooltip("How much time (in seconds) to wait between each object spawn.")]
    [SerializeField] private float _spawnDelay = 1.5f;

    private CameraBehavior _camBehavior;

    private readonly List<FallingObject> _activeObjects = new();
    private bool _isSpawning; // Is the game actively spawning objects?
    private Coroutine _spawnCoroutine;

    private int _points;

    private void Awake()
    {
        // Set the new object as Singleton (I need everything to reset when the scene is loaded)
        if (Instance != null)
            Destroy(Instance.gameObject);

        Instance = this;
        DontDestroyOnLoad(this);

        if (_camBehavior == null)
            _camBehavior = Camera.main.GetComponent<CameraBehavior>();
    }

    private void Start()
    {
        _interfaceManager.UpdateQuotaBar(Points, _quota);
        _interfaceManager.UpdateBait(_baitAmount);

        TrySwapCharacter(PlayerCharacter.Fisher);
    }

    private void Update()
    {
        // Animate Camera if playing as Catcher
        if (ActiveCharacter == PlayerCharacter.Catcher && _catcher != null)
            _camBehavior.FollowTarget(_catcher.transform);

        // Update active Falling Objects
        if (_activeObjects.Count > 0)
        {
            // Reverse-order for-loop since an object might be removed during its Update method.
            for (int i = _activeObjects.Count - 1; i >= 0; i--)
            {
                if (_activeObjects[i] != null) _activeObjects[i].OnUpdate();
            }
        }
    }

    #region Object Management

    public void SpawnPrefabs(GameObject[] objects)
    {
        // Creates coroutine to spawn prefabs over time
        if (_spawnCoroutine != null)
            StopCoroutine(_spawnCoroutine);
        _spawnCoroutine = StartCoroutine(SpawnPrefabsOverTime(objects));
    }
    
    private IEnumerator SpawnPrefabsOverTime(GameObject[] objects)
    {
        WaitForSeconds wait = new(_spawnDelay);
        _isSpawning = true;
        
        // Loop through each prefab to spawn
        for (int i = 0; i < objects.Length; i++)
        {
            yield return wait;

            // spawn prefab
            TryAddObject(Instantiate(objects[i], new Vector3(0, _spawnPos, 0), Quaternion.identity).GetComponent<FallingObject>());
        }

        _isSpawning = false;
    }

    // Add an object to the Active Objects list
    public void TryAddObject(FallingObject obj)
    {
        if (_activeObjects.Contains(obj))
        {
            Debug.LogWarning(obj + " already exists within the active objects list. Is something running twice?");
        }

        obj.OnStart();
        _activeObjects.Add(obj);
    }

    // Remove an object from the Active Objects list.
    public void TryRemoveObject(FallingObject obj)
    {
        if (!_activeObjects.Contains(obj))
        {
            Debug.LogWarning(obj + " does not exist within the active objects list. This is not supposed to happen.");
            return;
        }

        obj.OnExit();
        _activeObjects.Remove(obj);

        // Start a new round if this was the last object.
        if (_activeObjects.Count <= 0 && !_isSpawning)
        {
            EndRound();
        }

        Destroy(obj.gameObject); // Usually I'd use object pooling, but I don't think that's necessary when there's only like max 10 objects active at once.
    }

    #endregion

    #region Character Swapping
    public void TrySwapCharacter(PlayerCharacter character)
    {
        // cancel the swap attempt if the camera is already in motion or if the active character is the same.
        if (_camBehavior.IsMoving || character == ActiveCharacter)
        {
            Debug.LogWarning("Swap unsuccessful.");
            return;
        }

        SwapCharacterTo(character);
    }
    public void TrySwapCharacter() // Exclusively used by player input.
    {
        // Same as above, but also checks if the game is actively spawning objects to prevent the player from accidentally swapping when they shouldn't.
        if (_camBehavior.IsMoving || _isSpawning)
        {
            Debug.LogWarning("Swap unsuccessful.");
            return;
        }

        PlayerCharacter targetCharacter = ActiveCharacter == PlayerCharacter.Fisher ? PlayerCharacter.Catcher : PlayerCharacter.Fisher; // Picks Catcher if the current active character is Fisher and vice versa.
        SwapCharacterTo(targetCharacter);
    }
    private void SwapCharacterTo(PlayerCharacter character)
    {
        ActiveCharacter = character;

        // WIP/Temp solution
        if (character == PlayerCharacter.Fisher)
            _fisher.StartFishing();

        Transform characterTransform = character == PlayerCharacter.Fisher ? _fisher.transform : _catcher.transform;
        _camBehavior.MoveToNewTarget(characterTransform);
    }
    #endregion

    public void UseBait()
    {
        if (_baitAmount > 0)
            _baitAmount--;

        _interfaceManager.UpdateBait(_baitAmount);

        // WIP/Temp fix
        TrySwapCharacter(PlayerCharacter.Catcher);
    }

    private void EndRound()
    {
        if (_baitAmount > 0)
        {
            // Start new round
            TrySwapCharacter(PlayerCharacter.Fisher);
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
