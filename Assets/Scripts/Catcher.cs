using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Catcher : MonoBehaviour
{
    private Rigidbody2D _rb;

    [SerializeField] private float _speed;
    [SerializeField] private float _accelRate;

    private float _xClampMin;
    private float _xClampMax;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        // Get horizontal screen edges
        _xClampMin = Camera.main.ViewportToWorldPoint(new(0, 0)).x + transform.localScale.x / 2;
        _xClampMax = Camera.main.ViewportToWorldPoint(new(1, 0)).x - transform.localScale.x / 2;
    }

    public void Move(float input)
    {
        // Calculate speed relative to input (axis from -1 to 1)
        float targetSpeed = input * _speed;

        float currentAccelRate = _accelRate;

        // calculate the difference between the target speed and current velocity and multiply it by the acceleration rate.
        float speedDiff = targetSpeed - _rb.linearVelocityX;
        float movement = speedDiff * currentAccelRate;

        // Add the calculated force to the player, making them move.
        _rb.AddForce(movement * Vector2.right, ForceMode2D.Force);

        // Clamp the player position
        float newPosX = Mathf.Clamp(transform.position.x, _xClampMin, _xClampMax);
        transform.position = new(newPosX, transform.position.y);
    }
}
