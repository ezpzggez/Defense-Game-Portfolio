using UnityEngine;
using UnityEngine.UI;

public class ButtonFunctionsScript : MonoBehaviour
{

    //THIS SCRIPT HANDLES THE BUTTON IMAGE
    //AND SUBSCRIBING TO THE BUTTON'S CLICK EVENT
    //AND HANDLING THE BUTTON CLICK





    //THIS SCRIPT BASICALLY SUBSCRIBES TO HEAR ABOUT THE FOCUSED UNIT, AND ALSO SUBSCRIBES TO THE BUTTON PRESSED
    //THEN IT USES THESE 2 INFORMATION TO DETERMINE EXACTLY WHICH UNIT'S WHICH MERGE SHOULD BE FIRED OFF 
    //THE THE FIRING OFF WILL RECALCULATE THE FOCUSED UNIT NEXT FRAME, AND WILL UPDATE THE FOCUSED UNIT DELEGATE
    //THIS IS BASICALLY THE WORK FLOW. 


    //SAME WITH THE MERGE SCRIPTS, THEY TAKE 2 SUBSCRIPTIONS, AND TAKE INTO ACCOUNT
    //WHICH UNIT THE FOCUSED UNIT IS, AND WHICH KEY WAS PRESSED(QWER) TO COMBINE THEM AND DECIDE
    //WHICH ACTION TO TAKE ON WHICH UNIT. THEN IT RECALCULATES ON THE NEXT FRAME TO PREVENT MULTIPLE MERGES
    //AND THEN UPDATES FOCUSED UNIT AGAIN. 

    //THIS IS THE BASIC WORK FLOW.

    //AND THEN THIS ONE HANDLING THE BUTTON CLICK IS ATTACHED TO THE GAMECONTROLMANAGER,
    //AND THE KEYBOARD PRESS IS ATTACHED TO THE INDIVIDUAL UNITS, ALONG WITH THE ACTUAL MERGE LOGIC.


    public Button QButton;

    public Button WButton;

    public Button EButton;

    public Button RButton;

    public UnitSelection unitselectionscriptinstance;

    private GameObject myreceivedfocusedunit;



    public Sprite bluecirclesprite;

    public Sprite bluetrianglesprite;

    public Sprite bluesquaresprite;
    
    public Sprite redcirclesprite;

    public Sprite redtrianglesprite;

    public Sprite redsquaresprite;

    public Sprite greencirclesprite;

    public Sprite greentrianglesprite;

    public Sprite greensquaresprite;

    public Sprite halfblackhalfwhitesprite;

    public Sprite oreosprite;




    public Sprite goldfishsprite;

    public Sprite watertanksprite;

    public Sprite fishinwatersprite;

    public Sprite tomatosprite;

    public Sprite saladsprite;

    public Sprite tomatosaladsprite;

    public Sprite housesprite;

    public Sprite swimmingpoolsprite;

    public Sprite mansionsprite;

    public Sprite milksprite;

    public Sprite oreoandmilksprite;





//dd
    public Sprite spheresprite;

    public Sprite starsprite;

    public Sprite rhombussprite;
    

    






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        unitselectionscriptinstance.myfocusedunitdelegate += focusedunitreceiver;

        QButton.onClick.AddListener(SelectedUnitQMerge);

        //Q BUTTON'S CLICK INVOKES SELECTEDUNITQMERGE FUNCTION


        //THIS HANDLES THE BUTTON CLICK TO MERGE
        //so basically unity has its own version of events and delegates, and this one the event is called 'onclick'.
        //so you're subscribing to the onclick delegate
        //and this onclick is invoked when the button is clicked. so clicking the button is the same thing as 
        //onclick.Invoke()

        WButton.onClick.AddListener(SelectedUnitWMerge);

        EButton.onClick.AddListener(SelectedUnitEMerge);

