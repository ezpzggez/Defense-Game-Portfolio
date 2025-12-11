using System;
using UnityEngine;

public class CircleMerge : MonoBehaviour
{

    //THIS SCRIPT HANDLES THE ACTUAL MERGE FUNCTIONS AND THE PRESS KEY TO MERGE

    public GameObject bluecircleprefab;

    public GameObject redcircleprefab;

    public GameObject greencircleprefab;

    private GameObject turretspawnpoint;

    public Action mycircleupdatedelegate;
    //delegate is basically just a variable for functions




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionforcircle;
        //subscribe to the event that tells you which object was focused

        mycircleupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        mycircleupdatedelegate();
    }

    public void notactivatedfunction()
    {

    }

    public void activatedfunction()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Qmerge();
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            Wmerge();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            Emerge();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {

        }
    }

        public void focusedunitreceiverfunctionforcircle(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            mycircleupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            mycircleupdatedelegate = notactivatedfunction;
        }

        //if this gameobject was literally the one that was selected
        //then this gameobject instance is literally gonna handle the merge
    }

    public void Qmerge()
    {
        IsCircle[] mycirclesarray = FindObjectsByType<IsCircle>(FindObjectsSortMode.None);
        IsRedColor[] myredcolorarray = FindObjectsByType<IsRedColor>(FindObjectsSortMode.None);

        if ((mycirclesarray.Length >= 1) && (myredcolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mycirclesarray[i].gameObject);
                //destroy is delayed to the end of the frame, and 
                //that's why all the other logic in this function works, even when the gameobject is said to be destroyed. 
                //also ondisable() works immediately after this, and then the rest of this function's code
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(myredcolorarray[i].gameObject);
            }

            Instantiate(redcircleprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
            //just tweak the spawn point a little bit to avoid stacking 
        }
    }


    public void Wmerge()
    {
        IsCircle[] mycirclesarray = FindObjectsByType<IsCircle>(FindObjectsSortMode.None);
        IsGreenColor[] mygreencolorarray = FindObjectsByType<IsGreenColor>(FindObjectsSortMode.None);

        if ((mycirclesarray.Length >= 1) && (mygreencolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mycirclesarray[i].gameObject);
                //destroy is delayed to the end of the frame, and 
                //that's why all the other logic in this function works, even when the gameobject is said to be destroyed. 
                //also ondisable() works immediately after this, and then the rest of this function's code
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(mygreencolorarray[i].gameObject);
            }

            Instantiate(greencircleprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
            //just tweak the spawn point a little bit to avoid stacking 
        }
        //UnitSelection unitselectionscript = FindAnyObjectByType<UnitSelection>();
        //unitselectionscript.StartCoroutine(unitselectionscript.RecalculateSelectionCoroutine());
    }

    public void Emerge()
    {
        IsCircle[] mycirclesarray = FindObjectsByType<IsCircle>(FindObjectsSortMode.None);
        IsBlueColor[] mybluecolorarray = FindObjectsByType<IsBlueColor>(FindObjectsSortMode.None);

        if ((mycirclesarray.Length >= 1) && (mybluecolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mycirclesarray[i].gameObject);
                //destroy is delayed to the end of the frame, and 
                //that's why all the other logic in this function works, even when the gameobject is said to be destroyed. 
                //also ondisable() works immediately after this, and then the rest of this function's code
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(mybluecolorarray[i].gameObject);
            }

            Instantiate(bluecircleprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
            //just tweak the spawn point a little bit to avoid stacking 
        }
        //UnitSelection unitselectionscript = FindAnyObjectByType<UnitSelection>();
        //unitselectionscript.StartCoroutine(unitselectionscript.RecalculateSelectionCoroutine());
    }
    







    void OnDisable()
    //cleanup if you don't erase delegate subscription, you will get error cuz
    // the next time you try to access the delegate, you will be trying to access a nonexistent function
    //cuz you didn't unsubscribe these functions from the delegate. 
    {
        UnitSelection unitselectionscriptinstance = FindAnyObjectByType<UnitSelection>();
        if (unitselectionscriptinstance != null)
        {
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionforcircle;
            //unsubscribe on destroy
        }

    }



}
