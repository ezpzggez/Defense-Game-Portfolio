using UnityEngine;
using UnityEngine.UI;

public class HealthBarScript : MonoBehaviour
{
    public Gradient mygradient;

    private Image myhealthfillimage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myhealthfillimage = GetComponent<Image>();
        myhealthfillimage.color = mygradient.Evaluate(1f);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void changehealthbar(float receivedenemycurrenthealth, float receivedenemymaxhealth)
    {
        myhealthfillimage.fillAmount = receivedenemycurrenthealth / receivedenemymaxhealth;
        myhealthfillimage.color = mygradient.Evaluate(receivedenemycurrenthealth / receivedenemymaxhealth);
    }



}
