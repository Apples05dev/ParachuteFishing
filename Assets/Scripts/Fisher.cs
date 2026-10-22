using System.Collections;
using UnityEngine;

public class Fisher : MonoBehaviour
{
    [SerializeField] private float _inPos = 1.7f; // Position while in view.
    [SerializeField] private float _outPos = 7.5f; // Position while out of view.
    [SerializeField] private float _moveTime = 1f; // Time to move in and out of view.
    [SerializeField] private AnimationCurve _moveCurve; // Animation curve for movement lerping.
    private Coroutine _moveCoroutine;
    private bool _isIn;

    public void StartFishing()
    {
        Debug.Log("Fishing or something. No functionality yet.");
        MoveFishingWindow();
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
        else
            GameManager.Instance.SpawnObjects(); // WIP
    }
}
