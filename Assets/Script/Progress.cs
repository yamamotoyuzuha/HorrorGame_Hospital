using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;


public class Progress : MonoBehaviour
{
    public static Progress instance; //イベントやメニュー画面のフラグを全体で管理するため

    public DataManagement dataManagement; //アイテムデータ

    public EventMovieManager eventMovieManager; //イベントムービーを流す

    public CharacterLinesAndDialogue characterLinesAndDialogue; //セリフや状況説明

    private ItemManager itemManager;

    private GameObject player; //プレイヤーオブジェクト

    [Header("メニュー画面")]
    public GameObject menuObj; //Tabが押されたときにメニュー一覧を一気に表示するObj
    public bool isAllItem = false; //入手アイテムを表示
    public bool isManual = false; //操作説明を表示
    public TextMeshProUGUI returnTextItem; //メニュー画面からアイテム欄を開いたときに戻るテキスト
    public TextMeshProUGUI returnTextManual; //メニュー画面からアイテム欄を開いたときに戻るテキスト

    [Header("アイテムの入手状況を確認")]
    public TextMeshProUGUI itemText1;
    public TextMeshProUGUI itemText2;
    public TextMeshProUGUI itemText3;
    public bool isItemProgress1; //入手状況の確認フラグ
    public bool isItemProgress2;
    public bool isItemProgress3;
    public bool isItemProgress4;
    public bool isItemProgress5;
    public bool isItemProgress6;

    //アイテムの入手ムービーが完了したかどうか
    private bool isItemProgressComp;

    [Header("操作説明")]
    public GameObject sousaObjs;

    [Header("メニュー画面を開いているときのフラグ")]
    public bool menuOpneFlag = false;

    [Header("セリフや状況説明を流すテキスト")]
    public TextMeshProUGUI dialogueText;

    [Header("ストーリーの進行状況フラグ")]
    public bool isStory1;
    public bool isStory2;
    public bool isStory3;
    public bool isStory4;
    public bool isStory5;
    public bool isStory6;
    public bool isStory7;

    [Header("敵の巡回の方法")]
    public bool isWanderType;

    [Header("ダイアログ開始")]
    public bool isPlayingDialogue;

    [Header("ゲームオーバーフラグとゲームオーバー表示")]
    public bool isGameOver;
    public GameObject gameOverObjs;
    public bool isGameOverDialogue; //ゲームオーバー時のダイアログが完了してるか
    public TextMeshProUGUI gameOverText; //ゲームオーバー時のダイアログテキスト

    [Header("コンテニューフラグ")]
    public bool isContinue;

    [Header("クリアフラグとクリア表示")]
    public bool isClear;
    public GameObject gameClearObjs;
    public bool isClearDialogue; //ゲームオーバー時のダイアログが完了しているか
    public TextMeshProUGUI gaemClearText; //クリア時のダイアログテキスト

    [Header("TimeLineに使ってるオブジェクト")]
    public List<GameObject> timeLineObjs = new List<GameObject>();

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        itemManager = FindObjectOfType<ItemManager>();

        player = GameObject.FindWithTag("Player");

        menuObj.SetActive(false);
        sousaObjs.SetActive(false);

        returnTextItem.enabled = false;
        returnTextManual.enabled = false;

        dialogueText.enabled = false;

        gameOverObjs.SetActive(false);

        foreach(var logFlag in characterLinesAndDialogue.characterAndSituations) //最初の状態はフラグをfalseにする
        {
            logFlag.isTrigger = false;
        }

