using System.Runtime.CompilerServices;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class NavigationAgent : MonoBehaviour
{
    [Header("Agent Configuration")]
    [SerializeField] float moveSpeed;

    Rigidbody2D rb; Transform movingTarget; Vector3 faceTarget; int movingTargetDirection;

    public void SetSpeed(float speed) // Set agent movement speed
    {
        moveSpeed = speed;
    }

    public void SetTarget(Vector3 target) // Set agent target to travel to
    {
        faceTarget = target;
    }

    public void SetMovingTarget(Transform target, int direction) // Set agent target to a movable objetive, mostly another character
    {
        movingTarget = target;
        movingTargetDirection = direction;
    }

    public void StopFollowingMovingTarget() // Unset agent target from a movable objevtive
    {
        movingTarget = null;
    }

    public float GetMovementSpeed() // Returns current movement speed
    {
        return moveSpeed;
    }

    public Transform GetMovingTarget() // Returns current moving target
    {
        return movingTarget;
    } 

    void UpdateMovingTargetPosition() // If agent has a movable target, keep updating its position
    {
        if (movingTarget != null)
        {
            faceTarget = movingTarget.position;
        }
    }

    void CharacterMovement() // Face agent to objective and move torwards it's direction
    {
        transform.up = faceTarget;

        if (transform.position != faceTarget)
        {
            rb.AddForce(transform.right * moveSpeed * Time.deltaTime);
            //rb.linearVelocity = -transform.right * moveSpeed * Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        UpdateMovingTargetPosition();

        CharacterMovement();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
}
