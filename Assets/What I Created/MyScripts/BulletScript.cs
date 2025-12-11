using UnityEngine;

public class BulletScript : MonoBehaviour
{

    //public float bulletspeed = 4.0f;
    //deprecated; use unit bullet speed in the SO script instead. 



    public float bulletspeed;
    //received information of the bullet speed depending on different units shooting it from the turretshooting script.

    public float mybulletdamage;
    //received information of the shooter's bullet damage according to the SO instance. (same logic as bulletspeed)

    public GameObject targetenemy;
    //received information of the target enemy the bullet's supposed to be chasing from the turretshooting script.




    Vector3 lasttargetpos;
    //will receive info from the delegate about the enemy's last position
    //received from the enemyscript of the target enemy
    //actually received from the turretshooting script




    void Start()
    {
        if (targetenemy.GetComponent<IsEnemyNormal>() != null)
        {
            targetenemy.GetComponent<EnemyScript>().ondestroydelegate += targetenemyisdestroyed;
            //subscribe to the targetenemy gameobject's specific instance's enemyscript's delegate
            //this delegate will give information about the last position and if the enemy doesn't exist anymore
            //cuz it will invoke upon the destruction of that enemy instance. 
            //look at enemyscript for more sorry for confusing statements.
        }

        else if (targetenemy.GetComponent<IsBoss>() != null)
        {
            targetenemy.GetComponent<IsBoss>().ondestroydelegateforboss += targetenemyisdestroyed;
        }

    }



    void Update()
    {

        if (targetenemy != null)
        //if the target exists
        {
            transform.position = Vector2.MoveTowards(transform.position, targetenemy.transform.position, bulletspeed * Time.deltaTime);
            //if it's not destroyed, bullet move towards enemy
            //the destruction of bullet is handled by the enemy script
        }

        else if (targetenemy == null)
        //if the target doesn't exist
        {
            transform.position = Vector2.MoveTowards(transform.position, lasttargetpos, bulletspeed * Time.deltaTime);
            //if it's destroyed, move towards last enemy location

            if (Vector2.Distance(transform.position, lasttargetpos) <= 0)
            {
                Destroy(gameObject);
                //need to destroy manually if it reaches the last enemy location
            }

        }



    }


    void targetenemyisdestroyed(Vector3 receivedtargetlastpositioninfo)
    {

        lasttargetpos = receivedtargetlastpositioninfo;

    }


    void OnDisable()
    {
        if (targetenemy != null)//if the target exists
        {
            // if the target is a regular enemy
            if (targetenemy.GetComponent<IsEnemyNormal>() != null)
            {
                targetenemy.GetComponent<EnemyScript>().ondestroydelegate -= targetenemyisdestroyed;
            }

            //if the target is a boss

            else if (targetenemy.GetComponent<IsBoss>() != null)
            {
                targetenemy.GetComponent<IsBoss>().ondestroydelegateforboss -= targetenemyisdestroyed;
            }
            //boss ondestroy delegate
        }
    }


}



