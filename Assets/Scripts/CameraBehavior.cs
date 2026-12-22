using System.Collections;
using UnityEngine;

[RequireComponent (typeof(Camera))]
public class CameraBehavior : MonoBehaviour
{
    public bool IsMoving { get; private set; }

    [Tooltip("How much to offset from the target characters' Y coordinates.")]
    [SerializeField] private float _verticalOffset = 2.415f;

    [Tooltip("How much the camera can move following the Catcher horizontally.")]
    [SerializeField] private float _maxMoveAlong;

    [Tooltip("How long it takes to move the camera between the two characters.")]
    [SerializeField] private float _moveTime = 0.7f;
    [SerializeField] private AnimationCurve _moveCurve;

    private Vector2 _cameraCenter; // The center of the area that the camera can move in when targeting the Catcher.
    private Vector3 _cameraPosition; // The position the camera should be in. A separate global variable to account for OffsetCameraFromTarget() changing the target position each frame.
    private Coroutine _cameraMoveCoroutine;

    private float _defaultYValue; // temp fix

    private void Start()
    {
        _cameraCenter = transform.position;
    }

    public void FollowTarget(Transform target)
    {
        float rightCameraBorder = Camera.main.ViewportToWorldPoint(Vector3.one).x; // Rightmost point of the screen in world space

        float offsetMultiplier = Mathf.Clamp(target.position.x / rightCameraBorder, -1, 1);

        float cameraPosX = _cameraCenter.x + _maxMoveAlong * offsetMultiplier;
        _cameraPosition = new Vector3(cameraPosX, _cameraCenter.y, transform.position.z);

        // Directly set position if the camera isn't actively in motion
        if (_cameraMoveCoroutine == null)
            transform.position = _cameraPosition;
    }

    public void MoveToNewTarget(Transform target)
    {
        if (_cameraMoveCoroutine != null)
            StopCoroutine(_cameraMoveCoroutine);

        _cameraMoveCoroutine = StartCoroutine(MoveCameraOverTime(target.position, _moveTime));
    }
    private IEnumerator MoveCameraOverTime(Vector3 targetPosition, float moveTime)
    {
        float t = 0f;
        Vector3 startLocation = transform.position;
        _cameraPosition = new(targetPosition.x, targetPosition.y + _verticalOffset, transform.position.z);

        while (t < moveTime)
        {
            Vector3 newPos = Vector3.Lerp(startLocation, _cameraPosition, _moveCurve.Evaluate(t / moveTime));
            transform.position = newPos;

            t += Time.deltaTime;
            yield return null;
        }

        transform.position = _cameraPosition;
        _cameraMoveCoroutine = null;
    }
}
