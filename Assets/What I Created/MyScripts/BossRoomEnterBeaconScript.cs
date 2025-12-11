using Unity.VisualScripting;
using UnityEngine;

public class BossRoomEnterBeaconScript : MonoBehaviour
{

    public Transform bossroomspawnpointtransform;


    void OnTriggerEnter2D(Collider2D collision) // 'collision' is just the 'other' object you collided with, not this object
    {
        if (collision.GetComponent<Unit>() != null)
        {
            collision.GetComponent<Transform>().position = bossroomspawnpointtransform.position + (Vector3)Random.insideUnitCircle;
            collision.GetComponent<Unit>().ismoving = false;
        }
        
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
