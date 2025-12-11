using UnityEngine;

public class BossRoomExitBeaconScript : MonoBehaviour
{

    public Transform turretspawnpointtransform;


    void OnTriggerEnter2D(Collider2D collision) // 'collision' is just the 'other' object you collided with, not this object
    {
        if (collision.GetComponent<Unit>() != null)
        {
            collision.GetComponent<Transform>().position = turretspawnpointtransform.position + (Vector3)Random.insideUnitCircle;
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
