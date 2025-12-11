using System;
using UnityEngine;

public class BlueTriangleMerge : MonoBehaviour
{
    //THIS SCRIPT HANDLES THE ACTUAL MERGE FUNCTIONS AND THE PRESS KEY TO MERGE



    //  FOR DETAILED EXPLANATION & COMMENTS REFER TO THE CIRCLEMERGE SCRIPT
    //  THIS IS JUST THE COPY OF THE IMPORTANT CODE



    public GameObject houseprefab;

    private GameObject turretspawnpoint;

    public Action mybluetriangleupdatedelegate;
    //delegate is basically just a variable for functions


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionforbluetriangle;
        //subscribe to the event that tells you which object was focused

        mybluetriangleupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        mybluetriangleupdatedelegate();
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
        IsBlueTriangle[] mybluetrianglesarray = FindObjectsByType<IsBlueTriangle>(FindObjectsSortMode.None);
        IsRedSquare[] myredsquaresarray = FindObjectsByType<IsRedSquare>(FindObjectsSortMode.None);

        if ((mybluetrianglesarray.Length >= 1) && (myredsquaresarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mybluetrianglesarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(myredsquaresarray[i].gameObject);
            }

            Instantiate(houseprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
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

    public void focusedunitreceiverfunctionforbluetriangle(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            mybluetriangleupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            mybluetriangleupdatedelegate = notactivatedfunction;
        }

        //if this gameobject was literally the one that was selected
        //then this gameobject instance is literally gonna handle the merge
    }


    void OnDisable()
    {
        UnitSelection unitselectionscriptinstance = FindAnyObjectByType<UnitSelection>();
        if (unitselectionscriptinstance != null)
        {
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionforbluetriangle;
        }

    }

}
