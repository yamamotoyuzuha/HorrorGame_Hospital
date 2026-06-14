using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class EventMovieManager : MonoBehaviour
{
    //流したいTimeLineの配列
    public  PlayableDirector[] playableDirectors;

    void Start()
    {
        playableDirectors = GetComponentsInChildren<PlayableDirector>();
    }

    public void PlayTimeLine(int index) //指定したインデックスのTimeLineを再生
    {
        playableDirectors[index].Play();
    }

    public void StopTimeLine(int index) //指定したインデックスのTimeLineを停止
    {
        playableDirectors[index].Stop();
    }
}
