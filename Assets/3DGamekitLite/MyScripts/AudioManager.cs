using NUnit.Framework;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using System.Collections;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    private bool inCombat = false;
    public EventReference eventRef;
    private EventInstance combatInstance;
    
    private Coroutine combatCoroutine;
    
    void Awake()
    {
        if ((instance != null) && (instance != this))
        {
            Destroy(gameObject);
        }
        else if (instance == null || instance != this)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        combatInstance = RuntimeManager.CreateInstance(eventRef);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Combat()
    {
        if (!inCombat == false)
        {
            inCombat = true;
            combatInstance.start();
            combatCoroutine = StartCoroutine(routine:CombatCoroutine());
        }
        else
        {
            StopCoroutine(CombatCoroutine());
            combatCoroutine = StartCoroutine(CombatCoroutine());
        }
    }

    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(3f);
        combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }
    
    //void AudioPlay
    
}
