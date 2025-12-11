using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitSelection : MonoBehaviour
{

    public delegate void delegatetypeforfocusedunit(GameObject qweqwe);
    //declare the type of the delegate, since I'm literally declaring the type I can't declare the delegate itself in the same line 

    public event delegatetypeforfocusedunit myfocusedunitdelegate;
    //make it an event just to make sure other scripts can't access it and invoke it or modify it and things like that 
    //and can only subscribe or unsubscribe to it

    public delegate void delegatetypeforselectedunits(List<Unit> asdfasdf);


    public event delegatetypeforselectedunits myselectedunitsdelegate;


    //declare the delegate itself. 
    //add the event modifier just to add extra safety 
    //and not allow other classes to execute this delegate or modify it (except for adding/subtracting oneself)


    private Vector2 mousestartpos;
    public RectTransform selectionbox;

    private Camera mymaincamera;

    public List<Unit> selectedunitscripts = new List<Unit>();

    private List<Unit> tempunitscripts = new List<Unit>();

    private GameObject myfocusedunit;

    private bool nullwarningsent = false;

    private bool coroutinealreadyworking = false;



    void Start()
    {
        mymaincamera = Camera.main;
        selectionbox.gameObject.SetActive(false);
        //셀렉션박스 시작에 그냥 꺼놓음 안보이게
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mousestartpos = Input.mousePosition;
            selectionbox.gameObject.SetActive(true);

        }

        if (Input.GetMouseButton(0))
        {

            Vector2 mousecurrentpos = Input.mousePosition;
            Vector2 center = (mousestartpos + mousecurrentpos) / 2;

            Vector2 size = new Vector2(
            Mathf.Abs(mousecurrentpos.x - mousestartpos.x),
            Mathf.Abs(mousecurrentpos.y - mousestartpos.y)
            );

            selectionbox.position = center;

            selectionbox.sizeDelta = size;


        }

        if (Input.GetMouseButtonUp(0))
        {
            SelectUnits();

            selectionbox.gameObject.SetActive(false);
        }


        if (Input.GetMouseButtonDown(1)) //********** UNIT MOVEMENT CODE **********
        {
            if (selectedunitscripts.Count > 0)
            {
                Vector2 targetposition = mymaincamera.ScreenToWorldPoint(Input.mousePosition);

                foreach (Unit abc in selectedunitscripts)
                {
                    abc.WheretoMove(targetposition);
                }
            }
        }



        if (nullwarningsent == false)
        {
            if (myfocusedunit == null) //when gameobject is deleted, unity does some internal workings to make the gameobject variable become null this object in reality should still hold a memory address , but since the gameobject was destroyed, unity just treats this variable as a null
            {
                myfocusedunitdelegate?.Invoke(null);

                nullwarningsent = true;
            }
        }



    }

    void SelectUnits()
    {

        Vector2 min = mymaincamera.ScreenToWorldPoint(new Vector2(
            Mathf.Min(mousestartpos.x, Input.mousePosition.x),
            Mathf.Min(mousestartpos.y, Input.mousePosition.y)
        ));
        Vector2 max = mymaincamera.ScreenToWorldPoint(new Vector2(
            Mathf.Max(mousestartpos.x, Input.mousePosition.x),
            Mathf.Max(mousestartpos.y, Input.mousePosition.y)
        ));


        Collider2D[] colliders = Physics2D.OverlapAreaAll(min, max);




        foreach (Collider2D zxcv in colliders)
        {
            Unit myunit = zxcv.GetComponent<Unit>();
            //gonna return null if the gameobject doesn't have unit script attached to it 
            //SO BASICALLY ONLY SELECT GAMEOBJECTS WITH THE UNIT SCRIPT ATTACHED TO IT 

            if (myunit != null)
            {
                tempunitscripts.Add(myunit);
                //unit 들만 분리해서 따로 list 에 저장
            }


        }

        if (tempunitscripts.Count > 0)
        {
            foreach (Unit qwe in selectedunitscripts)
            {
                if (qwe != null)
                {
                    qwe.SetSelected(false);
                    //turn off the selection indicator circle
                }
            }
            selectedunitscripts.Clear();
            //그러니까 이 마우스를 떼자마자 만약 collider 가 새로 선택된애들이 있다면, 그 전에 선택했던 애들의 모든 unit script 에서 setselected 의 값을 false 로 바꿔놓음



            foreach (Unit asdf in tempunitscripts)
            {
                selectedunitscripts.Add(asdf);

                //이걸 저장하는 이유는 다음에 또 새로 boxselect 할때 지금 저장해놓은 이 얘네들을 다 false 로 하기 위해서


                asdf.SetSelected(true);

            }

            tempunitscripts.Clear();



        }



        Debug.Log("number of units selected: " + selectedunitscripts.Count);


        if (selectedunitscripts.Count > 0)
        {
            myfocusedunit = selectedunitscripts[0].gameObject;

            myfocusedunitdelegate?.Invoke(myfocusedunit);
            //invoke all functions inside a delegate with the same parameter that contains information about the first unit
            //the ? just means invoke if mybottomuidelegate is not null, meaning if there are some functions inside that delegate
            //passing information to the bottomuimanager script

            myselectedunitsdelegate?.Invoke(selectedunitscripts);
            //also invoke the selected units unit scripts delegate to spread information


            nullwarningsent = false;
        }





    }


    public IEnumerator RecalculateSelectionCoroutine() //using a coroutine to wait 1 frame before logic. 
    {

        if (coroutinealreadyworking == false)
        {
            coroutinealreadyworking = true;
            // if 5 objects are destroyed at the same frame, only run 1 recalculation and block others 



            //Debug.Log("starting coroutine");



            yield return null;

            //wait 1 frame


            if (selectedunitscripts.Count > 0)
            {
                myfocusedunit = selectedunitscripts[0].gameObject;
                //focused unit 은 첫번째 유닛이다.



                myfocusedunitdelegate?.Invoke(myfocusedunit);

                myselectedunitsdelegate?.Invoke(selectedunitscripts);

                //focusedunit 과 selectedunitlist 정보들을 전파한다.



                nullwarningsent = false;
                //false 로 해 놔야 다음번에 check 를 할 때 null 을 check 할수 있다. 왜냐하면 지금은 존재하니까. 다음번에 null 을 대비하는것. 
            }

            else if (selectedunitscripts.Count == 0)
            {
                myfocusedunit = null;

                myfocusedunitdelegate?.Invoke(myfocusedunit);

                myselectedunitsdelegate?.Invoke(selectedunitscripts);

                //똑같이 focusedunit 정한다음에 다 전파. 

                //nullwarning 은 위에서 자동적으로 true 가 됨 왜냐하면 false 에서 체크하고 한번더 null invoke 를 하게됨 위에 nullcheck 에서
                //그러니까 true 로 바꿀 필요 없다. 

            }



            //Debug.Log("ending coroutine");


            coroutinealreadyworking = false;
            //allow for others to access coroutine again after this one's done its job
        }


    }


}




