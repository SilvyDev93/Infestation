using UnityEngine;

public class InfectionContact : MonoBehaviour
{
    HumanCharacter characterSelf;

    void OnCollisionEnter2D(Collision2D collision) // If this character makes contact with a Human while being a Zombie, infect the collided character too
    {
        if (collision.gameObject.layer == 6 && characterSelf.IsZombie() == true)
        {
            HumanCharacter characterOther = collision.gameObject.GetComponent<HumanCharacter>();

            if (!characterOther.IsZombie())
            {
                characterOther.TurnIntoZombie();
            }           
        }
    }

    void Awake()
    {
        characterSelf = GetComponent<HumanCharacter>();   
    }
}
