using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadioTrigger : MonoBehaviour,IUsableObject
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioLowPassFilter audioLowPass;
    private bool isOn = false;
    private bool isOutRoomOFF = false;
    private bool isOutRoomON = false;

    public bool canUse()
    {
        return true;
    }

    public void OnInteract()
    {
        if(isOn)
        {
            isOn = false;
            audioSource.Play();
        }
        else
        {
            isOn = true;
            audioSource.Stop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            isOutRoomON = true;
            isOutRoomOFF = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            isOutRoomOFF = true;
            isOutRoomON = false;
        }
    }

    private void Update()
    {
        if(isOutRoomON)
        {
            audioLowPass.cutoffFrequency = Mathf.MoveTowards(audioLowPass.cutoffFrequency, 22000, 3300f * Time.deltaTime);
            if(audioLowPass.cutoffFrequency == 22000)
                isOutRoomON = false;
        }
        if(isOutRoomOFF)
        {
            audioLowPass.cutoffFrequency = Mathf.MoveTowards(audioLowPass.cutoffFrequency, 300, 3300f * Time.deltaTime);
            if(audioLowPass.cutoffFrequency == 300)
                isOutRoomOFF = false;
        }
    }
}
