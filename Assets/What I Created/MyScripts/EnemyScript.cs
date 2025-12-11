using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    public delegate void ondestroydelegatetype(Vector3 qweqwe);

    public event ondestroydelegatetype ondestroydelegate;




    //for taking dmg
    
    public float enemymaxhealth = 5.0f;
    //maxhealth also changed by the enemyspawner script every round

    public float enemycurrenthealth;
    //gets its value set up in the start()


    public float enemydefense = 0f;

    public HealthBarScript myhealthbarscript;
    //reference to health bar script attached to health bar fill gameobject in the canvas in the child of the enemy


    

    //for moving
    public float enemymovespeed = 5.0f;
    //speed per second (not per frame cuz we correct it down below)


    private GameObject mywaypointsparent;
    private Transform[] mywaypoints;
    private int currentwaypointindex = 0;



    [SerializeField] private GameObject minimapiconcanvasenemy;




    void OnTriggerEnter2D(Collider2D other) //runs when unity physics update detects a collision
    {
        //so the above code explained: whatever happens with the collision is dealt with the class oncollisionenter2d
        //and I can name the variable that stores the collision data.

        if (other.GetComponent<IsBullet>() != null)
        {
            //so the collision variable.gameobject just means the thing that collided with the object. when you want to refer to yourself just write gameobject.

            enemycurrenthealth -= other.GetComponent<BulletScript>().mybulletdamage;
            //take away health amount equal to the damage


            Destroy(other.gameObject);


            // Debug.Log("remaining health : " + enemycurrenthealth);
            // //check enemy health in the log lolz


            if (enemycurrenthealth <= 0)
            {
                Destroy(gameObject);
            }

            else
            {
                myhealthbarscript.changehealthbar(enemycurrenthealth, enemymaxhealth);
            }

        }


        // hey buddy so if you're wondering how the fuck this oncollisionenter2d works even though it's not in start() or update() functions, 
        // unity is constantly checking for physics events like collisions 
        // and when it detects a collision it automatically runs the oncollisionenter2d method once. 
        // so yeah when it detects a collision it automatically runs this code above
        // if you used the update() instead and wrote something like "if (collision()) then do something" you would be manually checking for collision every single frame
        // but that would be redundant since unity's basic physics check is naturally running every fixed time interval
        // that's actually the difference between fixed update and update -- 
        // fixed update checks for physics update every fixed time interval and update checks for anything every single frame
        // so yeah when unity checks a collision while it runs its physics check it automatically runs things like oncollisionenter2d so
        // that's how this code is working even when it's not in update()
        // hope this helps bro keep up the good work lol 




    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        enemycurrenthealth = enemymaxhealth;
        //initialize the current health



        mywaypointsparent = GameObject.Find("WayPoints");



        mywaypoints = mywaypointsparent.GetComponentsInChildren<Transform>();
        //get all Transforms of components of mywaypointparent (including the parent)


        mywaypoints = System.Array.FindAll(mywaypoints, zxcvzxcv => zxcvzxcv != mywaypointsparent.transform);
        //so update my waypoints to a new waypoint that does not include the parent waypoints transform
        //so this basically works like this
        //so system.array just means the array function that's used in the c# system.array class
        // and then system.array.FINDALL returns a new array that satisfies these conditions:
        //first paramter: the array that I'm gonna use as my base
        //second parameter: the conditions that's gonna have to be satisfied for the new array
        //the second parameter is a lambda
        //the lambda just means each component(zxcvzxcv) in the base array must satisfy(=>) the condition (zxcvzxcv != mywaypointsparent.transform) 
        


        GameObject minimapicon = Instantiate(minimapiconcanvasenemy, gameObject.transform);//create a minimap icon (green square) for each unit and make it a child of this gameobject
        Vector3 parentscale = gameObject.transform.lossyScale; //lossy scale is just the final scale.
        minimapicon.transform.localScale = new Vector3(1 / parentscale.x, 1 / parentscale.y, 1 / parentscale.z);



    }

    // Update is called once per frame
    void Update()
    {
        Transform targetwaypoint = mywaypoints[currentwaypointindex];
        //so the first targetwaypoint will be mywaypoints[0] which is the first element of mywaypoints
        
        transform.position = Vector2.MoveTowards(transform.position, targetwaypoint.position, enemymovespeed * Time.deltaTime);
        //yeah so movetowards just basically returns a vector that goes in that direction for a small amount

        //maxdistancedelta is the max of distance change every time the function is executed which is speed per frame (cuz it runs once per frame)

        //and this will happen every frame so the object will keep moving lol ez
        //the speed is called maximum distance delta or whatever but it just means the maximum change of distance (per frame) so basically speed
        //multiply time.deltatime for dividng the frames so that it will have a set speed in 1 second.

        if (Vector2.Distance(transform.position, targetwaypoint.position) <= 0)
        {
            currentwaypointindex = (currentwaypointindex + 1) % mywaypoints.Length;
            //just a fancy bullshit way of saying 4 equals 0 and 5 equals 1 and so on
        }

        

    }


    void OnDestroy()
    {
        //so gonna try to send signal that the gameobject's been destroyed, and uh yeah this is mainly for 
        //the bullet script for now, cuz I want the bullets to keep following the gameobject even after it's destroyed 
        //so yeah lets goo 

        ondestroydelegate?.Invoke(transform.position);
        //stores info about the last transform.position when the object was destroyed
        //mainly to pass to bulletscript


    }

}




////IMPORTANT: THOUGHT FOR THE FUTURE
///TRY TO PUT THE WAYPOINTS AS A PUBLIC VARIABLE SO IT SHOWS UP ON THE INSEPCTOR
///THIS WAY YOU'RE DOING RIGHT NOW IF THE NAME OF THE WAYPOINT CHANGES EVERYTHING'S GONE LOL
///SO TRY TO JUST ATTACH IT IN THE INSPECTOR WINDOW