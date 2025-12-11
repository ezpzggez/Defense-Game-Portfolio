using TMPro;
using UnityEngine;

public class SkillExplanationScript : MonoBehaviour
{
    //THIS SCRIPT HANDLES WHAT SHOULD HAPPEN WHEN MOUSE HOVERS OVER A BUTTON
    //THE QWER BUTTON SCRIPTS ARE SENDING INFO TO THIS SCRIPT ABOUT WHETHER THE MOUSE IS HOVERING OR NOT



    public GameObject skillexplanationpanal;

    public TMP_Text skillexplanationtext;

    public UnitSelection unitselectionscriptinstance;

    private GameObject myreceivedfocusedunit;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        unitselectionscriptinstance.myfocusedunitdelegate += focusedunitreceiverforunitactiondescription;
        //subscribe to the focusedunit delegate in unitselection script
        //will invoke when the delegate is invoked 
        //it will just update the myreceivedfocusedunit variable


        skillexplanationpanal.SetActive(false);
        //default explanation should be off
        //setting this off should result in setting the text inside it off cuz this is the parent
    }

    // Update is called once per frame
    void Update()
    {

    }


    void focusedunitreceiverforunitactiondescription(GameObject receivedfocusedunit)
    {
        myreceivedfocusedunit = receivedfocusedunit;
        //receive information about focused unit and update

        skillexplanationpanal.SetActive(false);
        //gonna deactivate when the focused unit changes cuz if it changes, the description should be updated.
        //like for example if you are hovering a skill but you press q to merge, the description should be gone. 

    }


    public void WhenMouseHoversQButton()
    {
        if (myreceivedfocusedunit == null) //if it's null, don't show anything when hovering
        {
            //do nothing
        }

        else if (myreceivedfocusedunit != null)
        {

            //do the normal shapes first 

            if (myreceivedfocusedunit.GetComponent<IsCircle>() != null)
            {
                skillexplanationtext.text = "Red Circle Recipe: Circle + Red Color" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsTriangle>() != null)
            {
                skillexplanationtext.text = "Red Triangle Recipe: Triangle + Red Color" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsSquare>() != null)
            {
                skillexplanationtext.text = "Red Square Recipe: Square + Red Color" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }


            //then do the normal colors

            else if (myreceivedfocusedunit.GetComponent<IsBlackColor>() != null)
            {
                skillexplanationtext.text = "Half Black Half White Recipe: Black Color + White Color" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsWhiteColor>() != null)
            {
                skillexplanationtext.text = "Milk Recipe: White Color + White Color + Square" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }









            // then the magics


            //red first

            else if (myreceivedfocusedunit.GetComponent<IsRedCircle>() != null)
            {
                skillexplanationtext.text = "Tomato Recipe: Red Circle + Green Triangle" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsRedTriangle>() != null)
            {
                skillexplanationtext.text = "Star Recipe: Red Triangle * 5" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            // else if (myreceivedfocusedunit.GetComponent<IsRedSquare>() != null)
            // {

            // }



            //then green



            else if (myreceivedfocusedunit.GetComponent<IsGreenCircle>() != null)
            {
                skillexplanationtext.text = "Goldfish Recipe: Green Circle + Red Triangle" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            // else if (myreceivedfocusedunit.GetComponent<IsGreenTriangle>() != null)
            // {

            // }

            else if (myreceivedfocusedunit.GetComponent<IsGreenSquare>() != null)
            {
                skillexplanationtext.text = "Salad Recipe: Green Square + Green Square" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }


            //then blue

            else if (myreceivedfocusedunit.GetComponent<IsBlueCircle>() != null)
            {
                skillexplanationtext.text = "Swimming Pool Recipe: Blue Circle + Blue Circle" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsBlueTriangle>() != null)
            {
                skillexplanationtext.text = "House Recipe: Blue Triangle + Red Square" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsBlueSquare>() != null)
            {
                skillexplanationtext.text = "Water Tank Recipe: Blue Square + Green Circle" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }




            else if (myreceivedfocusedunit.GetComponent<IsHalfBlackHalfWhite>() != null)
            {
                skillexplanationtext.text = "Oreo Recipe: Half Black Half White * 2" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }




            //The Rares

            else if (myreceivedfocusedunit.GetComponent<IsWaterTank>() != null)
            {
                skillexplanationtext.text = "Fish In Water Recipe: Water Tank + Goldfish" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsTomato>() != null)
            {
                skillexplanationtext.text = "Tomato Salad Recipe: Tomato + Salad" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsHouse>() != null)
            {
                skillexplanationtext.text = "Mansion Recipe: House + Swimming Pool" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsOreo>() != null)
            {
                skillexplanationtext.text = "Oreo & Milk Recipe: Oreo + Milk" + " (Q) ";

                skillexplanationpanal.SetActive(true);
            }
            
            

            
        }

    }

    public void WhenMouseHoversWButton()
    {
        if (myreceivedfocusedunit == null) //if it's null, don't show anything when hovering
        {
            //do nothing
        }

        else if (myreceivedfocusedunit != null)
        {
            if (myreceivedfocusedunit.GetComponent<IsCircle>() != null)
            {
                skillexplanationtext.text = "Green Circle Recipe: Circle + Green Color" + " (W) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsTriangle>() != null)
            {
                skillexplanationtext.text = "Green Triangle Recipe: Triangle + Green Color" + " (W) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsSquare>() != null)
            {
                skillexplanationtext.text = "Green Square Recipe: Square + Green Color" + " (W) ";

                skillexplanationpanal.SetActive(true);
            }
        }

    }

    public void WhenMouseHoversEButton()
    {
        if (myreceivedfocusedunit == null) //if it's null, don't show anything when hovering
        {
            //do nothing
        }

        else if (myreceivedfocusedunit != null)
        {
            if (myreceivedfocusedunit.GetComponent<IsCircle>() != null)
            {
                skillexplanationtext.text = "Blue Circle Recipe: Circle + Blue Color" + " (E) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsTriangle>() != null)
            {
                skillexplanationtext.text = "Blue Triangle Recipe: Triangle + Blue Color" + " (E) ";

                skillexplanationpanal.SetActive(true);
            }

            else if (myreceivedfocusedunit.GetComponent<IsSquare>() != null)
            {
                skillexplanationtext.text = "Blue Square Recipe: Square + Blue Color" + " (E) ";

                skillexplanationpanal.SetActive(true);
            }
        }

    }

    public void WhenMouseHoversRButton()
    {
        if (myreceivedfocusedunit == null) //if it's null, don't show anything when hovering
        {
            //do nothing
        }

        else if (myreceivedfocusedunit != null)
        {



        }

    }

    public void WhenMouseDoesNotHover()
    {
        skillexplanationpanal.SetActive(false);
        //error when you hover over other buttons but not q, it will still setactive to false. 
    }


    void OnDisable()
    {
        unitselectionscriptinstance.myfocusedunitdelegate -= focusedunitreceiverforunitactiondescription;
    }



}


