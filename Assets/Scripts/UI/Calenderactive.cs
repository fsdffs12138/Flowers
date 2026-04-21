using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calenderactive : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DeactivateAfterDelay(5f));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator DeactivateAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false);
    }
}
