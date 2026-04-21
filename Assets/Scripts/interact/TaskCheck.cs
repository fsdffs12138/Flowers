using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskCheck : MonoBehaviour
{
    public GameObject task;

    private bool isPlayerInTrigger = false;

    public Animator animator;
    void Start()
    {
        
    }

    void Update()
    {
        if (isPlayerInTrigger && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E key is pressed while player is within the trigger of " + gameObject.name);
            if (gameObject.name == TaskManager.TaskName)
            {
                animator.SetBool(gameObject.name, true);
                task.SetActive(true);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInTrigger = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInTrigger = false;
        }
    }
}
