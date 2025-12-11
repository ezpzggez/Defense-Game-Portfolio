using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class SampleUnitsPlacement : MonoBehaviour
{
    //normals
    public GameObject circleturretsample;
    public GameObject triangleturretsample;
    public GameObject squareturretsample;
    public GameObject redcolorturretsample;
    public GameObject greencolorturretsample;
    public GameObject bluecolorturretsample;
    public GameObject blackcolorturretsample;
    public GameObject whitecolorturretsample;

    //magics

    public GameObject redcircleturretsample;
    public GameObject redtriangleturretsample;
    public GameObject redsquareturretsample;
    public GameObject greencircleturretsample;
    public GameObject greentriangleturretsample;
    public GameObject greensquareturretsample;
    public GameObject bluecircleturretsample;
    public GameObject bluetriangleturretsample;
    public GameObject bluesquareturretsample;
    public GameObject halfblackhalfwhiteturretsample;

    //rares


    public GameObject goldfishturretsample;
    public GameObject houseturretsample;
    public GameObject milkturretsample;
    public GameObject oreoturretsample;
    public GameObject rhombusturretsample;

    public GameObject saladturretsample;
    public GameObject sphereturretsample;
    public GameObject starturretsample;
    public GameObject swimmingpoolturretsample;
    public GameObject tomatoturretsample;
    public GameObject watertankturretsample;


    //uniques

    public GameObject fishinwaterturretsample;
    public GameObject mansionturretsample;
    public GameObject oreoandmilkturretsample;
    public GameObject tomatosaladturretsample;




    //measures

    public int xleftstartingpoint = -45;

    public int ytopstartingpoint = -51;




    public int ingredientxpaddingfornormals = 7;




    public int resultdistancefromleftx = 25; //결과물은 맨 왼쪽에서 오른쪽으로 25

    public int ypadding = 5;



    public int nextrowxdistance = 30;


    public int ingredientxspacetotal = 21;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //the magic recipes

        List<GameObject> mynormalshapeslist = new List<GameObject>()
        {
            circleturretsample,
            triangleturretsample,
            squareturretsample,
            circleturretsample,
            triangleturretsample,
            squareturretsample,
            circleturretsample,
            triangleturretsample,
            squareturretsample,
        };

        for (int i = 0; i < mynormalshapeslist.Count; i++)
        {
            Instantiate(mynormalshapeslist[i], new Vector3(xleftstartingpoint + ingredientxpaddingfornormals, ytopstartingpoint - (i * ypadding), 0), Quaternion.identity);
        }

        //세로로 모양 나열, 동그라미 세모 네모.. 동그라미 세모 네모...





        List<GameObject> mynormalcolorslist = new List<GameObject>()
        {
            redcolorturretsample,
            redcolorturretsample,
            redcolorturretsample,
            greencolorturretsample,
            greencolorturretsample,
            greencolorturretsample,
            bluecolorturretsample,
            bluecolorturretsample,
            bluecolorturretsample
        };

        for (int i = 0; i < mynormalcolorslist.Count; i++)
        {
            Instantiate(mynormalcolorslist[i], new Vector3(xleftstartingpoint + (2 * ingredientxpaddingfornormals), ytopstartingpoint - (i * ypadding), 0), Quaternion.identity);
        }

        //세로로 색깔 나열, 빨강 빨강 빨강, 초록 초록 초록...





        List<GameObject> myblackandwhitecolorslist = new List<GameObject>()
        {
            blackcolorturretsample,
            whitecolorturretsample
        };


        for (int i = 0; i < myblackandwhitecolorslist.Count; i++)
        {
            Instantiate(myblackandwhitecolorslist[i], new Vector3(xleftstartingpoint + ((i + 1) * ingredientxpaddingfornormals), ytopstartingpoint - (mynormalshapeslist.Count * ypadding), 0), Quaternion.identity);
        }







        //the magic results

        List<GameObject> mymagiclist = new List<GameObject>()
        {
            redcircleturretsample,
            redtriangleturretsample,
            redsquareturretsample,
            greencircleturretsample,
            greentriangleturretsample,
            greensquareturretsample,
            bluecircleturretsample,
            bluetriangleturretsample,
            bluesquareturretsample,
            halfblackhalfwhiteturretsample
        };

        for (int i = 0; i < mymagiclist.Count; i++)
        {
            Instantiate(mymagiclist[i], new Vector3(xleftstartingpoint + resultdistancefromleftx, ytopstartingpoint - (i * ypadding), 0f), Quaternion.identity);
        }




        //위에서는 그냥 예외적으로 어차피 magic 은 무조건 2개의 normal 로 이루어지니까 대충 막 한건데

        //아래에서는 몇개의 재료가 필요한지에 따라서 space 를 갯수로 나눌거임

        //공간은 재료칸은 21의 space 가 있음. 이 21 을 나누면됨. 




        //the rare recipes

        List<GameObject> goldfishmergerecipe = new List<GameObject>()
        {
            greencircleturretsample,
            redtriangleturretsample
        };

        for (int i = 0; i < goldfishmergerecipe.Count; i++)
        {
            Instantiate(goldfishmergerecipe[i], new Vector3(xleftstartingpoint + nextrowxdistance + ((i + 1) * (ingredientxspacetotal / (goldfishmergerecipe.Count + 1))), ytopstartingpoint - (0 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }



        List<GameObject> housemergerecipe = new List<GameObject>()
        {
            bluetriangleturretsample,
            redsquareturretsample
        };

        for (int i = 0; i < housemergerecipe.Count; i++)
        {
            Instantiate(housemergerecipe[i], new Vector3(xleftstartingpoint + nextrowxdistance + ((i + 1) * (ingredientxspacetotal / (housemergerecipe.Count + 1))), ytopstartingpoint - (1 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually; for exmaple, this is the second row(using 1)
        }



        List<GameObject> milkmergerecipe = new List<GameObject>()
        {
            whitecolorturretsample,
            whitecolorturretsample,
            squareturretsample
        };

        for (int i = 0; i < milkmergerecipe.Count; i++)
        {
            Instantiate(milkmergerecipe[i], new Vector3(xleftstartingpoint + nextrowxdistance + ((i + 1) * (ingredientxspacetotal / (milkmergerecipe.Count + 1))), ytopstartingpoint - (2 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }

        List<GameObject> oreomergerecipe = new List<GameObject>()
        {
            halfblackhalfwhiteturretsample,
            halfblackhalfwhiteturretsample
        };

        for (int i = 0; i < oreomergerecipe.Count; i++)
        {
            Instantiate(oreomergerecipe[i], new Vector3(xleftstartingpoint + nextrowxdistance + ((i + 1) * (ingredientxspacetotal / (oreomergerecipe.Count + 1))), ytopstartingpoint - (3 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }

        List<GameObject> saladmergerecipe = new List<GameObject>()
        {
            greensquareturretsample,
            greensquareturretsample
        };

        for (int i = 0; i < saladmergerecipe.Count; i++)
        {
            Instantiate(saladmergerecipe[i], new Vector3(xleftstartingpoint + nextrowxdistance + ((i + 1) * (ingredientxspacetotal / (saladmergerecipe.Count + 1))), ytopstartingpoint - (4 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }

        List<GameObject> swimmingpoolmergerecipe = new List<GameObject>()
        {
            bluecircleturretsample,
            bluecircleturretsample
        };

        for (int i = 0; i < swimmingpoolmergerecipe.Count; i++)
        {
            Instantiate(swimmingpoolmergerecipe[i], new Vector3(xleftstartingpoint + nextrowxdistance + ((i + 1) * (ingredientxspacetotal / (swimmingpoolmergerecipe.Count + 1))), ytopstartingpoint - (5 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }

        List<GameObject> tomatomergerecipe = new List<GameObject>()
        {
            redcircleturretsample,
            greentriangleturretsample
        };

        for (int i = 0; i < tomatomergerecipe.Count; i++)
        {
            Instantiate(tomatomergerecipe[i], new Vector3(xleftstartingpoint + nextrowxdistance + ((i + 1) * (ingredientxspacetotal / (tomatomergerecipe.Count + 1))), ytopstartingpoint - (6 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }

        List<GameObject> watertankmergerecipe = new List<GameObject>()
        {
            bluesquareturretsample,
            greencircleturretsample
        };

        for (int i = 0; i < watertankmergerecipe.Count; i++)
        {
            Instantiate(watertankmergerecipe[i], new Vector3(xleftstartingpoint + nextrowxdistance + ((i + 1) * (ingredientxspacetotal / (watertankmergerecipe.Count + 1))), ytopstartingpoint - (7 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }
















        //the rare results


        List<GameObject> myrareslist = new List<GameObject>() //excluded the sphere, rhombus, and star
        {
            goldfishturretsample,
            houseturretsample,
            milkturretsample,
            oreoturretsample,
            saladturretsample,
            swimmingpoolturretsample,
            tomatoturretsample,
            watertankturretsample
        };

        for (int i = 0; i < myrareslist.Count; i++)
        {
            Instantiate(myrareslist[i], new Vector3(xleftstartingpoint + resultdistancefromleftx + nextrowxdistance, ytopstartingpoint - (i * ypadding), 0f), Quaternion.identity);
        }









        //the unique recipes

        
        List<GameObject> fishinwaterrecipe = new List<GameObject>()
        {
            watertankturretsample,
            goldfishturretsample
        };

        for (int i = 0; i < fishinwaterrecipe.Count; i++)
        {
            Instantiate(fishinwaterrecipe[i], new Vector3(xleftstartingpoint + (2 * nextrowxdistance) + ((i + 1) * (ingredientxspacetotal / (fishinwaterrecipe.Count + 1))), ytopstartingpoint - (0 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }

        List<GameObject> mansionrecipe = new List<GameObject>()
        {
            houseturretsample,
            swimmingpoolturretsample
        };

        for (int i = 0; i < mansionrecipe.Count; i++)
        {
            Instantiate(mansionrecipe[i], new Vector3(xleftstartingpoint + (2 * nextrowxdistance) + ((i + 1) * (ingredientxspacetotal / (mansionrecipe.Count + 1))), ytopstartingpoint - (1 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }

        List<GameObject> oreoandmilkrecipe = new List<GameObject>()
        {
            oreoturretsample,
            milkturretsample
        };

        for (int i = 0; i < oreoandmilkrecipe.Count; i++)
        {
            Instantiate(oreoandmilkrecipe[i], new Vector3(xleftstartingpoint + (2 * nextrowxdistance) + ((i + 1) * (ingredientxspacetotal / (oreoandmilkrecipe.Count + 1))), ytopstartingpoint - (2 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }

        List<GameObject> tomatosaladrecipe = new List<GameObject>()
        {
            tomatoturretsample,
            saladturretsample
        };

        for (int i = 0; i < tomatosaladrecipe.Count; i++)
        {
            Instantiate(tomatosaladrecipe[i], new Vector3(xleftstartingpoint + (2 * nextrowxdistance) + ((i + 1) * (ingredientxspacetotal / (tomatosaladrecipe.Count + 1))), ytopstartingpoint - (3 * ypadding), 0f), Quaternion.identity); //the y padding gonna be set manually
        }





        //the unique results


        List<GameObject> myuniqueslist = new List<GameObject>()
        {
            fishinwaterturretsample,
            mansionturretsample,
            oreoandmilkturretsample,
            tomatosaladturretsample
        };

        for (int i = 0; i < myuniqueslist.Count; i++)
        {
            Instantiate(myuniqueslist[i], new Vector3(xleftstartingpoint + resultdistancefromleftx + (2 * nextrowxdistance), ytopstartingpoint - (i * ypadding), 0f), Quaternion.identity);
        }





    }

    // Update is called once per frame
    void Update()
    {

    }
    

}
