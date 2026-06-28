using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EatMedication : TestTask, IUsableObject
{
    [SerializeField] private GameObject colliderTask;
    public override void StartTask()
    {
        colliderTask.SetActive(false);
        task = "Выпейте таблетки";
    }
    public override void UpdateTask()
    {
        
    }

    public override void FinishTask()
    {
        colliderTask.SetActive(true);
    }

    public bool canUse()
    {
        return true;
    }

    public void OnInteract()
    {
        TaskController.singltoneTask.DoTask();
        FinishTask();
    }
}
