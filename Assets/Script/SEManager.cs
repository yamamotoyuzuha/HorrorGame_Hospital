using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SEManager : MonoBehaviour
{
    //SE、BGM管理スクリプトをインスタンス化
    public static SEManager instance;

    [SerializeField] public AudioClip[] seClips; //SE配列
    [SerializeField] public AudioClip[] bgmClips; //BGM配列

    private AudioSource audioSource;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void SEPlay(int index) //SE再生用
    {
        audioSource.PlayOneShot(seClips[index]);
    }

    public void BGMPlay(int index) //BGM再生用
    {
        audioSource.clip = bgmClips[index];
        audioSource.loop = true; //ループ再生
        audioSource.Play();
    }

    public void BGMStop() //BGM停止用
    {
        audioSource.Stop();
    }
}
