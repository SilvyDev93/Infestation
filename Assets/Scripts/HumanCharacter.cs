using System.Collections;
using UnityEngine;

public class HumanCharacter : MonoBehaviour
{
    [Header("Wander Movement")]
    [SerializeField] float xPositionLimit;
    [SerializeField] float yPositionLimit;

    [Header("Behavior Configuration")]
    [SerializeField] float behaviorRefreshTime;

    [Header("Collision Control")]
    [SerializeField] LayerMask excludedZombieLayers;

    int characterBehavior;
    bool isZombie;

    NavigationAgent navAgent;
    DetectionRadius detectionRadius;
    Transform characterTransform;

    IEnumerator CharacterBehavior() // Act according to current behavior and if it is a Zombie or not
    {
        switch (characterBehavior)
        {
            case 0:
                Wander();
                break;

            case 1:
                SecondBehavior();
                break;
        }

        switch (characterBehavior)
        {
            case 0:
                yield return new WaitForSeconds(behaviorRefreshTime);
                StartCoroutine(CharacterBehavior());
                break;

            case 1:
                break;
        }

        void Wander() // Set position target at a random position inside the playable scene when current behavior is 0
        {
            if (characterBehavior == 0)
            {
                navAgent.StopFollowingMovingTarget();
                StopCoroutine(CharacterBehavior());
                navAgent.SetTarget(new Vector3(Random.Range(-xPositionLimit, xPositionLimit), Random.Range(-yPositionLimit, yPositionLimit), 0));
            }           
        }

        void SecondBehavior() // Action to realize when current behavior is 1, either Flee or Chase if current character is a Zombie or not
        {
            switch (isZombie)
            {
                case false:
                    Flee();
                    break;

                case true:
                    Chase();
                    break;
            }
        }

        void Flee() // If the character is a Human, flee from danger
        {
            navAgent.SetMovingTarget(characterTransform, -1);
        }

        void Chase() // If the character is a Zombie, chase after prey
        {
            navAgent.SetMovingTarget(characterTransform, 1);
        }
    }

    public void ChangeBehavior(int newBehavior) // Change current character behavior, stop any behavior 0 resets
    {
        characterBehavior = newBehavior;
        StopCoroutine(CharacterBehavior());
        StartCoroutine(CharacterBehavior());
    }

    public void TurnIntoZombie() // Turn this character into a Zombie, increase it's speed and detection radius and change behavior
    {
        if (!IsZombie())
        {
            isZombie = true;
            GetComponent<SpriteRenderer>().color = Color.green;
            GetComponent<Rigidbody2D>().excludeLayers = excludedZombieLayers;
            navAgent.SetSpeed(navAgent.GetMovementSpeed() + 40);
            navAgent.StopFollowingMovingTarget();
            gameObject.layer = 7;        
            detectionRadius.SetRadius(10);
            StopCoroutine(CharacterBehavior());
            ChangeBehavior(0);         
        }
    }

    public void SetCharacterTransform(Transform newCharacterTransform)
    {
        characterTransform = newCharacterTransform;
    }

    public bool IsZombie() // Returns true if character is Zombie, returns false otherwise
    {
        return isZombie;
    }

    public int GetBehavior() // Returns the current character behavior
    {
        return characterBehavior;
    }

    void PositionClamp() // Limit the character position inside the playable area limits
    {
        Vector3 charPos = transform.position;

        charPos.x = Mathf.Clamp(charPos.x, -xPositionLimit, xPositionLimit);
        charPos.y = Mathf.Clamp(charPos.y, -yPositionLimit, yPositionLimit);

        transform.position = charPos;
    }

    void Update()
    {
        PositionClamp();
    }

    void Awake()
    {
        navAgent = GetComponent<NavigationAgent>();
        detectionRadius = transform.GetChild(0).GetComponent<DetectionRadius>();
        StartCoroutine(CharacterBehavior());
    }
}
