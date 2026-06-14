using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class EnterPassword : MonoBehaviour
{
    [Header("inputFieldの親オブジェクト")]
    public GameObject inputObj; //入力フィールド等のオブジェクト

    [Header("入力する場所")]
    public TMP_InputField inputFieldPassword; //プレイヤーの入力する場所

    [Header("成否テキスト")]
    public TextMeshProUGUI textActivePassword;

    [Header("インタラクションの親オブジェクト")]
    public GameObject interactionObj;

    [Header("インタラクション範囲")]
    [SerializeField] int interactionLenght;

    [Header("正解のパスワード")]
    [SerializeField] string answerPassword;

    [Header("最大入力数")]
    [SerializeField] int maxInput;

    [Header("入力できるアイテム")]
    public GameObject getItem;

    private ItemHolder nowGetItem; //近くのアイテムを格納する

    private bool isInteraction; //範囲内かのフラグ

    private List<EnterPassword> enterPasswords = new List<EnterPassword>(); //全てのパスワード付のものを取得用のリスト

    private GameObject check;

    void Start()
    {
        enterPasswords.AddRange(FindObjectsOfType<EnterPassword>()); //全てのパスワードを取得

        check = GameObject.FindGameObjectWithTag("Player");

        inputFieldPassword.characterLimit = maxInput; //最大入力数を設定

        textActivePassword.text = ""; //テキストを空にする

        inputObj.SetActive(false); //入力フィールド等のオブジェクトを非表示にする
        interactionObj.SetActive(false); //インタラクションのオブジェクトを非表示にする
    }

    void Update()
    {
        CheckPlayer();

        CheckTextCount();

        if(isInteraction)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ToggleField();
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                AnswerEnter();
            }
        }
    }

    void ToggleField() //表示、非表示を切り替える
    {
        inputObj.SetActive(true);
        textActivePassword.enabled = false;
    }

    void CheckPlayer() //インタラクションの範囲
    {
        if(check != null) //プレイヤーが見つかった場合
        {
            float closestDistance = float.MaxValue; //最も近い距離を無限大で初期化

            EnterPassword closestObject = null; //最も近いオブジェクトを収納する変数

            foreach (var enterPassword in enterPasswords) //他のEnterPassword
            {
                float distance = Vector3.Distance(enterPassword.transform.position, check.transform.position); //プレイヤーとの距離を計算
                //Debug.Log($"Distance to {enterPassword.name}: {distance}"); // デバッグログ

                if (distance < enterPassword.interactionLenght && distance < closestDistance) //個別のインタラクション範囲内かつ最も近いオブジェクトを確認
                {
                    closestDistance = distance; //最も近い距離を更新
                    closestObject = enterPassword; //最も近いオブジェクトを更新
                }
            }

            //最も近いオブジェクトが見つかった場合
            if (closestObject != null)
            {
                closestObject.interactionObj.SetActive(true);
                closestObject.isInteraction = true;
                //Debug.Log($"{closestObject.gameObject.name}のisInteractionがtrueになりました");

                nowGetItem = getItem.gameObject.GetComponent<ItemHolder>(); //近いオブジェクトのItemHolderを取得
            }
            else
            {
                foreach(var enterPassword in enterPasswords) //すべてのインタラクションに関するオブジェクトを非表示にする
                {
                    enterPassword.interactionObj.SetActive(false);
                    enterPassword.inputObj.SetActive(false);
                    enterPassword.inputFieldPassword.text = ""; //離れたりした場合は、テキストを空白にする
                    enterPassword.isInteraction = false;
                }
                //Debug.Log("最も近いオブジェクトが見つかりませんでした");
            }
        }
    }

    void CheckTextCount() //入力制限
    {
        if(inputFieldPassword.text.Length > maxInput) //入力しているテキストの長さが文字の入力制限を超えてないか
        {
            inputFieldPassword.text = inputFieldPassword.text.Substring(0, maxInput); //入力制限を超えたらカット

            inputFieldPassword.caretPosition = inputFieldPassword.text.Length; //キャレットを最後に移動させる
        }
    }

    void AnswerEnter() //エンターキーを押したとき
    {
        string input = inputFieldPassword.text; //入力フィールドのテキストを取得

        //成否判定をする
        if(input == answerPassword)
        {
            textActivePassword.text = "正しかったようだ";
            Debug.Log("正解");

            Answer();
        }
        else
        {
            textActivePassword.text = "正しくないようだ";
            Debug.Log("不正解");
        }

        textActivePassword.enabled = true;

        StartCoroutine(DisplayingCharacters());
    }

    IEnumerator DisplayingCharacters()
    {
        yield return new WaitForSeconds(2f);

        inputObj.SetActive(false);
        interactionObj.SetActive(false);
    }

    void Answer()
    {
        check.GetComponent<ItemManager>().AddItem(nowGetItem); //正解だったら、持ち物に追加する
        SEManager.instance.SEPlay(0); //開く音
    }
}
