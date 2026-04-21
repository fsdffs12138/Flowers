using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoint: MonoBehaviour
{
    public GameObject dark;
    public GameObject light1;

    private Coroutine blinkCoroutine = null;

    private void Awake()
    {
        dark.SetActive(true);
        light1.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && blinkCoroutine == null)
        {
            blinkCoroutine = StartCoroutine(BlinkLight());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;

            dark.SetActive(true);
            light1.SetActive(false);
        }
    }

    private IEnumerator BlinkLight()
    {
        bool isDarkActive = false;

        while (true)
        {
            dark.SetActive(isDarkActive);
            light1.SetActive(!isDarkActive);
            isDarkActive = !isDarkActive;

            yield return new WaitForSeconds(0.5f);
        }
    }
}
