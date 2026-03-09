using System.Collections;
using UnityEngine;

public class HumanCharacter : MonoBehaviour
{
    [Header("Wander Movement")]
    [SerializeField] float xPositionLimit;
    [SerializeField] float yPositionLimit;

    [Header("Behavior Configuration")]
    [SerializeField] float behaviorRefreshTime;

    int characterBehavior;
    bool isZombie;

    NavigationAgent navAgent;
    DetectionRadius detectionRadius;
    Transform characterTransform;

    IEnumerator CharacterBehavior()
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
                Debug.Log("Reset Behavior");
                break;

            case 1:
                break;
        }

        void Wander()
        {
            if (characterBehavior == 0)
            {
                navAgent.StopFollowingMovingTarget();
                navAgent.SetTarget(new Vector3(Random.Range(-xPositionLimit, xPositionLimit), Random.Range(-yPositionLimit, yPositionLimit), 0));
            }           
        }

        void SecondBehavior()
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

        void Flee()
        {
            navAgent.SetMovingTarget(characterTransform, -1);
            //Debug.Log("Flee");
        }

        void Chase()
        {
            navAgent.SetMovingTarget(characterTransform, 1);
            Debug.Log(gameObject.name + " is in chase");
        }
    }

    public void ChangeBehavior(int newBehavior)
    {
        characterBehavior = newBehavior;
        StopCoroutine(CharacterBehavior());
        StartCoroutine(CharacterBehavior());
    }

    public void TurnIntoZombie()
    {
        if (!IsZombie())
        {
            GetComponent<SpriteRenderer>().color = Color.green;
            isZombie = true;
            navAgent.SetSpeed(navAgent.moveSpeed + 40);
            detectionRadius.SetRadius(10);
        }
    }

    public void SetCharacterTransform(Transform newCharacterTransform)
    {
        characterTransform = newCharacterTransform;
    }

    public bool IsZombie()
    {
        return isZombie;
    }

    public int GetBehavior()
    {
        return characterBehavior;
    }

    void PositionClamp()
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
