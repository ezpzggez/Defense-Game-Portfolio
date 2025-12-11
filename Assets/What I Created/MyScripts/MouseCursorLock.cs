using UnityEngine;

public class MouseCursorLock : MonoBehaviour
{

    //THIS SCRIPT WILL LOCK THE MOUSE CURSOR INSIDE THE GAME WHEN YOU PLAY IT
    //EASIER FOR SCREEN EDGE SCROLLING, ETC


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
