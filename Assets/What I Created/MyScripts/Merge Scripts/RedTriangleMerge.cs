using System;
using UnityEngine;

public class RedTriangleMerge : MonoBehaviour
{
    public GameObject starturretprefab;

    private GameObject turretspawnpoint;

    public Action myredtriangleupdatedelegate;
    //delegate is basically just a variable for functions






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindAnyObjectByType<UnitSelection>().myfocusedunitdelegate += focusedunitreceiverfunctionforredtriangle;
        //subscribe to the event that tells you which object was focused

        myredtriangleupdatedelegate = notactivatedfunction;
        //default function for the delegate is basically the not activated function which is do nothing

        turretspawnpoint = GameObject.Find("TurretSpawnPoint");
    }

    // Update is called once per frame
    void Update()
    {
        myredtriangleupdatedelegate();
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
        IsRedTriangle[] myredtrianglesarray = FindObjectsByType<IsRedTriangle>(FindObjectsSortMode.None);

        if (myredtrianglesarray.Length >= 5)
        {
            for (int i = 0; i < 5; i++)
            {

                FindAnyObjectByType<UnitSelection>().selectedunitscripts.Remove(myredtrianglesarray[i].GetComponent<Unit>());


                Destroy(myredtrianglesarray[i].gameObject);
                //destroy is delayed to the end of the frame, and 
                //that's why all the other logic in this function works, even when the gameobject is said to be destroyed. 
                //also ondisable() works immediately after this, and then the rest of this function's code
            }

            Instantiate(starturretprefab, turretspawnpoint.transform.position + ((Vector3)UnityEngine.Random.insideUnitCircle * 0.5f), Quaternion.identity);
            //just tweak the spawn point a little bit to avoid stacking 
        }



        UnitSelection unitselectionscript = FindAnyObjectByType<UnitSelection>();
        unitselectionscript.StartCoroutine(unitselectionscript.RecalculateSelectionCoroutine());
    }


    

    public void focusedunitreceiverfunctionforredtriangle(GameObject receivedfocusedunit)
    {
        if (gameObject == receivedfocusedunit) //if this gameobject was literally the one that was selected
        {
            myredtriangleupdatedelegate = activatedfunction;
        }

        else if (gameObject != receivedfocusedunit)
        {
            myredtriangleupdatedelegate = notactivatedfunction;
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
            unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverfunctionforredtriangle;
            //unsubscribe on destroy
        }

    }




}
