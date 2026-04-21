using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Task
{
    public string taskName;
    public bool isCompleted;
    public GameObject UI;

    public Task(string name, GameObject loc)
    {
        taskName = name;
        isCompleted = false;
        UI = loc;
    }
}
