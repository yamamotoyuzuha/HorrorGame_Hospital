
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.UI;

public class ItemManager : MonoBehaviour
{
    public DataManagement dataManagement;

    [Header("アイテム取得範囲")]
    public float ItemDistance = 3f;

    [Header("入手したアイテムの場所")]
    public Transform itemHandPostion;

    [Header("アイテムを3Dで表示する")]
    public RawImage rawImage;
    public Camera itemCamera;
    public RenderTexture itemTexture;

    [Header("アイテム関係")]
    public Image imageBack; //背景
    public TextMeshProUGUI itemNameText; //アイテムの名前
    public TextMeshProUGUI itemExplanationText; //アイテムの説明
    public TextMeshProUGUI itemHintText; //アイテムのヒント

    public TextMeshProUGUI itemHintButton; //ヒントを表示するボタン

    public TextMeshProUGUI handItemText; //入手するボタンテキスト
    public TextMeshProUGUI nohandItemText; //入手しないボタンテキスト

    public TextMeshProUGUI nowCombineText; //組み合わせているアイテムのテキスト

    [Header("アイテム関係のテキストの親オブジェクト")]
    public GameObject orGetNoGetText; //入手するかしないかの表示
    public GameObject ItemUI; //アイテム系の表示

    [Header("アイテム表示")]
    public bool isItemShow = false; //アイテム表示フラグ
    public bool isHand = false; //入手するかしないかフラグ

    [Header("操作ボタン")]
    public Image changeLeftImage; //矢印キー
    public Image changeRightImage; //矢印キー
    public Image choiceImage; //アイテム選択
    public Image combineImgae; //組み合わせる
    public Image handImage; //手に持つ
    public TextMeshProUGUI choiceText;
    public TextMeshProUGUI combineText;
    public TextMeshProUGUI handText;


    private GameObject _item; //近いアイテムをいれる
    private GameObject displayItem; //表示されてるアイテムをいれる

    private GameObject[] checkItem; //全アイテムを収納する配列

    private List<ItemHolder> items = new List<ItemHolder>(); //入手アイテムのリスト

    private List<int> selectID = new List<int>(); //選択されたアイテムのリスト

    private int currentIndex = 0; //現在の配列

    private bool isDis; //マウスドラッグ

    private bool isHandItemNow; //手に持てるアイテムのフラグ

    public int currentItemID; //現在、手に持ってるアイテムのID

    private Dictionary<GameObject, Material> textrueItems = new Dictionary<GameObject, Material>(); //元のテクスチャを保存しておく

    private float rightTime; //点滅処理用のタイマー

    private bool isColor;

    void Start()
    {
        if (rawImage != null && itemTexture != null)
        {
            rawImage.texture = itemTexture;
            rawImage.gameObject.SetActive(false);
        }

        imageBack.enabled = false;

        itemHintText.enabled = false;
        itemHintButton.enabled = false;

        nowCombineText.enabled = false;

        //入手済みかのフラグの初期化
        for (int i = 0; i < dataManagement.Item.Length; i++)
        {
            dataManagement.Item[i].IsPickUpItem = false;
        }

        orGetNoGetText.SetActive(false);
        ItemUI.SetActive(false);

        checkItem = GameObject.FindGameObjectsWithTag("Item"); //全てのアイテムを取得

        //テクスチャの保存
        foreach(GameObject textrue in checkItem)
        {
            var tex = textrue.GetComponent<Renderer>(); //マテリアルを取得
            if (!textrueItems.ContainsKey(textrue)) //まだ、 Dictionaryにない場合
            {
                textrueItems[textrue] = tex.material; //アイテムをキーとして、そのテクスチャを保存
            }
        }
    }

    void Update()
    {
        NearCheckItem(); //プレイヤーからの距離内にあるアイテムのチェック

        if(Input.GetKeyDown(KeyCode.F) && _item != null)
        {
            orGetNoGetText.SetActive(true);
        }

        if (isHand)
        {
            ItemHolder itemHolder = _item.GetComponent<ItemHolder>();
            if(itemHolder != null)
            {
                AddItem(itemHolder);
                SEManager.instance.SEPlay(3);
            }
            orGetNoGetText.SetActive(false);
            isHand = false;
        }

        if (Input.GetKeyDown(KeyCode.I) && !Progress.instance.menuOpneFlag && !Progress.instance.isAllItem) //アイテム表示
        {
            ItemShow();
            SEManager.instance.SEPlay(4);
        }


        if (isItemShow) //アイテムが表示されてるとき、アイテムメソッドを呼ぶ
        {
            ShowItemSwitching();
        }

        ItemMouse();
    }

