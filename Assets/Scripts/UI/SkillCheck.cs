using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillCheck : MonoBehaviour
{
    public RectTransform pointer;
    public float speed = 120f;
    public RectTransform specialZone;

    private bool isChecking = false;


    //public List<GameObject> gameObjects = new List<GameObject>();
    // void OnEnable()
    // {
    //     Debug.Log("gameObjects Count: " + gameObjects.Count);
    //     if (gameObjects.Count > 0)
    //     {
    //         index = UnityEngine.Random.Range(0, gameObjects.Count);
    //         Debug.Log("Selected index: " + index);
    //         gameObjects[index].SetActive(true);
    //     }
    //     else
    //     {
    //         Debug.LogWarning("gameObjects�б�Ϊ�գ�");
    //     }
    // }
    
    
    // void OnDisable()
    // {
    //     gameObjects[index].SetActive(false);
    // }  
    void Start()
    {
        
        StartSkillCheck();
    }

    void Update()
    {
        if (isChecking)
        {
            
            float newAngle = pointer.localEulerAngles.z - speed * Time.deltaTime;
            
            if (newAngle < 0f) newAngle += 360f;

            
            pointer.localEulerAngles = new Vector3(0, 0, newAngle);
        }
    }

    public void StartSkillCheck()
    {
        isChecking = true;
        pointer.localEulerAngles = new Vector3(0, 0, 90);
    }

}
