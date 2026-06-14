using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestInteract : MonoBehaviour
{
    [Header("インタラクションの親オブジェクト")]
    public GameObject interactObj;

    [Header("インタラクション範囲")]
    public int interactionLenght;
 
    [Header("インタラクションできるアイテムのID")]
    public int idInteract;

    [Header("条件付のチェストかどうか")]
    [SerializeField] bool isRequire;

    [Header("入手できるオブジェクト")]
    public GameObject getItemObj;

    private bool isInteract; //範囲内か

    private List<ChestInteract> chestInteracts = new List<ChestInteract>(); //全てのチェストを取得用のリスト

    private GameObject check;

    void Start()
    {
        chestInteracts.AddRange(FindObjectsOfType<ChestInteract>()); //全てのチェストを取得

        check = GameObject.FindGameObjectWithTag("Player");

        getItemObj.SetActive(false);
    }

    void Update()
    {
        CheckPlayer();

        if (isInteract)
        {
            if (Input.GetKeyDown(KeyCode.E) && !isRequire)
            {
                Debug.Log("チェストを開く");
                OpenChest();
            }
            else if (Input.GetKeyDown(KeyCode.E) && isRequire)
            {
                Debug.Log("チェストを開くのに必要なものがある");
                RequireChest();

                //スタートで取得出来なかったアイテムを取得するため
                check.GetComponent<ItemManager>().UpdateList(); //再度アイテムを取得するためのメソッド呼ぶ
            }
        }
    }

    void CheckPlayer()
    {
        if (check != null)
        {
            float closestDistance = float.MaxValue; //最も近い距離を無限大で初期化

            ChestInteract closestObject = null; //最も近いオブジェクトを収納する変数

            foreach(var chestInteract in chestInteracts)
            {
                float distance = Vector3.Distance(chestInteract.transform.position, check.transform.position); //プレイヤーとの距離を計算

                if(distance < chestInteract.interactionLenght && distance < closestDistance) //個別のインタラクション範囲内かつ最も近いオブジェクト
                {
                    closestDistance = distance;
                    closestObject = chestInteract;
                }
            }

            if (closestObject != null) //最も近いオブジェクトが見つかった場合
            {
                closestObject.interactObj.SetActive(true);
                closestObject.isInteract = true;

                //Debug.Log($"interactObj: {interactObj.activeSelf} （距離: {closestDistance}）");
            }
            else
            {
                foreach (var chestInteract in chestInteracts)
                {
                    chestInteract.interactObj.SetActive(false);
                    chestInteract.isInteract = false;
                }
            }
        }
    }

    public void OpenChest() //必要なオブジェクトがいらない
    {
        SEManager.instance.SEPlay(0); //開く音
    }

    public void RequireChest() //必要なオブジェクトがいるとき
    {
        //checkのゲームオブジェクト（プレイヤーのcurrentIndexを参照する）
        if(idInteract == check.GetComponent<ItemManager>().currentItemID)
        {
            //チェストの中にあるオブジェクトを表示させる
            getItemObj.SetActive(true);
            SEManager.instance.SEPlay(0); //開く音

            //1回チェストを開けたら、普通のチェストにフラグを戻す
            isRequire = false;
        }
    }
}
