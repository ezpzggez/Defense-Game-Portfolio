using System;
using UnityEngine;

public class TriangleMerge : MonoBehaviour
{
    //THIS SCRIPT HANDLES THE ACTUAL MERGE FUNCTIONS AND THE PRESS KEY TO MERGE


    public GameObject redtriangleprefab;

    public GameObject greentriangleprefab;

    public GameObject bluetriangleprefab;

    private GameObject turretspawnpoint;

    public Action mytriangleupdatedelegate;
    //delegate is basically just a variable for functions


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionfortriangle;
        //subscribe to the event that tells you which object was focused

        mytriangleupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        mytriangleupdatedelegate();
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



    public void focusedunitreceiverfunctionfortriangle(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            mytriangleupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            mytriangleupdatedelegate = notactivatedfunction;
        }

        //if this gameobject was literally the one that was selected
        //then this gameobject instance is literally gonna handle the merge
    }


    public void Qmerge()
    {
        IsTriangle[] mytrianglesarray = FindObjectsByType<IsTriangle>(FindObjectsSortMode.None);
        IsRedColor[] myredcolorarray = FindObjectsByType<IsRedColor>(FindObjectsSortMode.None);

        if ((mytrianglesarray.Length >= 1) && (myredcolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mytrianglesarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(myredcolorarray[i].gameObject);
            }

            Instantiate(redtriangleprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }
    }

    public void Wmerge()
    {
        IsTriangle[] mytrianglesarray = FindObjectsByType<IsTriangle>(FindObjectsSortMode.None);
        IsGreenColor[] mygreencolorarray = FindObjectsByType<IsGreenColor>(FindObjectsSortMode.None);

        if ((mytrianglesarray.Length >= 1) && (mygreencolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mytrianglesarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(mygreencolorarray[i].gameObject);
            }

            Instantiate(greentriangleprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }
    }

    public void Emerge()
    {
        IsTriangle[] mytrianglesarray = FindObjectsByType<IsTriangle>(FindObjectsSortMode.None);
        IsBlueColor[] mybluecolorarray = FindObjectsByType<IsBlueColor>(FindObjectsSortMode.None);

        if ((mytrianglesarray.Length >= 1) && (mybluecolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mytrianglesarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(mybluecolorarray[i].gameObject);
            }

            Instantiate(bluetriangleprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }
    }


    void OnDisable()
    {
        UnitSelection unitselectionscriptinstance = FindAnyObjectByType<UnitSelection>();
        if (unitselectionscriptinstance != null)
        {
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionfortriangle;
        }

    }

}