        Time.timeScale = 1;
    }

    void Update()
    {
        //Tabを押したときにゲームの進行状況を確認できるようにする
        if (Input.GetKeyDown(KeyCode.Tab) && !menuOpneFlag && !itemManager.isItemShow && !isManual)
        {
            Time.timeScale = 0; //ゲームを停止
            menuOpneFlag = true;
            MenuTransition();

            SEManager.instance.SEPlay(5);
        }
        else if(Input.GetKeyDown(KeyCode.Tab) && menuOpneFlag && !itemManager.isItemShow && !isManual)
        {
            Time.timeScale = 1; //ゲームを再開
            menuOpneFlag = false;
            MenuTransition();
        }

        if (menuOpneFlag)
        {
            Time.timeScale = 0; //ゲームを停止

            //アイテム欄
            if (isAllItem)
            {
                menuObj.SetActive(false);
                returnTextItem.enabled = true;
            }
            else if(!isAllItem && !menuObj.activeSelf && !isManual)
            {
                menuObj.SetActive(true);
                returnTextItem.enabled = false;
            }

            //操作説明
            if (isManual)
            {
                menuObj.SetActive(false);
                returnTextManual.enabled = true;
            }
            else if(!isManual && !menuObj.activeSelf && !isAllItem)
            {
                menuObj.SetActive(true);
                returnTextManual.enabled = false;
            }
        }

        IsItemProgress(); //アイテムの入手条件フラグ
        IsStoryProgress(); //ストーリー進行のフラグ

        GameOverAndContinue(); //ゲームオーバー処理とコンテニュー処理
    }

    void MenuTransition() //メニュー画面を開いているときの選択
    {
        if (menuOpneFlag)
        {
            menuObj.SetActive(true);
        }
        else
        {
            menuObj.SetActive(false);
        }
    }

    public IEnumerator PlayingLinesAndDialogue(int index) //セリフや状況説明を流す
    {
        if (isGameOver && !isPlayingDialogue) //ゲームオーバー時はテキストを自動で流す
        {
            isPlayingDialogue = true;

            var trigger = characterLinesAndDialogue.characterAndSituations[index];
            var playing = characterLinesAndDialogue.characterAndSituations[index].dialogues;

            if (!trigger.isTrigger)
            {
                foreach (var play in playing) //ダイアログを一つずつ表示
                {
                    gameOverText.text = ""; //テキストを空にする

                    //ダイアログを一文字づつ表示
                    foreach (char log in play) //char型にして文字列の各文字を一つずつ取り出す
                    {
                        gameOverText.text += log;
                        yield return new WaitForSeconds(0.2f); //一文字ごとに0.2秒待つ
                    }
                }
                trigger.isTrigger = true;
                isPlayingDialogue = false; //ダイアログ終了
            }
        }
        else if (isClear && !isPlayingDialogue) //クリア時はテキストを自動で流す デバッグする
        {
            isPlayingDialogue = true;

            var trigger = characterLinesAndDialogue.characterAndSituations[index];
            var playing = characterLinesAndDialogue.characterAndSituations[index].dialogues;

            if (!trigger.isTrigger)
            {
                foreach (var play in playing) //ダイアログを一つずつ表示
                {
                    gaemClearText.text = ""; //テキストを空にする

                    //ダイアログを一文字づつ表示
                    foreach (char log in play) //char型にして文字列の各文字を一つずつ取り出す
                    {
                        gaemClearText.text += log;
                        yield return new WaitForSeconds(0.2f); //一文字ごとに0.2秒待つ
                    }
                }
                trigger.isTrigger = true;
                isPlayingDialogue = false; //ダイアログ終了
            }
        }
        else
        {
            isPlayingDialogue = true; //ダイアログ開始

            dialogueText.enabled = true;
            dialogueText.text = ""; //テキストを空にする

            var playing = characterLinesAndDialogue.characterAndSituations[index].dialogues;

            foreach (var play in playing) //ダイアログを一つずつ表示
            {
                dialogueText.text = ""; //テキストを空にする

                //ダイアログを一文字づつ表示
                foreach (char log in play) //char型にして文字列の各文字を一つずつ取り出す
                {
                    dialogueText.text += log;
                    yield return new WaitForSeconds(0.1f); //一文字ごとに0.1秒待つ
                }

                while (!Input.GetMouseButton(0)) //ダイアログが終わったらクリック入力で次に進むようにする
                {
                    yield return null; //クリックを押したらtrueになり、ループを抜ける
                }
            }
            isPlayingDialogue = false; //ダイアログ終了

            Debug.Log("ダイアログが終了しました");
            dialogueText.text = "";
            dialogueText.enabled = false;

            if (index == 1) //道を歩く
            {
                player.transform.position = new Vector3(-17, 0, -60);
                player.SetActive(false);
                eventMovieManager.PlayTimeLine(1);
                eventMovieManager.playableDirectors[1].stopped += OnTimeLineStop;
            }

            if (index == 2) //病院の中に移動させる
            {
                player.transform.position = new Vector3(0, 0, -60);
                player.SetActive(false);
                eventMovieManager.PlayTimeLine(0);
                eventMovieManager.playableDirectors[0].stopped += OnTimeLineStop;
            }
        }
    }

    void OnTimeLineStop(PlayableDirector playable) //タイムラインが終了したタイミングでプレイヤーを表示する
    {
        player.SetActive(true);

        //タイムラインの再生が終わったらTimeLineで使用しているモデル等を非表示にする
        foreach(GameObject objs in timeLineObjs)
        {
            objs.SetActive(false);
        }
    }

    void IsStoryProgress() //ストーリー進行フラグを管理
    {
        if (!isStory1)
        {
            itemText1.text = "病院の受付に行ってみる";

            itemText2.text = "";
            itemText3.text = "";
        }

        if (!isStory2)
        {
            if (isStory1 && (dataManagement.Item[0].IsPickUpItem && dataManagement.Item[1].IsPickUpItem)) //乾電池と懐中電灯
            {
                itemText1.text = "診察室に行こう";
                itemText2.text = "";
                itemText3.text = "";
            }
        }
        else if (isStory2) //診察室のTrigger
        {
            if (!isItemProgress1)
            {
                itemText1.text = "Iを押して、乾電池と懐中電灯を組み合わせる";
                itemText2.text = "";
                itemText3.text = "";
            }
        }

        if (!isStory3)
        {
            if(isStory2 && (dataManagement.Item[2].IsPickUpItem && dataManagement.Item[3].IsPickUpItem)) //管理室の鍵と医者のメモ
            {
                itemText1.text = "２階を探索して管理室を見つけよう";
                itemText2.text = "";
                itemText3.text = "";
            }
        }
        else if (isStory3 && !isItemProgress2 && (dataManagement.Item[2].IsPickUpItem && dataManagement.Item[3].IsPickUpItem)) //階段のTriggerと危険薬品管理室の鍵を入手してるか
        {
            itemText1.text = "管理室の扉を開けて、金庫を開けよう";
            itemText2.text = "";
            itemText3.text = "";

            if (dataManagement.Item[4].IsPickUpItem) //危険薬品管理室の鍵
            {
                isItemProgress2 = true;
                itemText1.text = "";
                itemText2.text = "";
                itemText3.text = "";
            }
        }

        if (!isStory4)
        {
            if(isStory3 && dataManagement.Item[4].IsPickUpItem) //危険薬品管理室の鍵
            {
                itemText1.text = "2階を探索して危険薬品管理室を見つける";
                itemText2.text = "";
                itemText3.text = "";
            }
        }
        else if (isStory4 && !isItemProgress3) //危険薬品管理室の中のTriggerと薬品棚の鍵を入手してるか
        {
            itemText1.text = "危険薬品管理室の薬品棚を開ける鍵を見つける";
            itemText2.text = "";
            itemText2.text = "";

            if (dataManagement.Item[5].IsPickUpItem) //危険薬品管理室の薬品棚の鍵を入手してるか
            {
                isItemProgress3 = true;
                itemText1.text = "";
                itemText2.text = "";
                itemText3.text = "";
            }
        }

        if (!isStory5)
        {
            if(isStory4 && dataManagement.Item[5].IsPickUpItem) //危険薬品管理室の薬品棚の鍵
            {
                itemText1.text = "危険薬品管理室の薬品棚を開ける";
                itemText2.text = "";
                itemText3.text = "";
            }
        }
        else if(isStory5 && !isItemProgress4) //危険薬品管理室の薬品棚の前のTriggerと医者の社員証を入手してるか
        {
            itemText1.text = "薬品棚の鍵を使って薬品棚を開ける";
            itemText2.text = "";
            itemText3.text = "";

            if (dataManagement.Item[7].IsPickUpItem) //医者の社員証を入手してるか
            {
                isItemProgress4 = true;
                itemText1.text = "";
                itemText2.text = "";
                itemText3.text = "";
            }
        }

        if (!isStory6)
        {
            if(isStory5 && dataManagement.Item[7].IsPickUpItem) //医者の社員証
            {
                itemText1.text = "医者の社員証を使える場所を探す";
                itemText2.text = "";
                itemText3.text = "";
            }
        }
        else if(isStory6 && !isItemProgress5) //保管室の中のTriggerと特殊病棟の鍵を入手してるか
        {
            itemText1.text = "医者の社員証を使って保管室を開ける";
            itemText2.text = "";
            itemText3.text = "";

            if (dataManagement.Item[8].IsPickUpItem) //特殊病棟の鍵を入手してるか
            {
                isItemProgress5 = true;
                itemText1.text = "";
                itemText2.text = "";
                itemText3.text = "";
            }
        }
        else if(isStory6 && isItemProgress5 && !isItemProgress6)
        {
            itemText1.text = "特殊病棟を探索する";

            if (dataManagement.Item[9].IsPickUpItem)
            {
                isItemProgress6 = true;
                itemText1.text = "病院から逃げる";
                itemText2.text = "";
                itemText3.text = "";
            }
        }
        else if(isStory7 && isItemProgress6)
        {
            itemText1.text = "";
            itemText2.text = "";
            itemText3.text = "";

            Debug.Log("ゲームクリア");

            isClear = true;
        }
    }

    void UpdateItemProgress(int index, TextMeshProUGUI itemText, string itemName)
    {
        if (!dataManagement.Item[index].IsPickUpItem)
        {
            itemText.text = itemName + "を見つける";
        }
        else
        {
            itemText.text = itemName + "を見つけた";
        }
    }

    void IsItemProgress() //入手するアイテムを管理
    {
        if(!isItemProgress1 && isStory1)
        {
            UpdateItemProgress(0, itemText1, "乾電池");
            UpdateItemProgress(1, itemText2, "懐中電灯");
        }
        else if(!isItemProgress2 && isStory2)
        {
            if(isItemProgress1 && !isItemProgressComp)
            {
                if (itemManager.isItemShow) //アイテム欄を開いてる状態の時はアイテム欄を閉じるようにする
                {
                    itemManager.ItemShow();
                }

                player.SetActive(false);
                eventMovieManager.PlayTimeLine(2);
                eventMovieManager.playableDirectors[2].stopped += OnTimeLineStop;
                isItemProgressComp = true;

                itemText1.text = "";
            }

            UpdateItemProgress(2, itemText1, "管理室の鍵");
            UpdateItemProgress(3, itemText2, "医者のメモ");
        }
        else if(!isItemProgress3 && isStory3)
        {
            UpdateItemProgress(5, itemText2, "薬品棚の鍵");
        }
        else if(!isItemProgress4 && isStory4)
        {
            UpdateItemProgress(7, itemText2, "医者のカードキー");
        }
        else if(!isItemProgress5 && isStory5)
        {
            UpdateItemProgress(8, itemText2, "特殊病棟の鍵");
        }
        else if(!isItemProgress6 && isStory6)
        {
            UpdateItemProgress(9, itemText2, "病院の鍵");
        }
    }

    void GameOverAndContinue() //ゲームオーバーとコンテニュー
    {
        if (isGameOver && !isGameOverDialogue) //Ghostに触れた
        {
            SEManager.instance.BGMStop(); //流れてるBGMを止める
            SEManager.instance.SEPlay(2);

            gameOverObjs.SetActive(true);
            StartCoroutine(PlayingLinesAndDialogue(25));
            isGameOverDialogue = true;
        }
        
        if (isContinue) //コンテニュー
        {
            gameOverObjs.SetActive(false);

            //フラグの初期化
            isGameOver = false;
            isGameOverDialogue= false;
            isContinue = false;
            isPlayingDialogue = false;

            //ダイアログのTriggerをfalseにする
            var trigger = characterLinesAndDialogue.characterAndSituations[25];
            trigger.isTrigger = false;

            StopAllCoroutines(); //全てのコルーチンを止める
            gameOverText.text = ""; //空白にする

            SEManager.instance.BGMStop();
            SEManager.instance.BGMPlay(0);
        }

        if (isClear && !isClearDialogue) //クリア
        {
            SEManager.instance.BGMStop();
            SEManager.instance.BGMPlay(1);

            gameClearObjs.SetActive(true);
            StartCoroutine(PlayingLinesAndDialogue(26));
            isClearDialogue = true;
        }
    }
}
