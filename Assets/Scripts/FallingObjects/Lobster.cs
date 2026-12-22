using UnityEngine;

public class Lobster : FallingObject
{
    public override float SpawnWeight
    {
        get { return _spawnWeight; }
        protected set { _spawnWeight = value; }
    }
    public override int PointValue
    {
        get { return _pointValue; }
        protected set { _pointValue = value; }
    }

    [SerializeField] private float _spawnWeight = 20f;
    [SerializeField] private int _pointValue = 4;

    [Space(10)]
    [SerializeField] private Vector2 _speed;

    [Tooltip("How much the object's speed can be randomized from its base speed.")]
    [SerializeField] private Vector2 _speedOffset;

    [Space(5)]
    [Tooltip("Value/speed of the second movement sine wave.")]
    [SerializeField] private float _sinMult = 4f;

    [Space(10)]
    [SerializeField] private float _spinSpeed = -600f;

    public override void OnStart()
    {
        base.OnStart();

        // Randomize (base) Speed
        _speed = RandomizeViaOffset(_speed, _speedOffset);

        // Randomize additional speeds
        _sinMult = RandomizeViaOffset(_sinMult, _speedOffset.x);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        // Set position
        float posX = Mathf.Sin(Time.time * _speed.x) * Mathf.Sin(Time.time * _sinMult) * MaxPosition;
        transform.position = new(posX, transform.position.y + _speed.y * Time.deltaTime, transform.position.z);

        AnimateSpin(_spinSpeed);
    }
}
