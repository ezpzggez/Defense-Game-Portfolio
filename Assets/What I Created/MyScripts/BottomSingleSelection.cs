using UnityEngine;
using TMPro;

public class BottomSingleSelection : MonoBehaviour
{
    public UnitSelection unitselectionscriptinstance;

    public TMP_Text unitnametext;

    public TMP_Text unitinfotext;

    private string mycolor;


    /*yeah so what I did here 
    is refer to the script instance attached to the gameobject 'gamecontrolmanager'

    this is because things like gameobjects or scripts are reference types so I can get updated values 

    if I refer to like a specific value like an int inside a script, 
    I would just get that value and not get updated cuz it's a value type

    so I could technically, for this instance, 
    refer to the list because lists are reference types,
    but just for consistency I always want to refer to the gameobjects or script instances 
    because then I would always be referring to reference types and always get updated values

    if I actually wanted a specific value at the start, then I would refer to value types maybe*/



    //note that in the inspector only INSTANCES of monobehaviour scripts of type 'unitselectionmanager' 
    //would be able to be attached in the inspector.

    //cuz the INSTANCE of the script is of type 'unitselectionmanager' and the original script itself would just 
    //be of type 'script' 




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        unitselectionscriptinstance.myfocusedunitdelegate += updatebottomnameUI;
        unitselectionscriptinstance.myfocusedunitdelegate += updatebottominfoUI;
        //add a function in this script to a delegate in another script
        //do this at the start so that it would be added first thing as soon as the game starts
        //when delegate invokes, the function will be invoked (once inside this class) cuz it's attached to the delegate
        //the delegate will pass on its parameter as parameters for all functions
        //this parameter will be information about the first unit selected's unit script. 
        //so basically the delegate passes on information to all the functions involved so that 
        //the functions could easily access the unitscript without having to search for it themselves. 
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void updatebottomnameUI(GameObject focusedunit)
    {

        if (focusedunit == null)
        {
            string myunitname = "";
            unitnametext.text = myunitname;
            //basically just don't write anything if it's null
        }

        else if (focusedunit != null) //only update info if focused unit is not null
        {

            UnitInfoScriptableObjectScript focusedunitSOinstance = focusedunit.GetComponent<Unit>().unitinfoSOInstance;

            string myunitname = $"{focusedunitSOinstance.unitname}";
            //each gameobject will have a unit script that will have a unitinfo Scriptable Object instance attached to them
            //each scriptable object instance will be different for each gameobject 

            string myunitclass = $"{focusedunitSOinstance.unitclass}";

            if (myunitclass == "Normal")
            {
                mycolor = "white";
            }

            else if (myunitclass == "Magic")
            {
                mycolor = "yellow";
            }

            else if (myunitclass == "Rare")
            {
                mycolor = "blue";
            }

            else if (myunitclass == "Unique")
            {
                mycolor = "red";
            }





            unitnametext.text = $"[<color={mycolor}>{myunitclass}</color>] {myunitname}";
        }



    }

    public void updatebottominfoUI(GameObject focusedunit)
    {

        if (focusedunit == null) //don't write anything if focused unit is null
        {
            string myunitinfo = "";
            unitinfotext.text = myunitinfo;
        }

        else if (focusedunit != null) //update info if focused unit is not null
        {
            UnitInfoScriptableObjectScript focusedunitSOinstance = focusedunit.GetComponent<Unit>().unitinfoSOInstance;

            string myunitinfo = $"{focusedunitSOinstance.unitdamage}";

            unitinfotext.text = $"damage : {myunitinfo}";
        }



    }

    void OnDisable()
    {
        unitselectionscriptinstance.myfocusedunitdelegate -= updatebottomnameUI;
        unitselectionscriptinstance.myfocusedunitdelegate -= updatebottominfoUI;
    }

}




