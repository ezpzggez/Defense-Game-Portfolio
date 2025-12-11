using UnityEngine;
using UnityEngine.EventSystems;

public class RButtonScript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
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
        skillexplanationscriptinstance.WhenMouseHoversRButton();
    }

    public void OnPointerExit(PointerEventData asdf)
    //when mouse stops hovering
    {
        skillexplanationscriptinstance.WhenMouseDoesNotHover();
    }





}
