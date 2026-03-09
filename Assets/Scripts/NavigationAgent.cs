using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class NavigationAgent : MonoBehaviour
{
    public float moveSpeed;
    
    Transform movingTarget;
    int movingTargetDirection;

    Vector3 faceTarget;

    Rigidbody2D rb;

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }

    public void SetTarget(Vector3 target)
    {
        faceTarget = target;
    }

    public void SetMovingTarget(Transform target, int direction)
    {
        movingTarget = target;
        movingTargetDirection = direction;
    }

    public void StopFollowingMovingTarget()
    {
        movingTarget = null;
    }

    void FixedUpdate()
    {
        if (movingTarget != null)
        {
            faceTarget = movingTarget.position;
        }

        transform.up = faceTarget;

        if (transform.position != faceTarget)
        {
            rb.linearVelocity = transform.up * moveSpeed * Time.deltaTime;
            //rb.AddForce(transform.up * moveSpeed * Time.deltaTime, ForceMode2D.Impulse);
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
}
