using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public float dayLenght = 60f;

    //’Ç‰Á
    public Material daySkybox;
    public Material nightSkybox;

    // Update is called once per frame
    void Update()
    {
        //‘¾—z‚Ì‰ñ“]
        float rotationSpeed = 360f / dayLenght * Time.deltaTime;
        sun.transform.Rotate(Vector3.right, rotationSpeed);

        //ŽžŠÔ‚É‰ž‚¶‚Ä‹­‚³‚Æ–¾‚é‚³‚ð•Ï‚¦‚é
        float time = Mathf.PingPong(Time.time / dayLenght, 1f);
        RenderSettings.skybox = time > 0.5f ? nightSkybox : daySkybox;
    }
}
