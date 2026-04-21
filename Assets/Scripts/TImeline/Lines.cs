using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;


[System.Serializable]
public class Lines
{
    public string linesName;
    public PlayableDirector director;

    public Lines(string name, PlayableDirector loc)
    {
        linesName = name;
        director = loc;
    }
}
