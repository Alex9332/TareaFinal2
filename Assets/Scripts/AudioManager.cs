using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public AudioSource audioRoll;
    public AudioSource audioMusic;
    public AudioSource audioHit;
    public AudioSource audioRestLife;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayRollSound()
    {
        audioRoll.Play();
    }

    public void PlayHitSound()
    {
        audioHit.Play();
    }
    
    public void PlayRestLifeSound()
    {
        audioRestLife.Play();
    }
}
