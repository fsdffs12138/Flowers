using UnityEngine;
using System.Collections;
using System;
using System.Net.Http.Headers;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    public int levelTime = 1080; 
    public float taskInterval = 35f;
    private float Alltime;
    private float parttime;
    private bool levelActive = false;

    public static bool isDoing = false;

    public int GrandmaLovenum = 5;
    public bool npc1love = true;
    public bool npc2love = true;
    public bool npc3love = true;

    public int UndoneTaskNum = 0;
    public static LevelController Instance;

    public float Time1 = 0;

    public bool isnurse = false;
    public GameObject nurse;

    private float lastNurseTime = 0;
    private float nurseInterval = 25;

    private float lastDoctorTime = 0;
    private float doctorInterval = 45;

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
    }

    private void Start()
    {
        StartLevel();
    }

    private void Update()
    {
        LevelActiveCheck();
        


        Time1 += Time.deltaTime;
        LevelCheck();

        Nurse();
        Debug.Log(isnurse);
    }

    private void Nurse()
    {
        if (isnurse)
        {
            nurse.SetActive(true);
        }
        else
        {
            nurse.SetActive(false);
        }
    }

    private void LevelCheck()
    {
        if (UndoneTaskNum % 2 == 0 && UndoneTaskNum != 0)
        {
            if (Alltime < 360)
            {
                LineDirector.Instance.PlayDirectorByName("npc1_leave");
            }
            else if (Alltime < 720)
            {
                LineDirector.Instance.PlayDirectorByName("npc2_leave");
            }
            else if (Alltime < 1080)
            {
                LineDirector.Instance.PlayDirectorByName("npc3_leave");
            }
        }

        if (Alltime % 180 == 0)
        {
            taskInterval -= 5f;
        }

        if (Time1 - lastDoctorTime >= doctorInterval && Time1 != 0)
        {
            Debug.Log("Doctor");
            LineDirector.Instance.PlayDirectorByName("Doctor_ahead");
            lastDoctorTime = Time1; 
        }

        if (Time1 - lastNurseTime >= nurseInterval)
        {
            isnurse = true;
            lastNurseTime = Time1;
        }

    }


    private void LevelActiveCheck()
    {
        if (levelActive)
        {
            Alltime -= Time.deltaTime;
            parttime -= Time.deltaTime;


            if (parttime <= 0)
            {
                GenerateTask();
                parttime = taskInterval;
            }

            if (Alltime <= 0)
            {
                EndLevel();
            }
        }
    }

    private void StartLevel()
    {
        Alltime = levelTime;
        parttime = taskInterval;
        levelActive = true;

    }

    private void EndLevel()
    {
        levelActive = false;
        SceneManager.LoadScene("level2");
    }

    private void GenerateTask()
    {
        isDoing = true;
        TaskManager.Instance.GenerateNewTask();
    }
}
