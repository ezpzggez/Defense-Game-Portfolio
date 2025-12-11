using Unity.VisualScripting;
using UnityEngine;

public class Gameover : MonoBehaviour
{

    public RoundinfoPanelScript roundinfopanelscriptinstance;

    private GameObject[] enemies;
    //the array of enemy gameobjects

    public float maxenemiesallowed = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        roundinfopanelscriptinstance.roundinfodelegate += roundinforeceiverfunctionforgameoverbosscheck;
    }

    // Update is called once per frame
    void Update()
    {
        enemies = GameObject.FindGameObjectsWithTag("EnemyTag");
        //the array of enemy gameobjects

        if (enemies.Length >= maxenemiesallowed)
        {
            gameovergg();
        }



    }

    //possible efficiency update by referring to roundinfopanelscript's enemy number information



    public void gameovergg()
    //the game over function debug.logs 'gameover' and destroys all enemies and player units
    {
        Debug.Log("Game Over, enemies over 100 or boss not dead yet");

        foreach (GameObject asdf in enemies)
        {
            Destroy(asdf);
            //destroy all enemies
        }

        GameObject[] turrets = GameObject.FindGameObjectsWithTag("MyUnitTag");
        foreach (GameObject asdf in turrets)
        {
            Destroy(asdf);
            //destroy all turrets
        }
    }


    void roundinforeceiverfunctionforgameoverbosscheck(int receivedround)
    {
        if (receivedround >= 15)
        {
            if (FindAnyObjectByType<IsBoss1>() != null)
            {
                gameovergg();
            }
        }

        // if (receivedround >= 25)
        // {
        //     if (FindAnyObjectByType<IsBoss2>() != null)
        //     {
        //         gameovergg();
        //     }
        // }

        // if (receivedround >= 35)
        // {
        //     if (FindAnyObjectByType<IsBoss3>() != null)
        //     {
        //         gameovergg();
        //     }
        // }

        // ... etc
    }

}
