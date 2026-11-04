using System;
using System.Collections;
using UnityEngine;

public class Fisher : MonoBehaviour
{
    [Header("Screen Move Variables")]
    [SerializeField] private float _inPos = 1.7f; // Position while in view.
    [SerializeField] private float _outPos = 7.5f; // Position while out of view.
    [SerializeField] private float _moveTime = 1f; // Time to move in and out of view.
    [SerializeField] private AnimationCurve _moveCurve; // Animation curve for movement lerping.
    private Coroutine _moveCoroutine;
    private bool _isIn;

    [Header("Fishing Variables")]
    [Tooltip("Minimum time for how long the game will wait with a catch-QTE")]
    [SerializeField] private float _minWaitTime = 2f;

    [Tooltip("Maximum time for how long the game will wait with a catch-QTE")]
    [SerializeField] private float _maxWaitTime = 10f;

    [Tooltip("How much time can pass until the catch counts as a miss. Also used to calculate the amount of fish to spawn on a hit.")]
    [SerializeField] private float _maxReactTime = 1.5f;

    [Space(5)]
    [Tooltip("The max amount of fish that can spawn based on the player's reaction time.")]
    [SerializeField] private int _maxFishCount = 10;

    [Tooltip("The chance out of 100 for a falling object to be trash instead of a fish.")]
    [Range(0, 100)] [SerializeField] private int _trashPercentage = 20;

    [Tooltip("All the different fish prefabs that can be spawned during the game.")]
    [SerializeField] private GameObject[] _fishObjects;
    private FallingObject[] _fishObjectScripts;

    [Tooltip("All the different trash prefabs that can be spawned during the game.")]
    [SerializeField] private GameObject[] _trashObjects;
    private FallingObject[] _trashObjectScripts;

    private bool _canInput;
    private bool _inputPressed;

    private void Start()
    {
        // Create new near-identical arrays for accessing the falling object scripts so GetComponent doesn't need to be used at runtime.
        _fishObjectScripts = new FallingObject[_fishObjects.Length];
        for (int i = 0; i < _fishObjects.Length; i++)
            _fishObjectScripts[i] = _fishObjects[i].GetComponent<FallingObject>();

        _trashObjectScripts = new FallingObject[_trashObjects.Length];
        for (int i = 0; i < _fishObjects.Length; i++)
            _trashObjectScripts[i] = _trashObjects[i].GetComponent<FallingObject>();
    }

    public void OnPlayerInput()
    {
        if (_canInput)
            _inputPressed = true; // Used in a coroutine while-loop
    }

    private void StartFishing()
    {
        // reset input variables
        _canInput = false;
        _inputPressed = false;

        StartCoroutine(WaitForQTE());
    }

    private IEnumerator WaitForQTE()
    {
        float waitTime = UnityEngine.Random.Range(_minWaitTime, _maxWaitTime);
        yield return new WaitForSeconds(waitTime);

        // TODO : visuals & sfx

        StartCoroutine(WaitForInput());
    }

    private IEnumerator WaitForInput()
    {
        float t = 0;
        WaitForEndOfFrame wait = new();

        _canInput = true;

        while (t < _maxReactTime)
        {
            if (_inputPressed)
            {
                CreateFish(t);
                yield break;
            }

            t += Time.deltaTime;
            yield return wait;
        }

        // TODO : Fail state
    }
    
    private void CreateFish(float reactionTime)
    {
        int fishCount = Mathf.RoundToInt(Mathf.Lerp(1, _maxFishCount, reactionTime / _maxReactTime));
        GameObject[] objectsToSpawn = new GameObject[fishCount];

        for (int i = 0; i < fishCount; i++)
        {
            if (RollForTrash())
                objectsToSpawn[i] = _trashObjects[GetRandomObjectIndex(_trashObjectScripts)];
            else
                objectsToSpawn[i] = _fishObjects[GetRandomObjectIndex(_fishObjectScripts)];
        }

        GameManager.Instance.SpawnObjects(objectsToSpawn);
    }

    private bool RollForTrash()
    {
        int rng = UnityEngine.Random.Range(0, 100);
        if (rng <= _trashPercentage)
            return true;
        else
            return false;
    }

    /// <summary>
    /// Gets a randomized index integer from the given array using the SpawnWeight of each object.
    /// </summary>
    private int GetRandomObjectIndex(FallingObject[] fallingObjects)
    {
        float weightSum = 0f;
        foreach (FallingObject fallingObject in fallingObjects)
        {
            weightSum += fallingObject.SpawnWeight;
        }

        float randomWeight = UnityEngine.Random.Range(0, weightSum);

        for (int i = 0; i < fallingObjects.Length; i++)
        {
            if (randomWeight <= fallingObjects[i].SpawnWeight)
            {
                return i;
            }
            else
            {
                randomWeight -= fallingObjects[i].SpawnWeight;
            }
        }

        Debug.LogError("Method \"GetRandomObjectIndex(FallingObject[] fallingObjects)\" returned an error! This shouldn't be happening!!!!!");
        return -1; // this should never happen
    }

    public void MoveFishingWindow()
    {
        if (_moveCoroutine != null)
            StopCoroutine(_moveCoroutine);
        _moveCoroutine = StartCoroutine(MoveFishingWindowCoroutine());
    }

    private IEnumerator MoveFishingWindowCoroutine()
    {
        WaitForEndOfFrame wait = new();
        float t = 0f;

        Vector2 startPos = transform.position;
        Vector2 targetPos = new(transform.position.x, _isIn ? _outPos : _inPos); // if the window is in, go to outPos, otherwise go to inPos

        // Move fishing window over time
        while (t < _moveTime)
        {
            transform.position = Vector2.Lerp(startPos, targetPos, _moveCurve.Evaluate(t / _moveTime));

            t += Time.deltaTime;
            yield return wait;
        }

        transform.position = targetPos;
        _isIn = !_isIn;

        if (_isIn)
            StartFishing();
        // else
            // GameManager.Instance.SpawnObjects(); // WIP
    }
}
