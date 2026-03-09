using UnityEngine;

public class InfectionContact : MonoBehaviour
{
    HumanCharacter characterSelf;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 6 && characterSelf.IsZombie() == true)
        {
            HumanCharacter characterOther = collision.gameObject.GetComponent<HumanCharacter>();

            if (!characterOther.IsZombie())
            {
                characterOther.TurnIntoZombie();
                characterOther.ChangeBehavior(0);
                characterSelf.ChangeBehavior(0);
            }           
        }
    }

    void Awake()
    {
        characterSelf = GetComponent<HumanCharacter>();   
    }
}
