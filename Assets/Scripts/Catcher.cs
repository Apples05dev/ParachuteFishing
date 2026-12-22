using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Catcher : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _accelRate = 10f;

    [Header("Jump")]
    [SerializeField] private float _jumpForce = 160f;
    [SerializeField] private float _fallForce = 125f;
    [SerializeField] private float _jumpTime = 0.15f;

    [Space(10)]
    [Tooltip("The minimum velocity for animating movement.")]
    [SerializeField] private float _animationVelocityMininum = 1f;

    private Rigidbody2D _rb;
    private Animator _animator;

    // Movement
    private float _xClampMin;
    private float _xClampMax;

    // Jump
    private float _jumpTimeProgress = 0f;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        // _animator = GetComponent<Animator>();

        // Get horizontal screen edges
        _xClampMin = Camera.main.ViewportToWorldPoint(new(0, 0)).x + transform.localScale.x / 2;
        _xClampMax = Camera.main.ViewportToWorldPoint(new(1, 0)).x - transform.localScale.x / 2;
    }

    public void Move(float input)
    {
        // Calculate speed relative to input (axis from -1 to 1)
        float targetSpeed = input * _moveSpeed;

        // calculate the difference between the target speed and current velocity and multiply it by the acceleration rate.
        float speedDiff = targetSpeed - _rb.linearVelocityX;
        float movement = speedDiff * _accelRate;

        // Add the calculated force to the player, making them move.
        _rb.AddForce(movement * Vector2.right, ForceMode2D.Force);

        // Clamp the player position
        float newPosX = Mathf.Clamp(transform.position.x, _xClampMin, _xClampMax);
        transform.position = new(newPosX, transform.position.y);

        // AnimateMovement(_rb.linearVelocity.x);
    }

    public void Jump(bool isPressed)
    {
        Vector2 force = Vector2.zero;
        ForceMode2D forceMode = ForceMode2D.Force;

        if (isPressed && _jumpTimeProgress < _jumpTime)
        {
            force = Vector2.up * _jumpForce;
            _jumpTimeProgress += Time.deltaTime;
        }
        else if (Mathf.Abs(_rb.linearVelocityY) > 0)
        {
            force = Vector2.down * _fallForce;
        }
        else if (!isPressed)
            _jumpTimeProgress = 0;

        _rb.AddForce(force, forceMode);
    }

    private void AnimateMovement(float velocity)
    {
        // flip the object if the velocity is negative (going left), unflip the object otherwise.
        if (velocity < -0.1)
            transform.rotation = Quaternion.Euler(0, 180, 0);
        else if (velocity > 0.1)
            transform.rotation = Quaternion.Euler(0, 0, 0);

        _animator.SetBool("IsMoving", Mathf.Abs(velocity) > _animationVelocityMininum);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out FallingObject obj))
        {
            obj.Caught();
        }
    }
}
