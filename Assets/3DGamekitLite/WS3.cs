using UnityEngine;

public class WS3 : MonoBehaviour
{
    private int myNumber = 7;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(myNumber);
        
        AddNumberToTotal(0);
    }

    // Update is called once per frame
    void Update()
    {
        AddNumberToTotal(1);
    }

    private void AddNumberToTotal(int numberToAdd)
    {
        myNumber += numberToAdd;
        Debug.Log(myNumber);
    }
    
}