        RButton.onClick.AddListener(SelectedUnitRMerge);

    }

    // Update is called once per frame
    void Update()
    {

    }



    void focusedunitreceiver(GameObject receivedfocusedunit)
    {
        myreceivedfocusedunit = receivedfocusedunit;

        //receive info about the focused unit

        changebuttonimage();

        //change the button image when you receive the focused unit

        //if it's null, it will change the image to null

    }


    void changebuttonimage()
    //basically change the images of the buttons according to the focused unit data received.
    {
        if (myreceivedfocusedunit == null) //the sprite will be set to null if the focused unit is null
        {
            QButton.image.sprite = null;
            WButton.image.sprite = null;
            EButton.image.sprite = null;
            RButton.image.sprite = null;
        }

        else
        {

            //DOING THE NORMAL SHAPES FIRST


            if (myreceivedfocusedunit.GetComponent<IsCircle>() != null)
            {
                QButton.image.sprite = redcirclesprite;
                WButton.image.sprite = greencirclesprite;
                EButton.image.sprite = bluecirclesprite;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsTriangle>() != null) //USING ELSE IF BECAUSE FOCUSED UNIT IS ALWAYS 1
            {
                QButton.image.sprite = redtrianglesprite;
                WButton.image.sprite = greentrianglesprite;
                EButton.image.sprite = bluetrianglesprite;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsSquare>() != null)
            {
                QButton.image.sprite = redsquaresprite;
                WButton.image.sprite = greensquaresprite;
                EButton.image.sprite = bluesquaresprite;
                RButton.image.sprite = null;
            }


            //THEN DOING THE NORMAL COLORS



            else if (myreceivedfocusedunit.GetComponent<IsRedColor>() != null)
            {
                QButton.image.sprite = null;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsBlueColor>() != null)
            {
                QButton.image.sprite = null;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsGreenColor>() != null)
            {
                QButton.image.sprite = null;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsBlackColor>() != null)
            {
                QButton.image.sprite = halfblackhalfwhitesprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsWhiteColor>() != null)
            {
                QButton.image.sprite = milksprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }









            //The Magics
            
            //red things first

            else if (myreceivedfocusedunit.GetComponent<IsRedCircle>() != null)
            {
                QButton.image.sprite = tomatosprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsRedTriangle>() != null)
            {
                QButton.image.sprite = starsprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsRedSquare>() != null)
            {
                QButton.image.sprite = null;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            //then the greens


            else if (myreceivedfocusedunit.GetComponent<IsGreenCircle>() != null)
            {
                QButton.image.sprite = goldfishsprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsGreenTriangle>() != null)
            {
                QButton.image.sprite = null;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsGreenSquare>() != null)
            {
                QButton.image.sprite = saladsprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }


            //then the blues


            else if (myreceivedfocusedunit.GetComponent<IsBlueCircle>() != null)
            {
                QButton.image.sprite = swimmingpoolsprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }


            else if (myreceivedfocusedunit.GetComponent<IsBlueTriangle>() != null)
            {
                QButton.image.sprite = housesprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }



            else if (myreceivedfocusedunit.GetComponent<IsBlueSquare>() != null)
            {
                QButton.image.sprite = watertanksprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsHalfBlackHalfWhite>() != null)
            {
                QButton.image.sprite = oreosprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }
            




            //The Rares 



            else if (myreceivedfocusedunit.GetComponent<IsWaterTank>() != null)
            {
                QButton.image.sprite = fishinwatersprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsTomato>() != null)
            {
                QButton.image.sprite = tomatosaladsprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsHouse>() != null)
            {
                QButton.image.sprite = mansionsprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }

            else if (myreceivedfocusedunit.GetComponent<IsOreo>() != null)
            {
                QButton.image.sprite = oreoandmilksprite;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }















            else    //just in case the focused unit is not anything listed above
            {
                QButton.image.sprite = null;
                WButton.image.sprite = null;
                EButton.image.sprite = null;
                RButton.image.sprite = null;
            }
            

            
        }

    }


    void SelectedUnitQMerge() //INVOKES WHEN Q BUTTON WAS PRESSED
    //determine the button's function according to the focused unit
    //will be invoked when button is clicked (which is equivalent to an event being invoked)
    {

        if (myreceivedfocusedunit == null)
        {
            //won't do anything if the focused unit is null
        }


        else if (myreceivedfocusedunit != null)
        {
            //GameObject mytempfocusedunit = myreceivedfocusedunit;
            //so for this code, when you execute qmerge it recalculates and reinvokes. so then 
            //the focused unit updates, so you might get a null or something else. 
            //then you could merge blue circle, and focused unit can change to red triangle, 
            //and then you can merge a red triangle too. 
            //so this temp is safety for only merging the unit that's currently selected. 


            //gonna be obsolete if I set coroutines for the Qmerge's recalculation to wait 1 frame

            //everything above became obsolete since I FINALLY FUCKING WAS ABLE TO SOLVE the same frame problem
            //using coroutines. LETS GOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO


            //so the normal shapes first

            if (myreceivedfocusedunit.GetComponent<IsCircle>() != null)
            {
                myreceivedfocusedunit.GetComponent<CircleMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsSquare>() != null) //USING ELSE IF BECAUSE FOCUSED UNIT IS ALWAYS 1
            {
                myreceivedfocusedunit.GetComponent<SquareMerge>().Qmerge();
                //FOR EXAMPLE, IF THE FOCUSED UNIT WAS A SQUARE, AND Q BUTTON WAS PRESSED
            }

            else if (myreceivedfocusedunit.GetComponent<IsTriangle>() != null)
            {
                myreceivedfocusedunit.GetComponent<TriangleMerge>().Qmerge();
            }



            //then the normal colors


            else if (myreceivedfocusedunit.GetComponent<IsRedColor>() != null)
            {

            }

            else if (myreceivedfocusedunit.GetComponent<IsGreenColor>() != null)
            {

            }

            else if (myreceivedfocusedunit.GetComponent<IsBlueColor>() != null)
            {

            }

            else if (myreceivedfocusedunit.GetComponent<IsBlackColor>() != null)
            {
                myreceivedfocusedunit.GetComponent<BlackColorMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsWhiteColor>() != null)
            {
                myreceivedfocusedunit.GetComponent<WhiteColorMerge>().Qmerge();
            }




            //then the magic units

            //reds first

            else if (myreceivedfocusedunit.GetComponent<IsRedCircle>() != null)
            {
                myreceivedfocusedunit.GetComponent<RedCircleMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsRedTriangle>() != null)
            {
                myreceivedfocusedunit.GetComponent<RedTriangleMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsRedSquare>() != null)
            {
                //myreceivedfocusedunit.GetComponent<RedSquareMerge>().Qmerge();
            }

            //then the greens

            else if (myreceivedfocusedunit.GetComponent<IsGreenCircle>() != null)
            {
                myreceivedfocusedunit.GetComponent<GreenCircleMerge>().Qmerge(); //goldfish
            }

            else if (myreceivedfocusedunit.GetComponent<IsGreenTriangle>() != null)
            {
                //myreceivedfocusedunit.GetComponent<GreenTriangleMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsGreenSquare>() != null)
            {
                myreceivedfocusedunit.GetComponent<GreenSquareMerge>().Qmerge();
            }


            //then the blues

            else if (myreceivedfocusedunit.GetComponent<IsBlueCircle>() != null)
            {
                myreceivedfocusedunit.GetComponent<BlueCircleMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsBlueTriangle>() != null)
            {
                myreceivedfocusedunit.GetComponent<BlueTriangleMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsBlueSquare>() != null)
            {
                myreceivedfocusedunit.GetComponent<BlueSquareMerge>().Qmerge();
            }




            else if (myreceivedfocusedunit.GetComponent<IsHalfBlackHalfWhite>() != null)
            {
                myreceivedfocusedunit.GetComponent<HalfBlackHalfWhiteMerge>().Qmerge();
            }



            //The Rares

            else if (myreceivedfocusedunit.GetComponent<IsWaterTank>() != null)
            {
                myreceivedfocusedunit.GetComponent<WaterTankMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsTomato>() != null)
            {
                myreceivedfocusedunit.GetComponent<TomatoMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsHouse>() != null)
            {
                myreceivedfocusedunit.GetComponent<HouseMerge>().Qmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsOreo>() != null)
            {
                myreceivedfocusedunit.GetComponent<OreoMerge>().Qmerge();
            }

            
            






        }
    }


    void SelectedUnitWMerge() //INVOKES WHEN W BUTTON WAS PRESSED
    {

        if (myreceivedfocusedunit == null)
        {
            //won't do anything if the focused unit is null
        }

        else if (myreceivedfocusedunit != null)
        {
            if (myreceivedfocusedunit.GetComponent<IsCircle>() != null)
            {
                myreceivedfocusedunit.GetComponent<CircleMerge>().Wmerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsSquare>() != null)
            {
                myreceivedfocusedunit.GetComponent<SquareMerge>().Wmerge();
                //FOR EXAMPLE, IF THE FOCUSED UNIT WAS A SQUARE AND W BUTTON WAS PRESSED
            }

            else if (myreceivedfocusedunit.GetComponent<IsTriangle>() != null)
            {
                myreceivedfocusedunit.GetComponent<TriangleMerge>().Wmerge();
            }
        }

    }

    void SelectedUnitEMerge() //INVOKES WHEN E BUTTON WAS PRESSED
    {
        if (myreceivedfocusedunit == null)
        {
            //won't do anything if the focused unit is null
        }

        else if (myreceivedfocusedunit != null)
        {
            if (myreceivedfocusedunit.GetComponent<IsCircle>() != null)
            {
                myreceivedfocusedunit.GetComponent<CircleMerge>().Emerge();
            }

            else if (myreceivedfocusedunit.GetComponent<IsSquare>() != null) 
            {
                myreceivedfocusedunit.GetComponent<SquareMerge>().Emerge();
                //FOR EXAMPLE, IF THE FOCUSED UNIT WAS A SQUARE AND E BUTTON WAS PRESSED
            }

            else if (myreceivedfocusedunit.GetComponent<IsTriangle>() != null)
            {
                myreceivedfocusedunit.GetComponent<TriangleMerge>().Emerge();
            }
        }
    }

    void SelectedUnitRMerge()
    {
        // if (myreceivedfocusedunit == null)
        // {
        //     //won't do anything if the focused unit is null
        // }

        // else if (myreceivedfocusedunit != null)
        // {
        //     if (myreceivedfocusedunit.GetComponent<IsCircle>() != null)
        //         {
        //             myreceivedfocusedunit.GetComponent<CircleMerge>().Rmerge();
        //         }

        //     // else if (myreceivedfocusedunit.GetComponent<IsSquare>() != null)
        //     // {
        //     //     myreceivedfocusedunit.GetComponent<SquareMerge>().Rmerge();
        //     // }

        //     // else if (myreceivedfocusedunit.GetComponent<IsTriangle>() != null)
        //     // {
        //     //     myreceivedfocusedunit.GetComponent<TriangleMerge>().Rmerge();
        //     // }
        // }
    }

    void OnDisable()
    {
        unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiver;
    }

}


