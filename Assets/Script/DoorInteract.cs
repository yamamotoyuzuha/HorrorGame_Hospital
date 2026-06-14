using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DoorInteract : MonoBehaviour
{
    [Header("インタラクションの親オブジェクト")]
    public GameObject interactDoorObj;

    [Header("インタラクション範囲")]
    [SerializeField] int interactionLenght;

    [Header("インタラクションできるアイテムのID")]
    public int idInteract;

    [Header("条件付のドアかどうか")]
    [SerializeField] bool isRequire;

    private Animator doorAnimator;
    
    private bool isInteract; //範囲内か

    private List<DoorInteract> doorInteracts = new List<DoorInteract>();

    private GameObject check;


    void Start()
    {
        doorInteracts.AddRange(FindObjectsOfType<DoorInteract>()); //全てのドアを取得


        check = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        CheckPlayer();

        if (isInteract)
        {
            if (Input.GetKeyDown(KeyCode.E) && !isRequire)
            {
                OpenDoor();
                Debug.Log("ドアが開いた");
            }
            else if(Input.GetKeyDown(KeyCode.E) && isRequire)
            {
                RequireDoor();
                Debug.Log("ドアを開くのに何かが必要だ");
            }
        }
    }

    void CheckPlayer() //インタラクションの範囲
    {
        if (check != null) //プレイヤーが見つかったとき
        {
            float closestDistance = float.MaxValue; //最も近い距離を無限大で初期化

            DoorInteract closestObject = null; //最も近いオブジェクトを収納する変数

            foreach(var doorInteract in doorInteracts)
            {
                float distance = Vector3.Distance(doorInteract.transform.position, check.transform.position); //プレイヤーとの距離を計算

                if (distance < doorInteract.interactionLenght && distance < closestDistance) //個別のインタラクション範囲内かつ最も近いオブジェクト
                {
                    closestDistance = distance;
                    closestObject = doorInteract;
                }
            }

            if (closestObject != null) //最も近いオブジェクトが見つかった場合
            {
                closestObject.interactDoorObj.SetActive(true);
                closestObject.isInteract = true;
                //Debug.Log($"{closestObject.gameObject.name}のisInteractionがtrueになりました");

                doorAnimator = closestObject.GetComponent<Animator>(); //近いオブジェクトのAnimatorを取得して、それのみアニメーションするようにする
            }
            else
            {
                foreach (var doorInteract in doorInteracts)
                {
                    doorInteract.interactDoorObj.SetActive(false);
                    doorInteract.isInteract = false;
                }
                //Debug.Log("最も近いドアオブジェクトが見つからないよ");
            }
        }
    }

    public void OpenDoor() //必要なオブジェクトがいらない
    {
        doorAnimator.SetBool("IsOpen", true);
        SEManager.instance.SEPlay(0); //ドアの開く音
    }

    public void RequireDoor() //必要なオブジェクトがいるとき
    {
        if(idInteract == check.GetComponent<ItemManager>().currentItemID)
        {
            //アニメーションをさせる
            doorAnimator.SetBool("IsOpen", true);
            SEManager.instance.SEPlay(0); //ドアの開く音

            //1回ドアを開いたら、もう普通のドアにフラグを戻す
            isRequire = false;
        }

        Debug.Log(check.GetComponent<ItemManager>().currentItemID);
    }
}
