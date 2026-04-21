using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.ParticleSystem;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;
    public List<Task> tasks = new List<Task>();
    public static string TaskName = null;
    private GameObject MaText = null;
    public float timer = 0;

    private bool istime = false;

    public Animator animator;



    public GameObject[] first;
    public GameObject[] second;
    public GameObject[] third;
    public GameObject[] fourth;


    public GameObject note1;
    public GameObject note2;
    public GameObject note3;
    public GameObject note4;

    public GameObject UI1;

    public float TaskDuration;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        ActivateGroup(1);
    }

    private void Update()
    {
        if (timer >= TaskDuration)
        {
            FalidTask();
        }
        if(istime)
        {
            timer += Time.deltaTime;
        }

        if(LevelController.Instance.UndoneTaskNum == 3)
        {
            ActivateGroup(2);
            note1.SetActive(true);
        }

        if (LevelController.Instance.UndoneTaskNum == 5)
        {
            ActivateGroup(3);
            note2.SetActive(true);
        }

        if (LevelController.Instance.UndoneTaskNum == 8)
        {
            ActivateGroup(4);
            note3.SetActive(true);
            note4.SetActive(true);
        }

        if (LevelController.Instance.UndoneTaskNum == 9)
        {
            SceneManager.LoadScene("level2");
        }
    }
    public void GenerateNewTask()
    {
        istime = true;
        int index = Random.Range(0, tasks.Count);
        TaskName = tasks[index].taskName;
        MaText = tasks[index].UI;
        MaText.SetActive(true);
        Debug.Log(TaskName);

    }

    public void CompleteTask()
    {
        timer = 0;
        MaText.SetActive(false);
        animator.SetBool(TaskName, false);
        LevelController.isDoing = false;
        TaskName = null;
        istime = false;
    }

    public void FalidTask()
    {
        istime = false;
        Debug.Log("failed");
        timer = 0;
        LevelController.isDoing = false;
        animator.SetBool(TaskName, false);
        UI1.SetActive(false);
        TaskName = null;
        MaText.SetActive(false);
        LevelController.Instance.UndoneTaskNum++;
    }

    void ActivateGroup(int groupIndex)
    {
        // 确保groupIndex在有效范围内
        if (groupIndex < 1 || groupIndex > 4) return;

        // 首先禁用所有组
        SetActiveForAll(first, false);
        SetActiveForAll(second, false);
        SetActiveForAll(third, false);
        SetActiveForAll(fourth, false);

        // 然后根据groupIndex激活指定组
        switch (groupIndex)
        {
            case 1:
                SetActiveForAll(first, true);
                break;
            case 2:
                SetActiveForAll(second, true);
                break;
            case 3:
                SetActiveForAll(third, true);
                break;
            case 4:
                SetActiveForAll(fourth, true);
                break;
        }
    }

    void SetActiveForAll(GameObject[] objects, bool state)
    {
        foreach (GameObject obj in objects)
        {
            if (obj != null)
            {
                obj.SetActive(state);
            }
        }
    }
}
