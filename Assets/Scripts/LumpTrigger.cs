using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class LumpTrigger : MonoBehaviour, IUsableObject
{
    [SerializeField] private GameObject activeObject;
    private bool isTurnOn = false;

    public bool canUse()
    {
        return true;
    }

    public void OnInteract()
    {
        if(isTurnOn)
        {
            isTurnOn = false;
            activeObject.SetActive(false);
        }
        else
        {
            isTurnOn = true;
            activeObject.SetActive(true);
        }
    }
}
