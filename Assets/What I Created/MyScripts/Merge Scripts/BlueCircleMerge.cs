using System;
using UnityEngine;

public class BlueCircleMerge : MonoBehaviour
{

    public GameObject sphereturretprefab;

    public GameObject swimmingpoolprefab;

    private GameObject turretspawnpoint;

    public Action mybluecircleupdatedelegate;
    //delegate is basically just a variable for functions








    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionforbluecircle;
        //subscribe to the event that tells you which object was focused

        mybluecircleupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        mybluecircleupdatedelegate();
    }



    public void notactivatedfunction()
    {
        //nothing
    }

    public void activatedfunction() //happens when the selected unit is this unit
    {

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Qmerge();
        }

        if (Input.GetKeyDown(KeyCode.W))
        {

        }

        if (Input.GetKeyDown(KeyCode.E))
        {

        }

        if (Input.GetKeyDown(KeyCode.R))
        {

        }


    }

    public void Qmerge()
    {
        IsBlueCircle[] mybluecirclesarray = FindObjectsByType<IsBlueCircle>(FindObjectsSortMode.None);

        if (mybluecirclesarray.Length >= 2)
        {
            for (int i = 0; i < 2; i++)
            {
                Destroy(mybluecirclesarray[i].gameObject);
            }

            Instantiate(swimmingpoolprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }


    }
    




    public void focusedunitreceiverfunctionforbluecircle(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            mybluecircleupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            mybluecircleupdatedelegate = notactivatedfunction;
        }

        //if this gameobject was literally the one that was selected
        //then this gameobject instance is literally gonna handle the merge
    }


    void OnDisable()
    //cleanup if you don't erase delegate subscription, you will get error cuz
    // the next time you try to access the delegate, you will be trying to access a nonexistent function
    //cuz you didn't unsubscribe these functions from the delegate. 
    {
        UnitSelection unitselectionscriptinstance = FindAnyObjectByType<UnitSelection>();
        if (unitselectionscriptinstance != null)
        {
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionforbluecircle;
            //unsubscribe on destroy
        }

    }

    

    //so apparently you have to do ondisable instead of ondestroy because 
    //well basically it doesn't matter for this case but
    //if you destroy everything on the screen at once for example
    //then everything would be disabled first and then destroyed
    //so everything would be disabled on the same frame, and then destroyed in the next frame.
    //so then the thing is,

    //if you do ondestroy, then if the unitselection script attached to gamemanager was destroyed before this script,
    //then you can't access the unit script, so you can't unsubscribe from it
    //so you'll get an error. nullreference exception to be exact.

    //however, if you do this ondisable, you can still unsubscribe or refer to other scripts cuz they 
    //still exist, they are not destroyed, but the parent gameobjects are just disabled.

    //so it's basically safer in the case that they're all destroyed at the same time

    //if the unitselection object is destroyed like before this object, then it doesn't matter and should cause error anyways.




}






//explanation - take information from the unitselection script, this will contain the focused gameobject
//this is done by subscribing to the event in unitselection script
//the event invokes when you focus a unit
//then when it invokes, it triggers the focusedunitreceiverfunctionforbluecircle which was subscribed to the event(delegate)
//then when it triggers, it basically changes the updatedelegate to activated function if the focused unit was this script's parent unit
//if the focused unit was not the parent of this script, then the 
//updatedelegate will be notactivatedfunction, which does nothing
//so you don't have to constantly check for the focused unit in the update(), instead
//you just receive info when the focused unit is updated
//and when this particular unit is selected, THEN you can do the merge function in the update()

//so basically this script is the only thing that's responsible for the merge process.
//this is because this prevents multiple merges happening at once. 
//so then you have the merge function, which checks for key presses and then 
//elimintes the units required for merge and instantiates the higher unit. 



