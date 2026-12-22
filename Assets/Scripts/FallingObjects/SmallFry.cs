using UnityEngine;

public class SmallFry : FallingObject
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

    [SerializeField] private float _spawnWeight = 50f;
    [SerializeField] private int _pointValue = 2;

    [Space(10)]
    [SerializeField] private Vector2 _speed;

    [Tooltip("How much the object's speed can be randomized from its base speed.")]
    [SerializeField] private Vector2 _speedOffset;

    [Space(10)]
    [SerializeField] private float _spinSpeed = 200f;

    public override void OnStart()
    {
        base.OnStart();

        // Randomize Speed
        _speed = RandomizeViaOffset(_speed, _speedOffset);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        // Set position
        float posX = Mathf.Sin(Time.time * _speed.x) * MaxPosition;
        transform.position = new(posX, transform.position.y + _speed.y * Time.deltaTime, transform.position.z);

        AnimateSpin(_spinSpeed);
    }
}
