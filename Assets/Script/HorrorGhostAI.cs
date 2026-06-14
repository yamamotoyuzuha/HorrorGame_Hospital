using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HorrorGhostAI : MonoBehaviour
{
    [Header("視界のポジション")]
    public Transform myPos;

    [Header("追跡するターゲット")]
    public GameObject target; //ターゲットのオブジェクト（プレイヤー）

    [Header("視認できる範囲")]
    public float angle = 45f; //視界の角度
    public float radius = 5f; //視界の距離
    public float maxDistance = 10f; //最大距離

    [Header("歩く速さ")]
    public float moveSpeed = 2f;

    [Header("巡回ポイント１階")]
    public List<GameObject> wanderPointOne = new List<GameObject>();
    private int currentPointOne = 0;

    [Header("巡回ポイント２階")]
    public List<GameObject> wanderPointTwo = new List<GameObject>();
    private int currentPointTwo = 0;

    private float directionInterval = 5f; //検出の間隔
    private float nextDirectionTime = 0f; //タイマー

    private bool isChase; //追跡開始

    private Animator animator;

    private NavMeshAgent agent;

    private AudioSource audioSource;

   

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!Progress.instance.isGameOver && !Progress.instance.isContinue) //ゲームオーバー、コンテニューしていないとき
        {
            IsTaretSearch();

            if (!isChase) //範囲外にプレイヤーがいるとき
            {
                if (!agent.pathPending && agent.remainingDistance < 0.5f) //目的地についてるか目的地までの距離が0.5f未満のとき
                {
                    nextDirectionTime += Time.deltaTime;
                    if (nextDirectionTime >= directionInterval) //目的地についてるか目的地までの距離が0.5f未満のとき
                    {
                        animator.SetBool("IsWalk", true);
                        Wandering();
                        nextDirectionTime = 0f; //タイマーリセット
                    }
                    else
                    {
                        animator.SetBool("IsWalk", false);
                    }
                }
            }

            if (isChase) //範囲内にプレイヤーがいるとき追跡開始
            {
                animator.SetBool("IsChase", true);
                Tracking();
            }
        }
        else if (Progress.instance.isContinue) //コンテニューが押された場合
        {
            audioSource.Play(); //サウンド開始

            if (!Progress.instance.isStory3) //１階のランダムな場所に配置
            {
                currentPointOne =  Random.Range(0, wanderPointOne.Count); //ランダムに取得
                transform.position = wanderPointOne[currentPointOne].transform.position;
            }
            else if (Progress.instance.isStory3) //２階のランダムな場所に配置
            {
                currentPointTwo = Random.Range(0, wanderPointTwo.Count); //ランダムに取得
                transform.position = wanderPointTwo[currentPointTwo].transform.position;
            }
        }
        else if (Progress.instance.isGameOver || Progress.instance.isClear) //ゲームオーバーかゲームクリアしたとき
        {
            animator.SetBool("IsChase", false);
            animator.SetBool("IsWalk", false);
            isChase = false; //追跡を停止する
            agent.ResetPath(); //移動先をリセットする

            audioSource.Stop(); //サウンド停止
        }
        
    }

    void IsTaretSearch() //プレイヤーが範囲内にいるか判定
    {
        Vector3 targetDir = target.transform.position - transform.position; //ターゲットまでの方向ベクトル
        float targetDistance = targetDir.magnitude; //プレイヤーまでの直線距離

        float cosHalf = Mathf.Cos(angle / 2 * Mathf.Deg2Rad); //視界の範囲の設定

        float inner = Vector3.Dot(myPos.forward, targetDir.normalized); //内積を使ってGhostの前方方向にプレイヤーの方向を計算

        if(inner > cosHalf && targetDistance < maxDistance) //プレイヤーの方向が視界の範囲内かつプレイヤーまでの距離が最大距離未満
        {
            RaycastHit hit;
            if(Physics.Raycast(transform.position, targetDir, out hit, maxDistance)) //障害物があるかどうか
            {
                if (hit.collider.CompareTag("Player"))
                {
                    isChase = true; //追跡を開始
                    Debug.Log("視界範囲内で、障害物はありません。　追跡を始めます");
                }
            }
            else
            {
                isChase= false; //追跡を停止
            }
        }
        else
        {
            isChase = false; //追跡を停止
        }
    }

    void Tracking() //プレイヤーが範囲内の時に追跡させる
    {
        agent.SetDestination(target.transform.position);
    }

    void Wandering() //プレイヤーが範囲外の時に徘徊させる
    {
        if (!Progress.instance.isWanderType)
        {
            if (!Progress.instance.isStory3) //２階に行っているか false->１階を巡回 true->２階を巡回
            {
                agent.speed = moveSpeed;

                currentPointOne = (currentPointOne + 1) % wanderPointOne.Count;
                agent.destination = wanderPointOne[currentPointOne].transform.position;
            }
            else if (Progress.instance.isStory3)
            {
                agent.speed = moveSpeed;

                currentPointTwo = (currentPointTwo + 1) % wanderPointTwo.Count;
                agent.destination = wanderPointTwo[currentPointTwo].transform.position;
            }
        }
        else if (Progress.instance.isWanderType)
        {
            Vector3 randomDirection = Random.insideUnitSphere * 5f; //半径５の範囲内でランダムな位置を生成
            randomDirection += transform.position; //現在の位置を基準に、ランダムな位置を決定

            //NavMesh上の位置を取得
            NavMeshHit hit;
            NavMesh.SamplePosition(randomDirection, out hit, 3f, NavMesh.AllAreas); //最も近い位置を返す

            //移動
            agent.SetDestination(hit.position);
        }
    }
}
