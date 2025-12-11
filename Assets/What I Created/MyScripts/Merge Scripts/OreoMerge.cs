using System;
using UnityEngine;

public class OreoMerge : MonoBehaviour
{
    //THIS SCRIPT HANDLES THE ACTUAL MERGE FUNCTIONS AND THE PRESS KEY TO MERGE



    //  FOR DETAILED EXPLANATION & COMMENTS REFER TO THE CIRCLEMERGE SCRIPT
    //  THIS IS JUST THE COPY OF THE IMPORTANT CODE



    public GameObject oreoandmilkprefab;

    private GameObject turretspawnpoint;

    public Action myoreoupdatedelegate;
    //delegate is basically just a variable for functions


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionfororeo;
        //subscribe to the event that tells you which object was focused

        myoreoupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        myoreoupdatedelegate();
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

    public void focusedunitreceiverfunctionfororeo(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            myoreoupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            myoreoupdatedelegate = notactivatedfunction;
        }

        //if this gameobject was literally the one that was selected
        //then this gameobject instance is literally gonna handle the merge
    }


    public void Qmerge()
    {
        IsOreo[] myoreosarray = FindObjectsByType<IsOreo>(FindObjectsSortMode.None);
        IsMilk[] mymilkarray = FindObjectsByType<IsMilk>(FindObjectsSortMode.None);

        if ((myoreosarray.Length >= 1) && (mymilkarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(myoreosarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(mymilkarray[i].gameObject);
            }

            Instantiate(oreoandmilkprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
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
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionfororeo;
        }

    }

}
