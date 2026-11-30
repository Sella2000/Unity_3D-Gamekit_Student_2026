using UnityEngine;
using FMOD.Studio;
using FMODUnity;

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
        //myNumber += 12;
        //AddNumberToTotal(1);

        //Debug.Log(myNumber);
    }

    private int AddNumberToTotal(int numberToAdd)
    {
        return (numberToAdd + myNumber);
    }

    private PLAYBACK_STATE GetPlaybackState(EventInstance ourEvent)
    {
        ourEvent.getPlaybackState(out PLAYBACK_STATE state);
        return state;
    }

    public void PrintDebugMessage(string message)
    {
        Debug.Log(message);
    }
}
