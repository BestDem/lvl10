using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DoorOpen : MonoBehaviour, IUsableObject
{
    //[SerializeField] private Transform door;
    [SerializeField] private Animator animator;
    [SerializeField] private bool isOpen = false;
    private bool canOpen = true;
    
    public void ChangeCanUse(bool iscan)
    {
        canOpen = iscan;
    }

    public void OnInteract()
    {
        if(canOpen)
        {
            if(isOpen)
            {
                SoundController.singletonSound.Play3DSongByIndex(Random.Range(1,2), transform.position);
                animator.SetFloat("isOpen", -1);
                isOpen = false;
                //door.transform.Rotate(0, 0, 0, Space.World);
            }
            else
            {
                SoundController.singletonSound.Play3DSongByIndex(Random.Range(1,2), transform.position);
                animator.SetFloat("isOpen", 1);
                isOpen = true;
            }
        }
    }

    public bool canUse()
    {
        return canOpen;
    }
} 
