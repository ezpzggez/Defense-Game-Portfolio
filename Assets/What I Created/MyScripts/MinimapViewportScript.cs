using UnityEngine;
using UnityEngine.UI;

public class MinimapViewportScript : MonoBehaviour
{

    public Camera maincamera;

    public Camera minimapcamera;

    float maincameraheight;

    float maincamerawidth;

    float minimapcameraheight;

    float minimapcamerawidth;

    float maincamminimapcamratioheight;

    float maincamminimapcamratiowidth;


    public RectTransform minimaprecttransform;

    private RectTransform viewportrecttransform;



    private Vector3 minimapcameraoriginworldposition; //(0,0)


    //so this script just sets the viewport size of the minimap to be proportional to the size of the main camera versus the minimap camera.

    //also this script changes the viewport of the minimap according to the main camera's position.





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {



        maincameraheight = 2f * maincamera.orthographicSize;
        maincamerawidth = maincameraheight * maincamera.aspect;

        minimapcameraheight = 2f * minimapcamera.orthographicSize;
        minimapcamerawidth = minimapcameraheight * minimapcamera.aspect;




        maincamminimapcamratioheight = maincameraheight / minimapcameraheight; // 3/10

        maincamminimapcamratiowidth = maincamerawidth / minimapcamerawidth;



        viewportrecttransform = GetComponent<RectTransform>(); //just caching for efficiency






        viewportrecttransform.sizeDelta = new Vector2(minimaprecttransform.rect.width * maincamminimapcamratiowidth, minimaprecttransform.rect.height * maincamminimapcamratioheight);

        //minimap camera & maincamera 의 비율을 이용해서 minimap ui 의 값을 알고 있으니 viewport 의 값을 비례식으로 구한거임.


        minimapcameraoriginworldposition = minimapcamera.ViewportToWorldPoint(new Vector3(0, 0, -minimapcamera.transform.position.z));
        
        //caching the minimapcamera's (0,0) viewport position to world position for use in update()




    }

    // Update is called once per frame
    void Update()
    {

        Vector2 viewportpositioncalculation = new Vector2((((maincamera.transform.position.x - minimapcameraoriginworldposition.x) / minimapcamerawidth) -0.5f) * minimaprecttransform.rect.width, (((maincamera.transform.position.y - minimapcameraoriginworldposition.y) / minimapcameraheight) -0.5f) * minimaprecttransform.rect.height);

        viewportrecttransform.anchoredPosition = new Vector2(Mathf.Clamp(viewportpositioncalculation.x, -minimaprecttransform.rect.width / 2 + viewportrecttransform.rect.width / 2, minimaprecttransform.rect.width / 2 - viewportrecttransform.rect.width / 2), Mathf.Clamp(viewportpositioncalculation.y, -minimaprecttransform.rect.height / 2 + viewportrecttransform.rect.height / 2, minimaprecttransform.rect.height / 2 - viewportrecttransform.rect.height / 2));




    }
    

}
