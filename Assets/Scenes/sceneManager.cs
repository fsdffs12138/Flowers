using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class sceneManager : MonoBehaviour
{
    public AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (SceneManager.GetActiveScene().name == "level0")
            {
                SceneManager.LoadScene("level1");
            }

            // if (SceneManager.GetActiveScene().name == "level1")
            // {
            //     SceneManager.LoadScene("level2");
            // }
            
            if (SceneManager.GetActiveScene().name == "level2")
            {
                SceneManager.LoadScene("level0");
            }
        }

    }

    void sceneChange()
    {
        
    }
}
