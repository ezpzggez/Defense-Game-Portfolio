using UnityEngine;

public class Boss1Script : MonoBehaviour
{

    public float boss1maxhealth;

    public float boss1currenthealth;

    public HealthBarScriptForBosses boss1healthbarscript;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<IsBullet>() != null)
        {
            boss1currenthealth -= other.GetComponent<BulletScript>().mybulletdamage;


            Destroy(other.gameObject);

            boss1healthbarscript.changehealthbar(boss1currenthealth, boss1maxhealth);
            //update health bar logic
        }
        
        if (boss1currenthealth <= 0)
        {
            Destroy(gameObject);
        }

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boss1currenthealth = boss1maxhealth;
    }

    // Update is called once per frame
    void Update()
    {

    }
    

}
