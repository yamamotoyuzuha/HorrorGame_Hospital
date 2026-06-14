using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class CharacterLinesAndDialogue : ScriptableObject
{
    //キャラクターセリフと状況説明テキスト

    [System.Serializable]
    public class CharacterAndSituation
    {
        public string[] dialogues; //セリフや状況説明文
        public bool isTrigger; //セリフや状況説明が流れたかのフラグ

        public bool IsTrigger { get => isTrigger; set => isTrigger = value;}
    }

    //CharacterAndSituationの配列をインスペクターで設定できるようにする
    public CharacterAndSituation[] characterAndSituations;
}
