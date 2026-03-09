using UnityEngine;

public class ZombieClickInfection : MonoBehaviour
{
    bool alreadyInfected;

    void OnClickRaycastShoot()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && !alreadyInfected)
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

            try
            {
                hit.transform.SendMessage("TurnIntoZombie");
                alreadyInfected = true;
            }
            catch { }
        }
    }

    void Update()
    {
        OnClickRaycastShoot();
    }
}
