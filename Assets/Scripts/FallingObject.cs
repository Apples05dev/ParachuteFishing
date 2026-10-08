using UnityEngine;

public class FallingObject : MonoBehaviour
{
    [SerializeField] private Vector2 _minSpeed;
    [SerializeField] private Vector2 _maxSpeed;

    private Vector2 _speed;

    private float _xClampMin;
    private float _xClampMax;

    private void Start()
    {
        // Get horizontal screen edges
        _xClampMin = Camera.main.ViewportToWorldPoint(new(0, 0)).x;
        _xClampMax = Camera.main.ViewportToWorldPoint(new(1, 0)).x;

        // Randomize Speed
        float speedX = Random.Range(_minSpeed.x, _maxSpeed.x);
        float speedY = -Mathf.Abs(Random.Range(_minSpeed.y, _maxSpeed.y)); // inverted since the vertical movement must always go down.
        _speed = new(speedX, speedY);
    }

    void Update()
    {
        CalculateSpeed(transform.position.x, transform.localScale.x);
        transform.position = new Vector2(transform.position.x, transform.position.y) + _speed * Time.deltaTime;
    }

    private void CalculateSpeed(float posX, float sizeX)
    {
        float speedX = _speed.x;

        if (posX - sizeX / 2 <= _xClampMin)
            speedX = Mathf.Abs(speedX); // set speed to positive value = go right
        else if (posX + sizeX / 2 >= _xClampMax)
            speedX = -Mathf.Abs(speedX); // set speed to negative value = go left

        _speed = new(speedX, _speed.y);
    }
}
