using System;
using UnityEngine;

public class GreenCircleMerge : MonoBehaviour
{
    //THIS SCRIPT HANDLES THE ACTUAL MERGE FUNCTIONS AND THE PRESS KEY TO MERGE



    //  FOR DETAILED EXPLANATION & COMMENTS REFER TO THE CIRCLEMERGE SCRIPT
    //  THIS IS JUST THE COPY OF THE IMPORTANT CODE



    public GameObject goldfishprefab;

    private GameObject turretspawnpoint;

    public Action mygreencircleupdatedelegate;
    //delegate is basically just a variable for functions


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionforgreencircle;
        //subscribe to the event that tells you which object was focused

        mygreencircleupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        mygreencircleupdatedelegate();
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

    //  FOR DETAILED EXPLANATION & COMMENTS REFER TO THE CIRCLEMERGE SCRIPT

    public void focusedunitreceiverfunctionforgreencircle(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            mygreencircleupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            mygreencircleupdatedelegate = notactivatedfunction;
        }

        //if this gameobject was literally the one that was selected
        //then this gameobject instance is literally gonna handle the merge
    }


    public void Qmerge()
    {
        IsGreenCircle[] mygreencirclesarray = FindObjectsByType<IsGreenCircle>(FindObjectsSortMode.None);
        IsRedTriangle[] myredtrianglesarray = FindObjectsByType<IsRedTriangle>(FindObjectsSortMode.None);

        if ((mygreencirclesarray.Length >= 1) && (myredtrianglesarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mygreencirclesarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(myredtrianglesarray[i].gameObject);
            }

            Instantiate(goldfishprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }
    }

    public void Wmerge()
    {
        //nothing yet
    }

    public void Emerge()
    {
        //nothing yet
    }


    void OnDisable()
    {
        UnitSelection unitselectionscriptinstance = FindAnyObjectByType<UnitSelection>();
        if (unitselectionscriptinstance != null)
        {
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionforgreencircle;
        }

    }

}
