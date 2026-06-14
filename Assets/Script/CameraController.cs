using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;

    [Header("マウス設定")]
    public float sensitivityMouse = 2.0f;

    [Header("最小回転")]
    public float minY = -60f;
    public float minX = -40;

    [Header("最大回転")]
    public float maxY = 60f;
    public float maxX = 40;

    [Header("三人称視点設定")]
    public Vector3 thirdPersonOffset = new Vector3(0, 5, -10); //三人称

    [Header("一人称視点設定")]
    public Vector3 firstPersonOffset = new Vector3(0, 1, 0); //一人称

    private CameraMode currentMode = CameraMode.ThirdPerson; //現在のカメラモード

    private Camera _camera;

    private float rotationX = 0f;
    private float rotationY = 0f;

    private enum CameraMode
    {
        ThirdPerson,
        FirstPerson
    }

    void Start()
    {
        _camera = GetComponent<Camera>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V)) //入力でカメラを切り替え
        {
            ToggleCameraMode();
        }

        UpdateCameraPosition(); //カメラの位置を更新

        MouseView(); //マウス視点
    }

    private void ToggleCameraMode()
    {
        if(currentMode == CameraMode.ThirdPerson)
        {
            currentMode = CameraMode.FirstPerson;
        }
        else
        {
            currentMode = CameraMode.ThirdPerson;
        }

        Debug.Log("カメラモード" + currentMode);
    }

    private void UpdateCameraPosition()
    {
        if(currentMode == CameraMode.ThirdPerson)
        {
            transform.position = player.position + thirdPersonOffset;
            transform.LookAt(player); //プレイヤーに注視する
        }
        else if(currentMode == CameraMode.FirstPerson)
        {
            transform.position = player.position + firstPersonOffset;
            transform.rotation = player.rotation; //プレイヤーの視点に合わせる
        }
    }

    private void MouseView()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        rotationY += mouseX; //mouseXが負の値だとrotationYが減少し、左を向く
        rotationX -= mouseY; //mouseYが負の値だとrotationXが増加し、上を向く

        rotationX = Mathf.Clamp(rotationX, minY, maxY); //範囲内で制限
        rotationY = Mathf.Clamp(rotationY, minX, maxX);

        _camera.transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);
    }
}
