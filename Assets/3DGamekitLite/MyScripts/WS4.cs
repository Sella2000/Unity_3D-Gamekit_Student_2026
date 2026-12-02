using UnityEngine;
using System;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;

public class WS4 : MonoBehaviour
{
    
    public static WS4 Instance;
    
    public int nummer;
    
    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>(); 
    
    private VCA vcaVariable;
     
     public EventReference eventRef;
     private EventInstance eventInstance;
 
     private void Awake()
     {
         if (Instance != null && Instance != this)
         {
             Destroy(this.gameObject);
         }
         else
         {
             Instance = this;
             DontDestroyOnLoad(this.gameObject);
         }
     }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vcaVariable = RuntimeManager.GetVCA( "vca:/Music"); //<---(link to fmod goes here)
        vcaDictionary.Add("Master", vcaVariable);

        eventInstance = RuntimeManager.CreateInstance(eventRef);

        eventInstance.getDescription(out EventDescription eventDescription);
        eventDescription.getPath(out string path);
        Debug.Log(path);
        Debug.Log(eventRef.Path);

    }

    public void MyPublicMethod()
    {
        if (vcaDictionary.ContainsKey("Master"))
        {
            vcaDictionary["Master"].setVolume(1);
            vcaDictionary["Master"].getVolume(out float volume);
            vcaDictionary.Remove(key: "Master");
        }
    }
    
    
}
