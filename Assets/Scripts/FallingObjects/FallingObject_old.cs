using UnityEngine;

public class FallingObject_old : MonoBehaviour
{
    [Tooltip("The higher the number, the higher the chance of spawning this object when generating a list of objects to spawn.")]
    public float SpawnWeight;
    [SerializeField] private int _pointValue;

    // minimum & maximum values for random speed
    [SerializeField] private Vector2 _minSpeed;
    [SerializeField] private Vector2 _maxSpeed;

    private Vector2 _speed; // how fast the object moves
    private Vector2 _clampMin; // minimum x and y values based on screen size
    private Vector2 _clampMax; // maximum x and y values based on screen size

    [Space(10)]
    [SerializeField] private bool _animateSpin = true;
    [SerializeField] private float _spinSpeed = -2f;

    private void Start()
    {
        // Get screen edges
        _clampMin = Camera.main.ViewportToWorldPoint(new(0, 1));
        _clampMax = Camera.main.ViewportToWorldPoint(new(1, 0));

        // Randomize Speed
        float speedX = Random.Range(_minSpeed.x, _maxSpeed.x);
        float speedY = -Mathf.Abs(Random.Range(_minSpeed.y, _maxSpeed.y)); // inverted since the vertical movement must always go down.
        _speed = new(speedX, speedY);
    }

    void Update()
    {
        CalculateSpeed(transform.position.x, transform.localScale.x);

        // set position based on speed
        transform.position = new Vector2(transform.position.x, transform.position.y) + _speed * Time.deltaTime;

        CheckBottom(transform.position.y);

        if (_animateSpin)
            AnimateSpin(_spinSpeed);
    }

    private void CalculateSpeed(float posX, float sizeX)
    {
        float speedX = _speed.x;

        if (posX - sizeX / 2 <= _clampMin.x)
            speedX = Mathf.Abs(speedX); // set speed to positive value = go right
        else if (posX + sizeX / 2 >= _clampMax.x)
            speedX = -Mathf.Abs(speedX); // set speed to negative value = go left

        _speed = new(speedX, _speed.y);
    }

    private void CheckBottom(float posY)
    {
        // Since this method is called every frame, only continue if the object is below the maximum y value. LocalScale isn't divided by 2 to add a bit of extra wiggle-room.
        if (posY + transform.localScale.y > _clampMax.y)
            return;

        // GameManager.Instance.TryRemoveObject(gameObject);
    }

    private void AnimateSpin(float speed)
    {
        transform.Rotate(0, 0, speed * Time.deltaTime);
    }

    public void Caught()
    {
        // Debug.Log("Caught: " + gameObject.name);
        GameManager.Instance.Points += _pointValue;
        // GameManager.Instance.TryRemoveObject(gameObject);
    }
}
