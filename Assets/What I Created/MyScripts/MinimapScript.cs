using UnityEngine;
using UnityEngine.EventSystems;

public class MinimapScript : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Camera maincamera;

    public Camera minimapcamera;

    public RectTransform minimapviewport;

    private float minimaprecttransformwidth;

    private float minimaprecttransformheight;

    private Vector2 localpositiononminimap;

    private RectTransform minimaprecttransform;





    /* 대충 설명을 하자면, 
    그니까 minimapcamera 가 screen 이 아니라 rendertexture 에 render 를 하는데 
    이 rendertexture 의 크기가 256 x 256 임. 그래서 이 minimap 의 크기를 256 x 256 으로 해놨음. 따라서 지금 1대1 대응이 되는 상황인데 
    여기서 모든 ui 는 클릭에 대해 반응하는 나름의 event 비슷한 시스템을 가지고 있음. 
    그래서 그걸 받기위해서 interface 들을 implement 하고 
    클릭을 했을때 좌표를 recttransform 상 어디있는지를 변환할수가있음. screen point 마우스 좌표를 recttransform 마우스 좌표로 변환한거임. 
    이거를갖다가 이제 이 가운데에 pivot 이 있기때문에 가운데를 (0,0)으로 놓고 예를들어서 뭐 (-72.5, 134) 이런식으로 나올거임 값이. 
    그러면 이거를 normalize 해서 왼쪽 아래를 (0,0), 오른쪽 위를 (1,1)으로 놓는 normalize 를 하면 
    이제 그 normalized rectransform position 이 사실상 minimap camera 의 viewport 의 위치와 같음(camera viewport 위치는 normalized vector를 사용함)
    그래서 그거를 갖다가 이제 cameratoworldpoint 를 써서 실제 world point 를 알아내는거임 왜냐, 이 recttransform 과 실제 camera viewport 가 비율이 일치하기떄문에,
    그렇게 할수가있음 그래서 실제 이 camera viewport 에서 cameratoworldpoint 를 하는데 그 와중에 z 는 카메라들은 한 10 이렇게 떨어져있는데 그걸 양수(distance) 로 넣어야되서 
    그냥 마이너스 붙이고 한거고 대충 그렇게 해서 
    실제 world coordinate 를 알아낼수있음 그러면 내 main camera 를 그쪽으로 옮기는거임. z 좌표는 그대로 놔둔채로. 
    그렇게 해서 한 4단계를 거쳐서 이렇게 카메라를 움직인거임. 박수.
    */



    //this script changes the viewport according to where you click on the minimap
    //and also updates the main camera to move to where you clicked on the minimap





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        minimaprecttransform = GetComponent<RectTransform>(); //just caching

        minimaprecttransformwidth = minimaprecttransform.rect.width;

        minimaprecttransformheight = minimaprecttransform.rect.height;


        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnPointerDown(PointerEventData receivedpointereventdata) //executes every mouse click down
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(minimaprecttransform, receivedpointereventdata.position, null, out localpositiononminimap);
        //received the local position on minimap based on your screen space mouse click.


        Vector2 clampedlocalpositiononminimap = new Vector2(Mathf.Clamp(localpositiononminimap.x,-minimaprecttransform.rect.width/2 + minimapviewport.rect.width/2 , minimaprecttransform.rect.width/2 - minimapviewport.rect.width/2), Mathf.Clamp(localpositiononminimap.y,-minimaprecttransform.rect.height/2 + minimapviewport.rect.height/2 , minimaprecttransform.rect.height/2 - minimapviewport.rect.height/2));
        //clamp it so that the viewport doesn't go outside the minimap

        minimapviewport.anchoredPosition = clampedlocalpositiononminimap;
        //change minimap viewport







        float normalizedlocalpositionx = ((clampedlocalpositiononminimap.x + (minimaprecttransformwidth / 2)) / minimaprecttransformwidth);
        float normalizedlocalpositiony = ((clampedlocalpositiononminimap.y + (minimaprecttransformheight / 2)) / minimaprecttransformheight);


        Vector3 ViewportToWorldPoint = minimapcamera.ViewportToWorldPoint(new Vector3(normalizedlocalpositionx, normalizedlocalpositiony, -minimapcamera.transform.position.z));

   
        maincamera.transform.position = new Vector3(ViewportToWorldPoint.x, ViewportToWorldPoint.y, maincamera.transform.position.z); //need to change the maincamera's z value to stay constant, because the new world point will be 0 cuz that's where the gameobjects are.

        


    }



    public void OnDrag(PointerEventData receivedpointereventdata2)//executes every mouse drag frame
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(minimaprecttransform, receivedpointereventdata2.position, null, out localpositiononminimap);


        Vector2 clampedlocalpositiononminimap = new Vector2(Mathf.Clamp(localpositiononminimap.x,-minimaprecttransform.rect.width/2 + minimapviewport.rect.width/2 , minimaprecttransform.rect.width/2 - minimapviewport.rect.width/2), Mathf.Clamp(localpositiononminimap.y,-minimaprecttransform.rect.height/2 + minimapviewport.rect.height/2 , minimaprecttransform.rect.height/2 - minimapviewport.rect.height/2));

        Debug.Log(clampedlocalpositiononminimap);


        minimapviewport.anchoredPosition = clampedlocalpositiononminimap;
        //change minimap viewport









        float normalizedlocalpositionx = ((clampedlocalpositiononminimap.x + (minimaprecttransformwidth / 2)) / minimaprecttransformwidth);
        float normalizedlocalpositiony = ((clampedlocalpositiononminimap.y + (minimaprecttransformheight / 2)) / minimaprecttransformheight);

        Vector3 ViewportToWorldPoint = minimapcamera.ViewportToWorldPoint(new Vector3(normalizedlocalpositionx, normalizedlocalpositiony, -minimapcamera.transform.position.z));

        maincamera.transform.position = new Vector3(ViewportToWorldPoint.x, ViewportToWorldPoint.y, maincamera.transform.position.z); //need to change the maincamera's z value to stay constant, because the new world point will be 0 cuz that's where the gameobjects are.

    }


    

}
