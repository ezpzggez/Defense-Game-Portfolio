using UnityEngine;

public class Unit : MonoBehaviour
{

    public UnitInfoScriptableObjectScript unitinfoSOInstance;
    //Scriptable Object reference for unit data

    Vector2 movetohere;
    //이쪽으로 이동해야하는 목표 좌표

    public float movespd = 5.0f;
    //유닛의 이동속도


    [HideInInspector]
    public bool ismoving = false;

    private float timerforjammed = 0f;

    private Vector2 mylastlocation;

    private Vector2 mycurrentlocation;


    [Tooltip("how far something must travel between the jam detection interval to not be considered jammed")]
    public float jamdistanceoffset = 1f;
    // 이동속도가 1초에 5니까 2초에 10 이어야됨 원래 정상적인 상황이면
    // 근데 만약에 2초에 5만큼도 못간다면 jam 된 상황임


    [Tooltip("jam detection interval")]
    public float jamtimeoffset = 0.5f;



    [SerializeField] private GameObject selectionindicator;
    //attach selection circle 


    [SerializeField] private GameObject MinimapIconCanvas; //this is the canvas that contains the rectangle minimap icon, and will be attached to each unit
    //is only visible through the minimap camera










    public void SetSelected(bool asdf)
    {
        selectionindicator.SetActive(asdf);
        //asdf is set to true in the unitselection script when the selectionbox includes a unit
        //turn on the selection indicator circle

    }

    public void WheretoMove(Vector2 kkk)
    {
        movetohere = new Vector2(kkk.x, kkk.y);
        //좌표를 받아옴
        ismoving = true;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectionindicator.SetActive(false);
        //selection circle deactivate at the start of the game so it won't show


        GameObject minimapicon = Instantiate(MinimapIconCanvas, gameObject.transform);//create a minimap icon (green square) for each unit and make it a child of this gameobject
        Vector3 parentscale = gameObject.transform.lossyScale; //lossy scale is just the final scale.
        minimapicon.transform.localScale = new Vector3(1 / parentscale.x, 1 / parentscale.y, 1 / parentscale.z);

        //so local scale is literally 1,1,1 by default, so it follows the parent, so if the parent's scale is 3,3,3, then the child's scale becomes 3,3,3, as well, 
        //but then if you set the local scale to like lets say 1/3,1/3,1/3, then the resulting final scale of the child will be 
        //1,1,1

        //so basically final scale = local scale * parent scale
        //this is more complicated than it should be bro
        //why can't you just set the final scale like fuck this bro lol whatever

    }

    // Update is called once per frame
    void Update()
    {

        //code for movement and checking jams

        if (ismoving == true)
        {
            if (timerforjammed == 0)
            {
                mylastlocation = transform.position;
            }

            timerforjammed += Time.deltaTime;



            transform.position = Vector3.MoveTowards(transform.position, movetohere, movespd * Time.deltaTime);
            //code for movement



            if (Vector3.Distance(transform.position, movetohere) <= 0)
            {
                ismoving = false;
                timerforjammed = 0;
            }

            //gonna check for if the object is jammed
            //so basically just set the timer for 3 seconds to measure the starting point and the 
            //endpoint after 3 seconds of travel
            //and then if the difference was bigger than the offset, recalculate that point as the starting point
            //and measure again 3 seconds later 
            //and if the measurement was smaller than the offset, then it's stuck so make it stop moving 
            //by setting ismoving = false so that it won't keep moving and reset the timer for the future movements




            if (timerforjammed >= jamtimeoffset)
            //2초에 이만큼 못가면 끼인거임 반면에 가면 아직 가고있는거임
            {

                mycurrentlocation = transform.position;

                if (Vector2.Distance(mycurrentlocation, mylastlocation) < jamdistanceoffset) //jammed
                {
                    ismoving = false;
                    timerforjammed = 0;
                }


                else
                {
                    timerforjammed = 0;
                }



            }
        }


        //code for bullet firing 





    }


    void OnDestroy()
    {
        ismoving = false;
        timerforjammed = 0;

        UnitSelection unitselectionscript = FindAnyObjectByType<UnitSelection>();




        unitselectionscript?.selectedunitscripts.Remove(this);

        unitselectionscript?.StartCoroutine(unitselectionscript.RecalculateSelectionCoroutine());
        


        //it searches if the list has this unit and if so, removes it from the list 


        //will result in an error if you don't add the null conditional operator 
        //cuz if you don't find unitselection, unity doesn't know what you're talking about when you say
        //selectedunitscripts.Remove() cuz that's null reference error

        //so you need to check if findanyobjectbytype is not null, and THEN do the rest. 

        //null check checks for the existence of the thing directly before the question mark (just that one thing)


    }



}



