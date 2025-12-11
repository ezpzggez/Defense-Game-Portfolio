using UnityEngine;
using UnityEngine.EventSystems;

public class QButtonScript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    //THIS SCRIPT SENDS MOUSE HOVER INFORMATION ON THE Q BUTTON TO SKILLEXPLANATION SCRIPT

    public SkillExplanationScript skillexplanationscriptinstance;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnPointerEnter(PointerEventData qwer) //pointer event data is just the data of the pointer(mouse) like its position, which button was clicked and etc
    //when mouse starts hovering on the button
    {
        skillexplanationscriptinstance.WhenMouseHoversQButton();
    }

    public void OnPointerExit(PointerEventData asdf)
    //when mouse stops hovering
    {
        skillexplanationscriptinstance.WhenMouseDoesNotHover();
    }

    //so this script just handles the pointer hovering over a button
    //and uhh these onpointerenter and onpointerexit are just methods

    //they must have this pointereventdata cuz they implement from interfaces, 
    //and basically if you implement interfaces, you have to initialize their methods. with the signatures. 
    //they have to be public because interfaces need to be created like [Ipointer asdf] and then you should be able to do asdf.dosomething() from anywhere
    //but then don't worry about that right now just know that that's just how interfaces were intended to be used 

    //and so if you need this pointereventdata, use it, but if you don't you don't have to use it

    //so yeah this script just handles the mouse hovering and then just triggers functions in another script
    //when mouse hovers and exits. 


    //I'm guessing if you attach this to a button, the unity buttons internally have some signals for the 
    //pointerenter and pointerexit detection
    //and then these signals are handled by the onpointerenter and onpointerexit. 

    //so then just attaching this script to a button will detect the pointer enter and exit. 

    //SO BASICALLY JUST LIKE AN EVENT OF LIKE WHEN YOU CLICK ON A BUTTON THE BUTTON NATURALLY HAS AN EVENT SIGNAL(INTERNALLY IN UNITY)
    //IT SENDS OUT SO THAT YOU CAN TRANSMIT SIGNAL
    //SO JUST LIKE THAT IT HAS A HOVERING DETECTION ALTHOUGH IT'S NOT IN THE FORM OF AN EVENT, RATHER A FUNCTION

}
