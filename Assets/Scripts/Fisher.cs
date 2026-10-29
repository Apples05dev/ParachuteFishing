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
    // Minimum & Maximum time for how long the game will wait with a catch QTE
    [SerializeField] private float _minWaitTime = 2f;
    [SerializeField] private float _maxWaitTime = 10f;
    [SerializeField] private float _maxReactTime = 1.5f; // How much time can pass until the catch counts as a miss.

    [Space(5)]
    [SerializeField] private int _maxFishCount = 10; // the max amount of fish that can spawn based on the player's reaction time.
    [SerializeField] private GameObject[] _fishObjects;
    private FallingObject[] _fishObjectScripts;
    [SerializeField] private GameObject[] _trashObjects;
    private FallingObject[] _trashObjectScripts;

    private bool _canInput;
    private bool _inputPressed;

    private void Start()
    {
        // Create new near-identical arrays for accessing the falling object scripts so no GetComponents need to be used at runtime.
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
            _inputPressed = true;
    }

    private void StartFishing()
    {
        // reset input bools
        _canInput = false;
        _inputPressed = false;

        StartCoroutine(WaitForQTE());
    }

    private IEnumerator WaitForQTE()
    {
        float waitTime = UnityEngine.Random.Range(_minWaitTime, _maxWaitTime);
        yield return new WaitForSeconds(waitTime);

        // TODO: visuals & sfx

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
                CalculateFish(t);
                yield break;
            }

            t += Time.deltaTime;
            yield return wait;
        }
    }
    
    private void CalculateFish(float reactionTime)
    {
        int fishCount = Mathf.RoundToInt(Mathf.Lerp(1, 10, reactionTime / _maxReactTime));

        // use GetRandomObjectIndex to create fish objects
    }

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
