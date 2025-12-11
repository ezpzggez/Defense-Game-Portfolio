using UnityEngine;

public class WispSpawner : MonoBehaviour
{
    public GameObject mywispprefab;

    public RoundinfoPanelScript roundinfopanelscriptinstance;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    // so basically gotta spawn 5 of them at the start of the game, and then 2 of them every 60 seconds.
    {

        roundinfopanelscriptinstance.roundinfodelegate += roundstartedreceiverfunctionforwispspawner;


        SpawnWisp();
        SpawnWisp();
        SpawnWisp();
        SpawnWisp();
        SpawnWisp();

        //instead of making some code so that spawnwisp(5) will work, just fucking spam it 5 times LOOOOOOOOOOL

    }

    // Update is called once per frame
    void Update()
    // so basically gotta spawn 5 of them at the start of the game, and then 2 of them every 60 seconds.

    {

    }


    void SpawnWisp()
    {
        Instantiate(mywispprefab, transform.position, transform.rotation);
        //spawn at the position of the wispspawnpoint that this script is attached to
    }




    void roundstartedreceiverfunctionforwispspawner(int receivedround)
    {
        SpawnWisp();
        SpawnWisp();
    }





}
