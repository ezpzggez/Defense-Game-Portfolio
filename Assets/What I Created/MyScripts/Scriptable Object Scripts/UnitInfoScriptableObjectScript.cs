using UnityEngine;



[CreateAssetMenu(fileName = "instance of unitinfo scriptable object", menuName = "ScriptableObjects Instances/UnitInfo instance", order = 0)]
public class UnitInfoScriptableObjectScript : ScriptableObject
{

    public string unitname = "";

    public string unitclass = "";

    public float unitdamage = 0;

    public GameObject unitbulletprefab;

    public float unitrange;

    public float unitshootinterval;

    public float unitbulletspeed;

    public GameObject uniticon;









}