    public void UpdateList() //全てのアイテムを取得するリスト
    {
        checkItem = GameObject.FindGameObjectsWithTag("Item"); //全てのアイテムを再度取得
        foreach(GameObject textrue in checkItem)
        {
            var tex = textrue.GetComponent<Renderer>();
            if (!textrueItems.ContainsKey(textrue)) //まだ、Dictionaryにない場合
            {
                textrueItems[textrue] = tex.material; //アイテムをキーとして、そのテクスチャを保存
            }
        }
    }

    private void OnTriggerEnter(Collider other) //残しておいても残さなくてもいい Exitも同様に
    {
        if (other.CompareTag("Item"))
        {
            _item = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            _item = null;
        }
    }

    public void AddItem(ItemHolder holder) //アイテムを入手する
    {
        items.Add(holder); //アイテムを入手アイテムのリストに追加
        holder.gameObject.SetActive(false); //アイテムを非表示にする

        //アイテムを入手済みにする
        var pick = dataManagement.Item.FirstOrDefault(i => i.ID == holder.itemID); //一致したアイテム情報を取得
        if (pick != null)
        {
            pick.IsPickUpItem = true; //フラグを入手済みにする
            Debug.Log("アイテム取得済みになったよ");

            if (pick.IsItemCamera) //入手時にカメラでアイテムを表示するかのフラグ
            {
                //入手時の3Dでアイテムを表示する
                StartCoroutine(ItemForSeconds(pick));
            }
        }

        //入手したアイテムをプレイヤーの手オブジェクトにつける
        Transform parentTransform = itemHandPostion.transform; //ポジションの取得
        holder.gameObject.transform.SetParent(parentTransform); //アイテムを手の子オブジェクトに設定

        //holder.gameObject.transform.position = parentTransform.position; //手の子オブジェクトに位置を合わせる
        holder.gameObject.transform.localPosition = Vector3.zero;
        holder.gameObject.transform.localRotation = Quaternion.identity;
    }

