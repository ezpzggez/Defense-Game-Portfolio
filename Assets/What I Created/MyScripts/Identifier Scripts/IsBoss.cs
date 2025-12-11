using System;
using UnityEngine;

public class IsBoss : MonoBehaviour
{

    public Action<Vector3> ondestroydelegateforboss;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnDestroy()
    {
        ondestroydelegateforboss?.Invoke(transform.position);
    }

}
