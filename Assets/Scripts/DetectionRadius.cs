using UnityEngine;

public class DetectionRadius : MonoBehaviour
{
    [SerializeField] float radius;

    GameObject objectSelf;
    HumanCharacter characterSelf;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 6 && collision.gameObject != objectSelf)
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

        void HumanBehavior()
        {
            HumanCharacter characterOther = collision.gameObject.GetComponent<HumanCharacter>();

            if (characterOther.GetBehavior() == 1 || characterOther.IsZombie() == true)
            {
                characterSelf.SetCharacterTransform(characterOther.transform);
                characterSelf.ChangeBehavior(1);
            }
        }

        void ZombieBehavior()
        {
            HumanCharacter characterOther = collision.gameObject.GetComponent<HumanCharacter>();

            if (characterOther.IsZombie() == false)
            {
                characterSelf.SetCharacterTransform(characterOther.transform);
                characterSelf.ChangeBehavior(1);
            }
        }
    }

    public void SetRadius(float newRadius)
    {
        GetComponent<CircleCollider2D>().radius = newRadius;
    }

    void Awake()
    {
        objectSelf = transform.parent.gameObject;
        characterSelf = objectSelf.GetComponent<HumanCharacter>();
        SetRadius(radius);
    }
}
