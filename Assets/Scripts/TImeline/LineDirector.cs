using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;


public class LineDirector : MonoBehaviour
{
    public static LineDirector Instance;
    public List<Lines> linesList = new List<Lines>();
    private Dictionary<string, PlayableDirector> Director = new Dictionary<string, PlayableDirector>(); // ´æ´¢Lines¶ÔÏóµÄ×Öµä
    private string LineName = null;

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

        foreach (Lines data in linesList)
        {
            if (!Director.ContainsKey(data.linesName))
            {
                Director.Add(data.linesName, data.director);
            }
        }
    }

    public void PlayDirectorByName(string name)
    {
        if (Director.ContainsKey(name))
        {
            Director[name].Play();
        }
        else
        {
            Debug.LogWarning("The specified name does not exist in the dictionary: " + name);
        }
    }
}
