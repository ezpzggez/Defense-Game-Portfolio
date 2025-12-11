using UnityEngine;
using TMPro;

public class RoundinfoPanelScript : MonoBehaviour
{

    public delegate void roundinfodelegatetype(int asdf); //declare delegate type

    public event roundinfodelegatetype roundinfodelegate; //declare delegate

    //subscribed functions are in: 
    //spawnbossesscript, gameover, wispspawner



    public TMP_Text enemycountertext;
    public TMP_Text timertext;

    public TMP_Text roundtext;


    private int enemycounter = 0;

    private float timertime = 60f;

    public int round = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //gonna use tags to find enemies and count for enemies every frame
        enemycounter = GameObject.FindGameObjectsWithTag("EnemyTag").Length;
        enemycountertext.text = $"Unit Count : {enemycounter}";



        //logic for timer

        timertime -= Time.deltaTime;

        if (timertime <= 0)
        {
            round++;
            timertime = 60f;

            roundinfodelegate.Invoke(round); //invoke every time the round gets changed
        }

        timertext.text = $"Round Timer : {(int)timertime}";


        roundtext.text = $"Round : {round}";

    }
    




}
