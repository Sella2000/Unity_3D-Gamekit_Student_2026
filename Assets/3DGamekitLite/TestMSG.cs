using System;
using UnityEngine;

public class TestMSG : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("So you are testing me?");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("So you are testing me?");
    }
}
