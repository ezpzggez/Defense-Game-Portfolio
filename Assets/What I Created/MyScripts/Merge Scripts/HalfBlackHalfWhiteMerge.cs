using System;
using UnityEngine;

public class HalfBlackHalfWhiteMerge : MonoBehaviour
{
    //THIS SCRIPT HANDLES THE ACTUAL MERGE FUNCTIONS AND THE PRESS KEY TO MERGE



    //  FOR DETAILED EXPLANATION & COMMENTS REFER TO THE CIRCLEMERGE SCRIPT
    //  THIS IS JUST THE COPY OF THE IMPORTANT CODE



    public GameObject oreoprefab;

    private GameObject turretspawnpoint;

    public Action myhalfblackhalfwhiteupdatedelegate;
    //delegate is basically just a variable for functions


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionforhalfblackhalfwhite;
        //subscribe to the event that tells you which object was focused

        myhalfblackhalfwhiteupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        myhalfblackhalfwhiteupdatedelegate();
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


    public void Qmerge()
    {
        IsHalfBlackHalfWhite[] myhalfblackhalfwhitesarray = FindObjectsByType<IsHalfBlackHalfWhite>(FindObjectsSortMode.None);

        if (myhalfblackhalfwhitesarray.Length >= 2)
        {
            for (int i = 0; i < 2; i++)
            {
                Destroy(myhalfblackhalfwhitesarray[i].gameObject);
            }

            Instantiate(oreoprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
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

    public void focusedunitreceiverfunctionforhalfblackhalfwhite(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            myhalfblackhalfwhiteupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            myhalfblackhalfwhiteupdatedelegate = notactivatedfunction;
        }

        //if this gameobject was literally the one that was selected
        //then this gameobject instance is literally gonna handle the merge
    }


    void OnDisable()
    {
        UnitSelection unitselectionscriptinstance = FindAnyObjectByType<UnitSelection>();
        if (unitselectionscriptinstance != null)
        {
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionforhalfblackhalfwhite;
        }

    }

}
