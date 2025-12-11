using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject myenemyprefab;
    //attach my enemy prefab in the inspector


    private float timer = 0f;

    public float spawninterval = 1f;
    public float enemyspawnuntil = 40f;

    public float enemyspawnstopuntil = 60f;

    public RoundinfoPanelScript roundinfopanelscriptinstance;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    //yeah so basically 40 seconds spawn 1 enemy each second, 20 seconds rest. just like in nrd.
    {
        if (timer <= enemyspawnuntil)
        {
            if (timer >= spawninterval)
            {
                SpawnEnemy();
                spawninterval ++;
            }
        }

        if (timer > enemyspawnstopuntil)
        {
            timer = 0;
            spawninterval = 1f;
        }


        timer = timer + Time.deltaTime;

    }


    void SpawnEnemy()
    {
        GameObject myenemy = Instantiate(myenemyprefab, transform.position, transform.rotation);
        //spawn at the position of the enemyspawner that this script is attached to

        myenemy.GetComponent<EnemyScript>().enemymaxhealth += roundinfopanelscriptinstance.round * 5;

        //Debug.Log($"spawned enemy health : {myenemy.GetComponent<EnemyScript>().enemymaxhealth}");
    }








}
