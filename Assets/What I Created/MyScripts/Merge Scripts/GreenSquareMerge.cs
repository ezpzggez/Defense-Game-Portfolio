using System;
using UnityEngine;

public class GreenSquareMerge : MonoBehaviour
{
    public GameObject rhombusturretprefab;

    public GameObject saladprefab;

    private GameObject turretspawnpoint;

    public Action mygreensquareupdatedelegate;
    //delegate is basically just a variable for functions






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionforgreensquare;
        //subscribe to the event that tells you which object was focused

        mygreensquareupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        mygreensquareupdatedelegate();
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
        IsGreenSquare[] mygreensquaresarray = FindObjectsByType<IsGreenSquare>(FindObjectsSortMode.None);

        if (mygreensquaresarray.Length >= 2)
        {
            for (int i = 0; i < 2; i++)
            {
                Destroy(mygreensquaresarray[i].gameObject);
            }

            Instantiate(saladprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
        }
    }




    public void focusedunitreceiverfunctionforgreensquare(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            mygreensquareupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            mygreensquareupdatedelegate = notactivatedfunction;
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
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionforgreensquare;
            //unsubscribe on destroy
        }

    }


}



//note: you need to unsubscribe from all delegates in the ondestroy() if you subscribed to a delegate. 