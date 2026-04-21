using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NurseCheck : MonoBehaviour
{
    private bool iscollide;
    void Start()
    {
        
    }

    void Update()
    {
        if(iscollide && LevelController.Instance.isnurse)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                LineDirector.Instance.PlayDirectorByName("Nurse_check");
                LevelController.Instance.isnurse = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        iscollide = true;

    }
}
