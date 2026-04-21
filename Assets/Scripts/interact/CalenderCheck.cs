using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalenderCheck : MonoBehaviour
{
    public GameObject Calender;
    private bool isOpenning = true;
    private bool isCollide = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && isCollide)
        {
            Calender.SetActive(isOpenning);
            isOpenning = !isOpenning;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
            isCollide = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isCollide = false;
            isOpenning = false;
            Calender.SetActive(false);
        }
    }
}
