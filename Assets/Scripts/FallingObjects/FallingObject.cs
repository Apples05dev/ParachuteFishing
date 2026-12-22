using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public virtual float SpawnWeight { get; protected set; } // The higher the number, the higher the chance of spawning this object when generating a list of objects to spawn.
    public virtual int PointValue { get; protected set; }

    public float MaxPosition { get; protected set; } // how far the object can move left and right, assuming the middle is 0.
    public float BottomThreshold { get; protected set; } // Threshold for when the object has reached the bottom of the screen.


    public virtual void OnStart()
    {
        // Get screen edges
        Vector2 bottomRightOfScreenInWorld = Camera.main.ViewportToWorldPoint(Vector2.right);
        MaxPosition = bottomRightOfScreenInWorld.x - transform.localScale.x / 2;
        BottomThreshold = bottomRightOfScreenInWorld.y;
    }

    public virtual void OnUpdate()
    {
        CheckBottom(transform.position.y, transform.localScale.y);
    }

    public virtual void OnExit()
    {

    }

    public virtual void Caught()
    {
        GameManager.Instance.Points += PointValue;
        GameManager.Instance.TryRemoveObject(this);
    }

    protected virtual void AnimateSpin(float speed)
    {
        transform.Rotate(0, 0, speed * Time.deltaTime);
    }

    protected virtual void CheckBottom(float posY, float localScaleY)
    {
        // Since this method is called every frame, only continue if the object is below the maximum y value. LocalScale isn't divided by 2 to add a bit of extra wiggle-room.
        if (posY + localScaleY > BottomThreshold)
            return;

        Debug.Log(transform.position.y + " / " + BottomThreshold);

        GameManager.Instance.TryRemoveObject(this);
    }

    protected Vector2 RandomizeViaOffset(Vector2 value, Vector2 offset)
    {
        float speedX = RandomizeViaOffset(value.x, offset.x);
        speedX = Random.Range(0, 2) == 1 ? -speedX : speedX; // 1 in 2 chance to invert the horizontal speed.
        float speedY = -Mathf.Abs(RandomizeViaOffset(value.y, offset.y)); // forced negative since the vertical movement must always go down.

        return new Vector2(speedX, speedY);
    }
    protected float RandomizeViaOffset(float value, float offset)
    {
        return Random.Range(value - offset, value + offset);
    }
}