    void ShowItemSwitching() //アイテム欄が表示されてるときにできること
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ChangeItem(-1);
            SEManager.instance.SEPlay(7);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            ChangeItem(1);
            SEManager.instance.SEPlay(7);
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            ChoiceItem();
            SEManager.instance.SEPlay(8);
        }

        if (Input.GetKeyDown(KeyCode.N))
        {
            CombineItem();
            SEManager.instance.SEPlay(9);
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            HandToggleItem();
            SEManager.instance.SEPlay(10);
        }
    }

    public void ItemShow() //アイテム欄を表示
    {
        if (isItemShow)
        {
            Destroy(displayItem);
            rawImage.gameObject.SetActive(false);
            isItemShow = false;

            imageBack.enabled = false;

            itemHintText.enabled = false;
            itemHintButton.enabled = false;

            nowCombineText.enabled = false;

            ItemUI.SetActive(false);

            selectID.Clear(); //アイテム欄を閉じても選択したアイテムが残るためselectIDの中身を消す
            nowCombineText.text = "現在選択しているアイテム" + "";//空白を入れて文字を消す

            //ゲームを再開
            Time.timeScale = 1;
        }
        else
        {
            DisPlayItem();
            isItemShow = true;

            imageBack.enabled = true;

            //ゲームを停止
            Time.timeScale = 0;
        }
    }

    void DisPlayItem() //入手したアイテムの詳細を表示
    { 
        if(displayItem != null)
        {
            Destroy(displayItem.gameObject);
        }

        if(items.Count > 0)
        {
            var itemHolder = items[currentIndex];
            
            foreach(var item in dataManagement.Item)
            {
                if(itemHolder.itemID == item.ID)
                {
                    //アイテムのPrefabをインスタンス化
                    displayItem = Instantiate(item.Prefab);
                    displayItem.transform.SetParent(itemCamera.transform); //アイテムカメラの子にする
                    displayItem.transform.localPosition = new Vector3(0, 0, 2); //カメラの前に配置

                    displayItem.transform.localScale = new Vector3(3, 3, 3); //アイテムを大きくする
                    displayItem.transform.eulerAngles = new Vector3(60, 60, 50); //アイテムを回転させ見やすくする

                    //アイテムを描画
                    itemCamera.Render(); //カメラをレンダリング

                    //RawImageを表示
                    rawImage.gameObject.SetActive(true);

                    //アイテムの詳細を表示
                    itemHintButton.enabled = true;
                    itemNameText.GetComponent<TextMeshProUGUI>().text = item.Name;
                    itemExplanationText.GetComponent<TextMeshProUGUI>().text = item.Explanation;
                    itemHintText.GetComponent<TextMeshProUGUI>().text = item.Hint;
                    itemHintText.enabled = false;
                    
                    ItemUI.SetActive(true);
                }
            }
        }
    }

    void ChoiceItem() //組み合わせたいアイテムを選択する
    {
        if (items.Count == 0) return; //アイテム欄になにもなかった場合は処理をしない

        if(selectID.Count <= 1) //selectIDリストが２以上、選択されてないとき
        {
            if (!selectID.Contains(currentIndex)) //現在のインデックスが選択リストに入っていない場合
            {
                selectID.Add(currentIndex); //現在のインデックスを選択リストに追加
                Debug.Log("選択しました" + " " + items[currentIndex].itemID);

                var itemSelect = items[currentIndex].itemID; //現在の選択されてるインデックスのアイテムIDを取得
                var nowChoice = dataManagement.Item.FirstOrDefault(i => i.ID == itemSelect); //最初にIDが合った情報を取得

                nowCombineText.enabled = true;
                nowCombineText.text += "\n" + nowChoice.Name; //選択したアイテムの名前を入れる
            }
            else //現在のインデックスが選択リストに入っている場合
            {
                selectID.Remove(currentIndex); //現在のインデックスを選択から削除
                Debug.Log("選択を解除しました");

                var itemSelect = items[currentIndex].itemID;
                var nowChoice = dataManagement.Item.FirstOrDefault(i => i.ID == itemSelect);

                if (nowCombineText.text.Contains(nowChoice.Name)) //現在、選択されてるアイテムの名前があるかどうか
                {
                    nowCombineText.text = nowCombineText.text.Replace("\n" + nowChoice.Name, "") //改行とアイテムの名前を削除
                        .Replace(nowChoice.Name + "\n", ""); //アイテムの名前と改行を削除
                }
            }
        }
        else //selectIDリストが２以上、選択されてるとき
        {
            selectID.Remove(currentIndex);
            Debug.Log("選択を解除しました");

            var itemSelect = items[currentIndex].itemID;
            var nowChoice = dataManagement.Item.FirstOrDefault(i => i.ID == itemSelect);

            if (nowCombineText.text.Contains(nowChoice.Name))
            {
                nowCombineText.text = nowCombineText.text.Replace("\n" + nowChoice.Name, "")
                    .Replace(nowChoice.Name + "\n", "");
            }
        }
    }

    void ChangeItem(int index) //アイテムを切り替える
    {
        if(items.Count > 0) //入手アイテムのリストが１個以上あるとき
        {
            currentIndex += index;

            if(currentIndex < 0) //currentIndexが０未満になったときは、最後の入手アイテムのリストに戻る
            {
                currentIndex = items.Count - 1; //-1してインデックスの範囲外を防ぐ
            }
            else if(currentIndex >= items.Count) //currentIndexがリストの範囲外になったときは、最初の入手アイテムのリストに戻る
            {
                currentIndex = 0;
            }

            DisPlayItem();
        }
    }

    void ItemMouse() //アイテム欄を開いているときにアイテムを見渡せるようにする
    {
        //アイテムが存在する場合、マウスの入力をチェック
        if (displayItem != null)
        {
            if (Input.GetMouseButtonDown(0)) //左クリックを検出
            {
                isDis = true; //ドラッグ開始
            }
            else if (Input.GetMouseButtonUp(0)) //左クリックを離したとき
            {
                isDis = false; //ドラッグ終了
            }

            //ドラッグ中の場合、アイテムを回転させる
            if (isDis)
            {
                float rotationSpeed = 2f; //回転速度
                float mouseX = Input.GetAxis("Mouse X") * rotationSpeed; //マウスのX移動
                float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed; //マウスのY移動

                //Y軸とX軸に基づいてオブジェクトを回転
                displayItem.transform.Rotate(Vector3.up, -mouseX, Space.World);
                displayItem.transform.Rotate(Vector3.right, mouseY, Space.World);
            }
        }
    }

    void CombineItem() //アイテムを組み合わせる
    {
        if(selectID.Count != 2)
        {
            Debug.Log("組み合わせたいアイテムを選択しよう");
            return;
        }

        ItemHolder oneItem = items[selectID[0]]; //選択された２つのアイテムを格納
        ItemHolder twoItem = items[selectID[1]];

        DataManagement.ItemObj oneObj = dataManagement.Item.FirstOrDefault(i => i.ID == oneItem.itemID); //一致したアイテム情報を取得
        DataManagement.ItemObj twoObj = dataManagement.Item.FirstOrDefault(i => i.ID == twoItem.itemID);

        if(oneObj != null && twoObj != null)
        {
            if (oneObj.IsCombine && oneObj.CombinableItemIDs.Contains(twoItem.itemID)) //組み合わせ可能で、組み合わせ可能なリストに入っているか
            {
                int newID = oneObj.CreateID; //新しいアイテムのIDを取得

                CreateNew(newID); //新しいアイテムを作成する

                //組み合わせ成功のメッセージを表示
                Debug.Log("アイテムが組み合わさりました: " + newID);

                //アイテムが組み合わさった場合、組み合わせ前のアイテムを消す
                if (selectID[0] > selectID[1]) //インデックスの大きい順に消す、小さい順からだと削除後のインデックスがずれ異なるアイテムが消されるかもしれないから
                {
                    items.RemoveAt(selectID[0]);
                    items.RemoveAt(selectID[1]);
                    ChangeItem(-1); //消すアイテムが表示されないようにする
                }
                else
                {
                    items.RemoveAt(selectID[1]);
                    items.RemoveAt(selectID[0]);
                    ChangeItem(-1);
                }

                //組み合わさったら選択されてるアイテムの名前を消す
                nowCombineText.text = nowCombineText.text.Replace("\n" + oneObj.Name, "").Replace(oneObj.Name + "\n", "")
                    .Replace("\n" + twoObj.Name, "").Replace(twoObj.Name + "\n", "").Trim();

                nowCombineText.enabled = false; //再度Cが押されるまで非表示にする

                //ProgreesのisItemProgrees1の進行状況　懐中電灯を組み合わせられたらtrueにする
                if((oneObj.ID == 0 && twoObj.ID == 1) || (twoObj.ID == 0 && oneObj.ID == 1))
                {
                    Progress.instance.isItemProgress1 = true;
                    Debug.Log("懐中電灯を作ることができた");
                }
            }
            else
            {
                Debug.Log("このアイテムは組み合わせられません: " + oneItem.itemID + " と " + twoItem.itemID);

                //組み合わせられなかったら選択されてるアイテムの名前を消す
                nowCombineText.text = nowCombineText.text.Replace("\n" + oneObj.Name, "").Replace(oneObj.Name + "\n", "")
                    .Replace("\n" + twoObj.Name, "").Replace(twoObj.Name + "\n", "").Trim();

                nowCombineText.enabled = false;
            }
        }

        selectID.Clear(); //選択したアイテムをクリアする
    }

    void CreateNew(int newItemID) //組み合わせたアイテムを作成
    {
        //dataManagerから新しいアイテムIDの情報を取得
        DataManagement.ItemObj newitemObj = dataManagement.Item.FirstOrDefault(i => i.ID == newItemID);
        if (newitemObj != null && newitemObj.Prefab != null)
        {
            GameObject itemObj = Instantiate(newitemObj.Prefab); //Prefabをインスタンス化して、アイテムを生成
            ItemHolder item = itemObj.GetComponent<ItemHolder>(); //インスタンス化した、アイテムのItemHolderを取得
            item.itemID = newItemID; //新しいIDを設定
            AddItem(item);
        }
        else
        {
            Debug.Log("うまくいってないよ");
        }
    }

    void HandToggleItem() //アイテムを手に持つ
    {
        if (!isHandItemNow) //アイテムを手に持ってない状態
        {
            foreach (Transform child in itemHandPostion)
            {
                ItemHolder childCom = child.GetComponent<ItemHolder>(); //子オブジェクトのItemHolderを取得
                if (childCom != null && childCom.itemID == items[currentIndex].itemID) //現在選択されてるアイテムのIDと一致するものを探す
                {
                    child.gameObject.SetActive(true); //見つかったアイテムを手に持たせる

                    currentItemID = childCom.itemID; //現在、持っているアイテムのIDを設定

                    isHandItemNow = true;
                }
            }
        }
        else //アイテムを手に持っている状態
        {
            Transform currentTransform = null; //手に持ってるアイテムを入れる変数

            foreach (Transform child in itemHandPostion) //現在手に持っているアイテムを探す
            {
                ItemHolder childCom = child.GetComponent<ItemHolder>();
                if (childCom != null && child.gameObject.activeSelf) //アイテムが表示されている場合
                {
                    currentTransform = child; //そのアイテムを設定
                    break;
                }
            }

            //currentIndexのアイテムを手に持っている場合
            if (currentTransform != null && currentTransform.GetComponent<ItemHolder>().itemID == items[currentIndex].itemID)
            {
                currentTransform.gameObject.SetActive(false); //非表示にしてアイテムを持っていないようにする

                currentItemID = -1; //アイテムを持たない状態にするからIDを他のIDにない-1にする

                isHandItemNow = false;
            }
            else //異なるアイテムを持ちたい場合
            {
                if (currentTransform != null) //現在、持っているアイテムを非表示にする
                {
                    currentTransform.gameObject.SetActive(false);
                }

                foreach (Transform child in itemHandPostion) //異なるアイテムを持つ　アイテムを持っていない状態と同じ処理をする
                {
                    ItemHolder childCom = child.GetComponent<ItemHolder>();
                    if (childCom != null && childCom.itemID == items[currentIndex].itemID)
                    {
                        childCom.gameObject.SetActive(true);

                        currentItemID = childCom.itemID; //現在、持っているアイテムのIDを設定

                        isHandItemNow = true; //アイテムを持てない状態にする
                        break;
                    }
                }
            }
        }
    }

    void NearCheckItem() //アイテムのチェック
    {
        Vector3 pos = transform.position; //プレイヤーの位置を取得

        _item = null; //初期化

        foreach(GameObject nearCheckItems in checkItem)
        {
            float distance = Vector3.Distance(pos, nearCheckItems.transform.position); //２つの位置ベクトル間の距離を計算
            var checkPickUpItem = nearCheckItems.GetComponent<ItemHolder>(); //入手済みか確認のためアイテムIDを取得する

            if(distance < ItemDistance && checkPickUpItem != null && !dataManagement.Item[checkPickUpItem.itemID].IsPickUpItem)
            {
                _item = nearCheckItems; //最初に見つけたアイテムを設定

                ItemRight(_item); //アイテムを点滅処理

                break;
            }
            else
            {
                var itemRanderer = nearCheckItems.gameObject.GetComponent<Renderer>();
                itemRanderer.material = textrueItems[nearCheckItems]; //離れたアイテムのテクスチャを戻す

                itemRanderer.material.DisableKeyword("_EMISSION"); //発光を無効にする
                itemRanderer.material.SetColor("_EmissionColor", Color.black); //発光色を黒
            }
        }
    }

    IEnumerator ItemForSeconds(DataManagement.ItemObj itemPick) //入手時にアイテムを3Dで表示する
    {
        if(displayItem != null)
        {
            Destroy(displayItem.gameObject);
        }

        displayItem = Instantiate(itemPick.Prefab);
        displayItem.transform.SetParent(itemCamera.transform);
        displayItem.transform.localPosition = new Vector3(0, 0, 2); //カメラの前に配置

        //アイテムを描画
        itemCamera.Render(); //カメラをレンダリング

        //RawImageを表示
        rawImage.gameObject.SetActive(true);

        // 指定された秒数だけ待機
        yield return new WaitForSeconds(2f);

        //数秒後にアイテムを非表示にする
        Destroy(displayItem);  //アイテムを削除
        rawImage.gameObject.SetActive(false);  //RawImageを非表示にする

    }

    void ItemRight(GameObject rightItem) //近いアイテムを点滅させる
    {
        rightTime += Time.deltaTime; //タイマーを加算

        if(rightTime >= 0.5f)
        {
            var rItem = rightItem.GetComponent<Renderer>();
            
            if (isColor) //発光してるかしてないか
            {
                rItem.material.DisableKeyword("_EMISSION"); //発光を無効
                rItem.material.SetColor("_EmissionColor", Color.black); //発光色を黒
                isColor = false;
            }
            else //発光していない場合
            {
                rItem.material.EnableKeyword("_EMISSION"); //発光を有効
                rItem.material.SetColor("_EmissionColor", Color.white); //発光色を白
                isColor= true;
            }

            rightTime = 0f; //発光タイマーリセット
        }
    }
}

