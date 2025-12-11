using System.Collections.Generic;
using UnityEngine;

public class BottomMultipleSelection : MonoBehaviour
{

    //this script is gonna control the enable/disable of the bottom panel according to how many units are selected.
    //also handle bottom multiple unit selected panel logic

    public UnitSelection unitselectionscriptinstance;

    public GameObject multipleselectedunitspanel;

    public GameObject singleselectedunitpanel;

    private List<Unit> myselectedunitslist;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        unitselectionscriptinstance.myselectedunitsdelegate += selectedunitsreceiverfunction;
        multipleselectedunitspanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }


    private void selectedunitsreceiverfunction(List<Unit> receivedselectedunits)
    {
        myselectedunitslist = receivedselectedunits;

        foreach (Transform icontransform in multipleselectedunitspanel.transform)
        {
            Destroy(icontransform.gameObject);
        }



        if (myselectedunitslist.Count >= 2)
        {
            singleselectedunitpanel.SetActive(false);
            multipleselectedunitspanel.SetActive(true);


            foreach (Unit asdf in myselectedunitslist)
            {
                Instantiate(asdf.unitinfoSOInstance.uniticon, multipleselectedunitspanel.transform);
            }


        }

        else if (myselectedunitslist.Count < 2) // 0 or 1
        {
            singleselectedunitpanel.SetActive(true);
            multipleselectedunitspanel.SetActive(false);
        }

    }

    void OnDisable()
    {
        unitselectionscriptinstance.myselectedunitsdelegate -= selectedunitsreceiverfunction;
    }


}
