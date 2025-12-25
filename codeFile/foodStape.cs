using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class foodStape : MonoBehaviour
{
    public AudioSource audioSource; // 音效來源
    public bool play = false; // 是否播放音效

    void Update()
    {
        if (play)
        {
            if (!audioSource.isPlaying) // 檢查音效是否正在播放
            {
                audioSource.Play(); // 播放音效
            }
        }
    }

}
