using System;
using System.Collections;
using UnityEngine;

public class Fisher : MonoBehaviour
{
    [SerializeField] private GameObject _QTE_Popup;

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

    [Space(10)]
    [Tooltip("All the different fish prefabs that can be spawned during the game.")]
    [SerializeField] private GameObject[] _fishObjects;

    [Tooltip("All the different trash prefabs that can be spawned during the game.")]
    [SerializeField] private GameObject[] _trashObjects;

    private FallingObject[] _fishObjectScripts;
    private FallingObject[] _trashObjectScripts;

    // private Animator _shellyAnimator;

    private bool _canInput;
    private bool _inputPressed;

    private void Awake()
    {
        // Make sure this is done before Start is called, since the component is needed elsewhere in Start.
        // _shellyAnimator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        // Create new near-identical arrays for accessing the falling object scripts so GetComponent doesn't need to be used at runtime.
        _fishObjectScripts = new FallingObject[_fishObjects.Length];
        for (int i = 0; i < _fishObjects.Length; i++)
            _fishObjectScripts[i] = _fishObjects[i].GetComponent<FallingObject>();

        _trashObjectScripts = new FallingObject[_trashObjects.Length];
        for (int i = 0; i < _fishObjects.Length; i++)
            _trashObjectScripts[i] = _trashObjects[i].GetComponent<FallingObject>();

        _QTE_Popup.SetActive(false);
    }

    public void OnPlayerInput()
    {
        if (_canInput)
            _inputPressed = true; // Used in a coroutine while-loop
    }

    public void StartFishing()
    {
        // reset input variables
        _canInput = false;
        _inputPressed = false;

        StartCoroutine(WaitForQTE());
    }
    public void StopFishing()
    {
        StopAllCoroutines();

        // TODO: reset animations
    }

    private IEnumerator WaitForQTE()
    {
        float waitTime = UnityEngine.Random.Range(_minWaitTime, _maxWaitTime);
        yield return new WaitForSeconds(waitTime);

        // TODO -> visuals & sfx

        StartCoroutine(WaitForInput());
    }

    private IEnumerator WaitForInput()
    {
        float t = 0;
        WaitForEndOfFrame wait = new();

        // Animate
        // _shellyAnimator.SetTrigger("Catch");
        _QTE_Popup.SetActive(true);

        _canInput = true;

        while (t < _maxReactTime)
        {
            if (_inputPressed)
            {
                // Success
                GameManager.Instance.UseBait();
                _QTE_Popup.SetActive(false);
                CreateFish(t);

                // _shellyAnimator.SetTrigger("Success");
                yield break;
            }

            t += Time.deltaTime;
            yield return wait;
        }

        // Fail (spawns a single piece of trash)
        GameManager.Instance.UseBait();
        _QTE_Popup.SetActive(false);
        GameObject[] singleTrashObject = { _trashObjects[GetRandomObjectIndex(_trashObjectScripts)] };
        GameManager.Instance.SpawnPrefabs(singleTrashObject);

        // _shellyAnimator.SetTrigger("Fail");
    }
    
    private void CreateFish(float reactionTime)
    {
        // Calculate how many fish to spawn based on the player's reaction time.
        int fishCount = Mathf.RoundToInt(Mathf.Lerp(_maxFishCount, 1, reactionTime / _maxReactTime));
        GameObject[] objectsToSpawn = new GameObject[fishCount];

        // Generate fish.
        for (int i = 0; i < fishCount; i++)
        {
            if (RollForTrash())
                objectsToSpawn[i] = _trashObjects[GetRandomObjectIndex(_trashObjectScripts)];
            else
                objectsToSpawn[i] = _fishObjects[GetRandomObjectIndex(_fishObjectScripts)];
        }

        GameManager.Instance.SpawnPrefabs(objectsToSpawn);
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
}
