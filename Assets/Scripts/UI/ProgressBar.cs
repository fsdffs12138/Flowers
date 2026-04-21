using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ProgressBar : MonoBehaviour
{
    public Image fillImage;
    public float fillSpeed = 0.1f;

    public static ProgressBar instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }
    void OnEnable()
    {
        fillImage.fillAmount = 0f;
    }

    void OnDisable()
    {
        fillImage.fillAmount = 0f;
    }

    void Update()
    {
        Check();
    }

    void Check()
    {
        if (fillImage.fillAmount < 1f)
        {
            fillImage.fillAmount += fillSpeed * Time.deltaTime;
            if(fillImage.fillAmount >= 0.4)
            {

            }
            if (fillImage.fillAmount >= 1f)
            {

                TaskManager.Instance.CompleteTask();
                StartCoroutine(DeactivateAfterDelay(0.1f));
            }
        }
    }
    IEnumerator DeactivateAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false);
    }
}
