using UnityEngine;

public class WS32 : MonoBehaviour
{
    public GameObject ws3;
    public string message;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ws3.GetComponent<WS3>().PrintDebugMessage(message);
        //AudioManager.instance.PlaySound("BattleCry");
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
