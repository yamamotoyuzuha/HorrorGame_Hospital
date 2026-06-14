using Cinemachine;
using Cinemachine.Utility;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("プレイヤーの動き関係")]
    public float speed = 3f;
    public float jumpPower = 5f;
    public float gravity = 20f;

    [Header("階段を上がる関係")]
    public Transform stepRayPosition;
    private float stepOfSet = 4f; //登るスピード
    public float slopeAngle = 100f; //登れる角度

    private Rigidbody rd;

    private ItemManager _itemManager;

    private Animator animator;

    private Quaternion playerRotation; //プレイヤーの元の回転を保持
    private bool isJump = false; //ジャンプできるか
    private bool isCrouch; //しゃがんでいるか
    private bool isCover; //壁に張り付いているか
    private bool isCoverSneaking; //壁にしゃがみながら張り付いているか

    private Vector3 move; //通常移動のベクトル
    private Vector3 stepMove; //階段移動のベクトル

    private Vector3 coverVec; //壁の法線を保存

    // Start is called before the first frame update
    void Start()
    {
        rd = GetComponent<Rigidbody>();

        _itemManager = GetComponent<ItemManager>();

        animator = GetComponent<Animator>();

        playerRotation = transform.rotation; //初期のプレイヤーの回転を保持
    }

    // Update is called once per frame
    void Update()
    {
        CheckCoverAction();
        MovePlayer();
        JumpPlayer();

        stepMove = Vector3.zero;
        //Debug.DrawLine(stepRayPosition.position, stepRayPosition.position + stepRayPosition.forward * 0.8f, Color.green);
        if(Physics.Linecast(stepRayPosition.position, stepRayPosition.position + stepRayPosition.forward * 0.8f, out var hit))
        {
            if (Vector3.Angle(transform.up, hit.normal) < slopeAngle && move.magnitude > 0f)
            {
                if (hit.collider.CompareTag("Stairs"))
                {
                    //rd.velocity = Vector3.zero;
                    stepMove = new Vector3(0f, (Quaternion.FromToRotation(Vector3.up, hit.normal) * rd.transform.forward * stepOfSet).y, 0f) + rd.transform.forward * stepOfSet;
                }
                else
                {
                    rd.velocity = new Vector3(move.x * speed, rd.velocity.y, move.z * speed);
                }
            }
        }
        else
        {
            rd.velocity = new Vector3(move.x * speed, rd.velocity.y, move.z * speed);
        }
    }

    private void FixedUpdate()
    {
        rd.MovePosition(transform.position + stepMove * Time.fixedDeltaTime);
    }

    void MovePlayer()
    {
        if (_itemManager.isItemShow || Progress.instance.menuOpneFlag || Progress.instance.isPlayingDialogue)
        {
            move = Vector3.zero;
            animator.SetFloat("MoveX", 0f);
            animator.SetFloat("MoveZ", 0f);
            return;
        }
        
        //入力を取得
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        //カバーアクションをしてる最中は前後移動を無効にする
        if(isCover || isCoverSneaking)
        {
            vertical = 0f;
        }

        //カメラの向いてる方向に移動する
        Vector3 forward = Camera.main.transform.forward; //カメラの前方方向
        Vector3 right = Camera.main.transform.right; //カメラの右方向

        //上下方向は０にし、プレイヤーが傾かないようにする
        forward.y = 0f;
        right.y = 0f;
       
        if(isCover || isCoverSneaking)
        {
            //法線方向に垂直な方向を取得するために、外積を使って求める　フレミングの左手法線と似たような感じ
            Vector3 coverMove = Vector3.Cross(coverVec, Vector3.up); //壁の法線に垂直な方向を取得
            move = coverMove.normalized * horizontal; //壁に沿って移動する
        }
        else
        {
            move = forward * vertical + right * horizontal;
        }

        if(move.magnitude > 0f && (!isCover && !isCoverSneaking)) //動いていて、しゃがみ動作をしていないとき !isCoverの条件を追加
        {
            transform.rotation = Quaternion.LookRotation(forward); //カメラの向いてる方向にプレイヤーの向きを合わせる
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isCrouch = true;

            animator.SetBool("IsCrouch", isCrouch);
        }
        else if(Input.GetKeyUp(KeyCode.LeftShift))
        {
            isCrouch = false;

            animator.SetBool("IsCrouch", isCrouch);
        }
        
        //歩き、しゃがみ
        if (!isCrouch)
        {
            animator.SetFloat("MoveX", horizontal); //左右
            animator.SetFloat("MoveZ", vertical); //前後
        }
        else if (isCrouch)
        {
            animator.SetFloat("CrouchX", horizontal); //左右
            animator.SetFloat("CrouchZ", vertical); //前後
        }

        //カバーアクション
        if (isCover)
        {
            animator.SetFloat("Cover", horizontal);
        }
        else if (isCoverSneaking)
        {
            animator.SetFloat("CoverSneaking", horizontal);
        }
    }

    void JumpPlayer() //ジャンプ
    {
        if(Input.GetKeyDown(KeyCode.Space) && !isJump)
        {
            isJump = true;
            animator.SetBool("IsJump", isJump);
            rd.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) //プレイヤーが地面にいるかどうか
        {
            isJump = false;
            animator.SetBool("IsJump", isJump);
        }

        if (collision.gameObject.CompareTag("Ghost")) //プレイヤーがGhostに当たったかどうか
        {
            Progress.instance.isGameOver = true; //ゲームオバーにする
            SEManager.instance.SEPlay(1);
        }
    }

    void CheckCoverAction() //カバーアクション（隠れることができるオブジェクトか判定
    {
        RaycastHit hit;

        Debug.DrawRay(transform.position, transform.forward * 2f, Color.red, 1f); //Vector3.forwardをtransform.forwardに変更

        //プレイヤーの前方にRayを飛ばす
        if (Physics.Raycast(transform.position, transform.forward, out hit, 2f))
        {
            if (hit.collider.CompareTag("CoverObj"))
            {
                //シネマシーンを使ってるため、カメラアングルがおかしくなるからそれを直す

                //片方をKeyDownじゃなくすると上手くいく 立ったまま状態でLeftShiftが押されたらしゃがみカバーアクションに遷移できるようにする
                if(Input.GetKeyDown(KeyCode.Q) && Input.GetKey(KeyCode.LeftShift) && !isCoverSneaking)
                {
                    Debug.Log("しゃがみカバーアクション");

                    isCoverSneaking = true;
                    animator.SetBool("IsCoverSneaking", isCoverSneaking);

                    coverVec = hit.normal; //壁の法線を取得

                    Vector3 coverPos = hit.point + hit.normal * 0.1f;
                    transform.position = coverPos;

                    Vector3 coverDirection = hit.normal;
                    transform.rotation = Quaternion.LookRotation(coverDirection);
                }
                else if(Input.GetKeyDown(KeyCode.Q) && !Input.GetKey(KeyCode.LeftShift) && !isCoverSneaking)
                {
                    Debug.Log("立ったままカバーアクション");

                    isCover = true;
                    animator.SetBool("IsCover", isCover);

                    coverVec = hit.normal; //壁の法線を取得

                    //カバーアクションを開始したら、壁に近づける
                    Vector3 coverPos = hit.point + hit.normal * 0.1f; //壁から離して配置する
                    transform.position = coverPos;

                    //プレイヤーの向きを変える
                    Vector3 coverDirection = hit.normal; //壁の法線を取得
                    transform.rotation = Quaternion.LookRotation(coverDirection); //プレイヤーの向きを壁の法線方向にする
                }
                else if(Input.GetKeyUp(KeyCode.Q))
                {
                    if (isCoverSneaking)
                    {
                        // しゃがみカバーアクションから外れる
                        isCoverSneaking = false;
                        animator.SetBool("IsCoverSneaking", isCoverSneaking);
                        transform.rotation = playerRotation; // 元の回転に戻す
                    }
                    else if (isCover)
                    {
                        // 立ちカバーアクションから外れる
                        isCover = false;
                        animator.SetBool("IsCover", isCover);
                        transform.rotation = playerRotation; // 元の回転に戻す
                    }
                }
            }
        }

        if (Input.GetKeyUp(KeyCode.Q))
        {
            if (isCoverSneaking)
            {
                // しゃがみカバーアクションから外れる
                isCoverSneaking = false;
                animator.SetBool("IsCoverSneaking", isCoverSneaking);
                transform.rotation = playerRotation; // 元の回転に戻す
            }
            else if (isCover)
            {
                // 立ちカバーアクションから外れる
                isCover = false;
                animator.SetBool("IsCover", isCover);
                transform.rotation = playerRotation; // 元の回転に戻す
            }
        }
    }
}
