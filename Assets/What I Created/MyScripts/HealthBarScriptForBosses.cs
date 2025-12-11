using UnityEngine;
using UnityEngine.UI;



public class HealthBarScriptForBosses : MonoBehaviour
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

    public void changehealthbar(float receivedcurrenthealth, float receivedmaxhealth)
    {
        myhealthfillimage.fillAmount = receivedcurrenthealth / receivedmaxhealth;
        myhealthfillimage.color = mygradient.Evaluate(receivedcurrenthealth / receivedmaxhealth);
    }
}
