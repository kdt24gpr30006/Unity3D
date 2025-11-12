using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class TPSCamera : MonoBehaviour
{
    [SerializeField]
    private Transform target; // キャラクターのTransform
    [SerializeField]
    private Vector3 offset = new Vector3(0f, 1.5f, -5f); // カメラのオフセット（キャラクターからの相対位置）
    [SerializeField]
    private float rotationSpeed = 5f; // カメラの回転速度
    [SerializeField]
    private float verticalRotationSpeed = 2f; // 垂直回転速度

    [SerializeField]
    private float zoomInMax = -3.0f;    // ズームインできる最大
    [SerializeField]
    private float zoomOutMax = -5.0f;   // ズームアウトできる最大


    private float currentRotationX = 0f; // 現在のカメラの垂直回転角度
    private float currentRotationY = 0f; // 現在のカメラの水平回転角度

    void Update()
    {
        // キャラクターの周りを回転させる
        float mouseX = Input.GetAxis("Mouse X"); // マウスの横移動
        float mouseY = Input.GetAxis("Mouse Y"); // マウスの縦移動

        // 水平回転 (Y軸方向)
        currentRotationY += mouseX * rotationSpeed;

        // 垂直回転 (X軸方向)
        currentRotationX -= mouseY * verticalRotationSpeed;

        // 垂直回転の制限（上下に回転しすぎないように制限）
        currentRotationX = Mathf.Clamp(currentRotationX, -30f, 60f);

        // ズームイン/ズームアウト
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        offset.z = Mathf.Clamp(offset.z + scroll, zoomOutMax, zoomInMax);  

        // カメラの回転を適用
        Quaternion rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0);
        transform.position = target.position + rotation * offset;

        // カメラがキャラクターを向くようにする
        transform.LookAt(target.position);
    }
}
