using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskInteraction : MonoBehaviour
{
    public string taskName;
    public GameObject outline;

    private void OnTriggerEnter(Collider other)
    {
        outlinecheck(other);
        if (other.CompareTag("Player") && !TaskManager.Instance.tasks.Find(t => t.taskName == taskName).isCompleted)
        {
            TaskManager.Instance.CompleteTask();
        }
    }

    private void outlinecheck(Collider other)
    {
        if (other.CompareTag("Player"))
            outline.SetActive(true);
        else
            outline.SetActive(false);
    }
}
