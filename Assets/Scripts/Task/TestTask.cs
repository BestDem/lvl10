using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TestTask : MonoBehaviour
{
    public string task;
    public abstract void StartTask();
    public abstract void UpdateTask();
    public abstract void FinishTask();

}
