using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TaskController : MonoBehaviour
{
    public static TaskController singltoneTask {get; private set;}
    [SerializeField] private TextMeshProUGUI taskText;
    [SerializeField] private TestTask[] TaskDay1;
    [SerializeField] private Animator animatorTass;
    private int countTask = 0;
    private TestTask currentTask;
    private bool hintTask = true;
    private void Awake()
    {
        singltoneTask = this;
        StartTask();
    }
    public void StartTask()
    {
        animatorTass.SetBool("Task", true);
        currentTask = TaskDay1[countTask];
        taskText.text = currentTask.task;
        currentTask.StartTask();
    }
    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            if(hintTask)
            {
                hintTask = false;
            }
            else
            {
                hintTask = true;
            }
            animatorTass.SetBool("Task", hintTask);
        }

        currentTask.UpdateTask();
    }

    public void DoTask()
    {
        countTask += 1;
        if(countTask == 3)
            Invoke("NextDay", 2f);
        else
            StartTask();
    }
    private void NextDay()
    {
        countTask = 0;
        StartTask();
    }
}
