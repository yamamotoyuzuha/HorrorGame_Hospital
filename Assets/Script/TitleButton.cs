using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TitleButton : MonoBehaviour
{
    //操作説明表示

    [Header("操作説明")]
    public GameObject sousaObj;

    [Header("タイトル,スタート,操作説明")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI startText;
    public TextMeshProUGUI sousaText;

    [Header("操作説明非表示")]
    public TextMeshProUGUI offSousaText;

    void Start()
    {
        sousaObj.SetActive(false);
        offSousaText.enabled = false;
    }

    public void OnSousaObjs() //表示
    {
        sousaObj.SetActive(true);
        offSousaText.enabled = true;
        titleText.enabled = false;
        startText.enabled = false;
        sousaText.enabled = false;

    }

    public void OffSousaObjs() //非表示
    {
        sousaObj.SetActive(false);
        offSousaText.enabled = false;
        titleText.enabled = true;
        startText.enabled = true;
        sousaText.enabled = true;
    }


}
