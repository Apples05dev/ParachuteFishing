using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class Catcher : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _accelRate = 10f;

    [Space(10)]
    [Tooltip("The minimum velocity for animating movement.")]
    [SerializeField] private float _animationVelocityMininum = 1f;

    private Rigidbody2D _rb;
    private Animator _animator;

    private float _xClampMin;
    private float _xClampMax;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();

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

        AnimateMovement(_rb.linearVelocity.x);
    }

    private void AnimateMovement(float velocity)
    {
        // flip the object if the velocity is negative (going left)
        if (velocity < -0.1)
            transform.rotation = Quaternion.Euler(0, 180, 0);
        // unflip the object otherwise
        else if (velocity > 0.1)
            transform.rotation = Quaternion.Euler(0, 0, 0);

        // if the object's velocity is high enough, change the animation.
        if (Mathf.Abs(velocity) > _animationVelocityMininum)
            _animator.SetBool("IsMoving", true);
        else
            _animator.SetBool("IsMoving", false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out FallingObject obj))
        {
            obj.Caught();
        }
    }
}
