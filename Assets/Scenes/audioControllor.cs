using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class audioControllor : MonoBehaviour
{
    public AudioClip musicClip; // 音乐剪辑
    private AudioSource audioSource; // 音频源

    
    void Start()
    {
        Screen.SetResolution(1920, 1080, true);
        // 创建音频源并设置音乐剪辑
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = musicClip;

        // 开始播放音乐
        PlayMusic();
    }

    void PlayMusic()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    // 在切换场景时不销毁音乐播放器
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}
