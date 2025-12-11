using System;
using UnityEngine;

public class SquareMerge : MonoBehaviour
{
    //THIS SCRIPT HANDLES THE ACTUAL MERGE FUNCTIONS AND THE PRESS KEY TO MERGE



    //  FOR DETAILED EXPLANATION & COMMENTS REFER TO THE CIRCLEMERGE SCRIPT
    //  THIS IS JUST THE COPY OF THE IMPORTANT CODE



    public GameObject redsquareprefab;

    public GameObject greensquareprefab;

    public GameObject bluesquareprefab;

    private GameObject turretspawnpoint;

    public Action mysquareupdatedelegate;
    //delegate is basically just a variable for functions


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionforsquare;
        //subscribe to the event that tells you which object was focused

        mysquareupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        mysquareupdatedelegate();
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

    public void focusedunitreceiverfunctionforsquare(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            mysquareupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            mysquareupdatedelegate = notactivatedfunction;
        }

        //if this gameobject was literally the one that was selected
        //then this gameobject instance is literally gonna handle the merge
    }


    public void Qmerge()
    {
        IsSquare[] mysquaresarray = FindObjectsByType<IsSquare>(FindObjectsSortMode.None);
        IsRedColor[] myredcolorarray = FindObjectsByType<IsRedColor>(FindObjectsSortMode.None);

        if ((mysquaresarray.Length >= 1) && (myredcolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mysquaresarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(myredcolorarray[i].gameObject);
            }

            Instantiate(redsquareprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }
    }

    public void Wmerge()
    {
        IsSquare[] mysquaresarray = FindObjectsByType<IsSquare>(FindObjectsSortMode.None);
        IsGreenColor[] mygreencolorarray = FindObjectsByType<IsGreenColor>(FindObjectsSortMode.None);

        if ((mysquaresarray.Length >= 1) && (mygreencolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mysquaresarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(mygreencolorarray[i].gameObject);
            }

            Instantiate(greensquareprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }
    }

    public void Emerge()
    {
        IsSquare[] mysquaresarray = FindObjectsByType<IsSquare>(FindObjectsSortMode.None);
        IsBlueColor[] mybluecolorarray = FindObjectsByType<IsBlueColor>(FindObjectsSortMode.None);

        if ((mysquaresarray.Length >= 1) && (mybluecolorarray.Length >= 1))
        {
            for (int i = 0; i < 1; i++)
            {
                Destroy(mysquaresarray[i].gameObject);
            }

            for (int i = 0; i < 1; i++)
            {
                Destroy(mybluecolorarray[i].gameObject);
            }

            Instantiate(bluesquareprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }
    }


    void OnDisable()
    {
        UnitSelection unitselectionscriptinstance = FindAnyObjectByType<UnitSelection>();
        if (unitselectionscriptinstance != null)
        {
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionforsquare;
        }

    }

}
