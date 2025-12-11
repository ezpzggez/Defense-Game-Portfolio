using Unity.Mathematics;
using UnityEngine;

public class SpawnBossesScript : MonoBehaviour
{

    public RoundinfoPanelScript roundinfopanelscriptinstance;

    public Transform bossspawnpointtransform;

    public GameObject boss1prefab;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        roundinfopanelscriptinstance.roundinfodelegate += roundinforeceiverfunctionforbossspawn;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void roundinforeceiverfunctionforbossspawn(int receivedround)
    {
        if (receivedround == 10)
        {
            Instantiate(boss1prefab, bossspawnpointtransform.position, quaternion.identity);
        }

        if (receivedround == 20)
        {
            //spawn boss 2
        }

        if (receivedround == 30)
        {
            //spawn boss 3
        }

        // ... etc
    }
}
