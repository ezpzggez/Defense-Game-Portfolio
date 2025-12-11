using UnityEngine;

public class CameraEdgeScrolling : MonoBehaviour
{

    public Camera maincamera;

    public Camera minimapcamera;

    public float cameramovespd = 50f;

    private bool moved = false;


    float halfmaincameraheight;

    float halfmaincamerawidth;

    float halfminimapcameraheight;

    float halfminimapcamerawidth;

    Vector2 minimapcameracenter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        halfmaincameraheight = maincamera.orthographicSize;
        halfmaincamerawidth = halfmaincameraheight * maincamera.aspect;

        halfminimapcameraheight = minimapcamera.orthographicSize;
        halfminimapcamerawidth = halfminimapcameraheight * minimapcamera.aspect;


        minimapcameracenter = minimapcamera.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = maincamera.transform.position;
        //future note: so you can't just change the component of a transform.position directly like
        // for ex) transform.position.x directly because of some reason
        // but you can change the whole thing transform.position vector3 directly. so you need to do 
        // a few steps.

        if (Input.mousePosition.y >= Screen.height - 2f) //just because the computer system won't let us reach exactly the top of the screen
        {
            pos.y += cameramovespd * Time.deltaTime;
            moved = true;
        }

        if (Input.mousePosition.y <= 0)
        {
            pos.y -= cameramovespd * Time.deltaTime;
            moved = true;

        }

        if (Input.mousePosition.x >= Screen.width - 1f)
        {
            pos.x += cameramovespd * Time.deltaTime;
            moved = true;

        }

        if (Input.mousePosition.x <= 0)
        {
            pos.x -= cameramovespd * Time.deltaTime;
            moved = true;
        }


        if (moved == true)
        {
            maincamera.transform.position = pos;
            moved = false;
        }

        //errorfix: need to normalize when moving diagonally

    }


    void LateUpdate() //for main camera viewport clamping inside the minimap viewport
    {
        Vector3 pos = maincamera.transform.position;


        pos.x = Mathf.Clamp(pos.x, minimapcameracenter.x - halfminimapcamerawidth + halfmaincamerawidth, minimapcameracenter.x + halfminimapcamerawidth - halfmaincamerawidth);
        pos.y = Mathf.Clamp(pos.y, minimapcameracenter.y - halfminimapcameraheight + halfmaincameraheight, minimapcameracenter.y + halfminimapcameraheight - halfmaincameraheight);

        maincamera.transform.position = pos;






    }



}
