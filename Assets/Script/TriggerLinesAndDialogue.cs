using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerLinesAndDialogue : MonoBehaviour
{
    public CharacterLinesAndDialogue characterLinesAndDialogue;

    [Header("流すダイアログのインデックスとストーリー進行フラグのID")]
    public int triggerID; //流すダイアログのインデックス

    [Header("ダイアログか")]
    public bool isDialogue; //ダイアログかストーリー進行用のトリガーかどうか

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) //プレイヤーと触れた場合
        {
            //0以上でtriggerIDが配列のインデックス内であるとき
            if(triggerID >= 0 && triggerID < characterLinesAndDialogue.characterAndSituations.Length && isDialogue)
            {
                var index = characterLinesAndDialogue.characterAndSituations[triggerID];
                if (!index.isTrigger)
                {
                    Time.timeScale = 0; //ダイアログが終わるまで動けないようにする
                    index.isTrigger = true;
                    StartCoroutine(Progress.instance.PlayingLinesAndDialogue(triggerID));
                    Time.timeScale = 1; //ダイアログが終了したら動けるようにする
                }

                if(triggerID == 2) //病院内
                {
                    SEManager.instance.BGMPlay(0);
                }
            }
            else if (!isDialogue) //ストーリー進行のフラグ
            {
                if(triggerID == 0)
                {
                    Progress.instance.isStory1 = true;
                }
                else if(triggerID == 1)
                {
                    Progress.instance.isStory2 = true;
                }
                else if(triggerID == 2)
                {
                    Progress.instance.isStory3 = true;
                }
                else if(triggerID == 3)
                {
                    Progress.instance.isStory4 = true;
                }
                else if(triggerID == 4 && Progress.instance.isItemProgress3)
                {
                    Progress.instance.isStory5 = true;
                }
                else if(triggerID == 5)
                {
                    Progress.instance.isStory6 = true;
                }
                else if(triggerID == 6 && Progress.instance.isItemProgress6)
                {
                    Progress.instance.isStory7 = true;
                }
            }
        }
    }
}
