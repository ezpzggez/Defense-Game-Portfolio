using UnityEngine;

public class UnitSpawnBeacon : MonoBehaviour
{
    public GameObject[] mybaseturretslist; // list of my turrets gameobjects
    public Transform turretspawnpointtransform;


    //this beacon will take in wisps and destroy them, and then spawn new turrets at the defense site. 

    private void OnTriggerEnter2D(Collider2D collision)
    //collision is just the collider2d of the other object that collided with this
    {
        if (collision.gameObject.GetComponent<IsWisp>() != null)
        {
            SpawnRandomUnit();



            Destroy(collision.gameObject);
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

    public void SpawnRandomUnit()
    {
        int index = Random.Range(0, mybaseturretslist.Length);
        GameObject randomlychosenturret = mybaseturretslist[index];



        Instantiate(randomlychosenturret, turretspawnpointtransform.position + (Vector3)Random.insideUnitCircle, Quaternion.identity);
        //quaternion.identity means quaternion is just unity's way of measuring rotation
        //and quaternion.identity just means 0 rotation

    }

}
