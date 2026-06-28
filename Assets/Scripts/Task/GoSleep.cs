using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoSleep : TestTask, IUsableObject
{
    [SerializeField] private GameObject colliderTask;

    public bool canUse()
    {
        return true;
    }

    public override void FinishTask()
    {
        colliderTask.SetActive(true);
    }

    public void OnInteract()
    {
        FinishTask();
        colliderTask.SetActive(true);
    }

    public override void StartTask()
    {
        colliderTask.SetActive(false);
        task = "Время поспать";
    }

    public override void UpdateTask()
    {
        
    }
}
