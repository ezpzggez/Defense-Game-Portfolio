using System.Collections.Generic;
using UnityEngine;

public class TurretShooting : MonoBehaviour

{
    public UnitInfoScriptableObjectScript unitinfoSOInstance;

    public Transform myshootingpoint;
    //this is set as a child of the object so that it follows the object's position and always positions itself a relative distance away from that position


    private float timesincelastshot = 0f;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {


        timesincelastshot = timesincelastshot + Time.deltaTime;

        if (timesincelastshot >= unitinfoSOInstance.unitshootinterval)
        {
            Shoot();
        }


        
    }

    void Shoot()
    {

        Collider2D[] collidersnearby = Physics2D.OverlapCircleAll(transform.position, unitinfoSOInstance.unitrange);

        List<Collider2D> enemycolliderlist = new List<Collider2D>();

        foreach (Collider2D collider in collidersnearby)
        {
            if (collider.CompareTag("EnemyTag") || collider.CompareTag("BossTag"))
            {
                enemycolliderlist.Add(collider);
            }
        }

        if (enemycolliderlist.Count > 0)
            {

                GameObject mybulletinstance = Instantiate(unitinfoSOInstance.unitbulletprefab, myshootingpoint.position, myshootingpoint.rotation);
                //only instantiate when an enemy exists, so doesn't automatically shoot. 


                GameObject mytargetenemy = enemycolliderlist[0].gameObject;
                //the target is set to the first one of the enemy collider array's gameobject.
                //the target could be changed in the future. (ex)to the closest one)

                BulletScript bulletinstancebulletscript = mybulletinstance.GetComponent<BulletScript>();



                bulletinstancebulletscript.targetenemy = mytargetenemy;
                //give info about target enemy to the created bullet instance

                bulletinstancebulletscript.bulletspeed = unitinfoSOInstance.unitbulletspeed;
                //give info about the bullet speed to the created bullet instance
                //the bullet speed is gathered from another script attached to the same gameobject, which is 
                //the unit script, and the unit script has SO script instance 
                //that is all different for all prefabs
                //so I guess this value will be different for all types of prefabs.

                bulletinstancebulletscript.mybulletdamage = unitinfoSOInstance.unitdamage;


                timesincelastshot = 0;
                //if shoot = timer set to 0 to count again
                //if didn't shoot = always be ready to shoot 


            }

        //so else, if array's length == 0, and I didn't find any enemies nearby,
        //then I didn't shoot, so then the timer doesn't have to be set to 0 so that 
        //it would always be searching and ready to shoot just in case something comes nearby. yeah?
        //so if it didn't shoot it would be searching every frame, but 
        //if it did shoot, it would take a few seconds (unit's shoot interval) off until it searched and shot again.
        
        //so I guess continuous shooting will take less cpu energy.



    }

    //the shoot function will execute every few seconds, depending on the unit's shootinterval in SO.
    //this way the shoot function doesn't have to execute every frame, making the code much more efficient.
    //when it executes it finds the array of colliders within a circle range of the unit
    //and then if it didn't find anything, don't do anything
    //and if it found something, it picks something(could be the closest in future patches)
    //and then it instantiates a bullet, and passes the target enemy it picked to the instantiated bullet
    //this way the bullets have a set target

    //so basically check for enemy, instantiate a bullet and pass on the enemy info to the bullet

    //the rest of the bullet following mechanics will be handled in the bullet script.
    


}








//this script just checks if a given time has passed and if it has, creates a bullet prefab at the shootingpoint transform every frame.
//the bullet doesn't do anything: the bullet's movement is controlled by the bullet script.
