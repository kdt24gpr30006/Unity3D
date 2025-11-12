using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField]
    private float moveSpeed = 5f;  // 移動速度
    [SerializeField]
    private float rotSpeed = 200.0f;

    [SerializeField]
    private float jumpForce = 7f;      // ジャンプの力
    private float groundCheckDistance = 0.2f;  // 地面判定用の距離

    [SerializeField]
    private Transform cameraTransform;  // カメラのTransform（カメラの向きに基づく移動）

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Jump();
        Move();
    }

    private void Move()
    {
        // WASDキーでの移動入力を取得
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // カメラの向きを取得
        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0f;  // 垂直方向の移動を無視する（カメラが上向きや下向きになっていても問題ないようにする）
        cameraForward.Normalize();

        Vector3 cameraRight = cameraTransform.right;  // カメラの右方向

        // 入力に基づいてカメラの前後方向と左右方向の移動を計算
        Vector3 movement = (cameraForward * moveZ + cameraRight * moveX).normalized * moveSpeed;

        // 速度を設定
        rb.velocity = new Vector3(movement.x, rb.velocity.y, movement.z);

        // 回転処理
        if (movement.magnitude > 0)
        {
            Quaternion toRotation = Quaternion.LookRotation(movement, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotSpeed * Time.deltaTime);
        }
    }

    // 地面判定
    private bool IsGrounded()
    {
        // キャラクターの底部から少しだけ下にRayを発射して、地面と接触しているかをチェック
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    // ジャンプ処理
    private void Jump()
    {

        // 地面にいるときにスペースキーが押された場合
        if (IsGrounded() && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);  // 上方向にジャンプ力を加える
        }
    }
}