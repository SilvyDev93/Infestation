using UnityEngine;

public class DetectionRadius : MonoBehaviour
{
    [Header("Radius Configuration")]
    [SerializeField] float radius;

    GameObject objectSelf;
    HumanCharacter characterSelf;
    NavigationAgent characterAgent;

    void OnTriggerEnter2D(Collider2D collision) // Get character behavior and infection status, act accordingly
    {
        if (collision.gameObject.layer == 6 || collision.gameObject.layer == 7)
        {
            if (collision.gameObject != objectSelf)
            {
                switch (characterSelf.IsZombie())
                {
                    case false:
                        HumanBehavior();
                        break;

                    case true:
                        ZombieBehavior();
                        break;
                }
            }            
        }

        void HumanBehavior() // If this character is a Human, flee if detected character is also fleeing or is a Zombie
        {
            HumanCharacter characterOther = collision.gameObject.GetComponent<HumanCharacter>();

            if (characterOther.GetBehavior() == 1 || characterOther.IsZombie() == true)
            {
                if (characterAgent.GetMovingTarget() == null)
                {
                    characterSelf.SetCharacterTransform(characterOther.transform);
                    characterSelf.ChangeBehavior(1);
                }              
            }
        }

        void ZombieBehavior() // If this character is a Zombie, chase after the detected character if it isn't a Zombie
        {
            HumanCharacter characterOther = collision.gameObject.GetComponent<HumanCharacter>();

            if (characterOther.IsZombie() == false)
            {
                if (characterAgent.GetMovingTarget() == null)
                {
                    characterSelf.SetCharacterTransform(characterOther.transform);
                    characterSelf.ChangeBehavior(1);
                }              
            }
        }
    }

    public void SetRadius(float newRadius) // Public method to set the detected radius, used on Awake and when the character is turned into a Zombie
    {
        GetComponent<CircleCollider2D>().radius = newRadius;
    }

    void Awake()
    {
        objectSelf = transform.parent.gameObject;
        characterSelf = objectSelf.GetComponent<HumanCharacter>();
        characterAgent = objectSelf.GetComponent<NavigationAgent>();
        SetRadius(radius);
    }
}
