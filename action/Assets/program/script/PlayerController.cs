using UnityEngine;
using UnityEngine.InputSystem; // 新Input System用

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField]
    private float moveSpeed = 5f; // 移動速度
    [SerializeField]
    private float rotSpeed = 200f; // 回転速度

    [SerializeField]
    private float jumpForce = 7f; // ジャンプ力
    private float groundCheckDistance = 0.2f; // 地面チェックのRay距離

    [SerializeField]
    private Transform cameraTransform; // カメラのTransform（方向合わせ用）

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Move();
        Jump();
    }

    private void Move()
    {
        // WASDキー入力の取得（押されている間だけ1 or -1）
        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current.wKey.isPressed) moveZ += 1f;
        if (Keyboard.current.sKey.isPressed) moveZ -= 1f;
        if (Keyboard.current.dKey.isPressed) moveX += 1f;
        if (Keyboard.current.aKey.isPressed) moveX -= 1f;

        // カメラの前方向（上下の傾きを無視）
        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        // カメラの右方向
        Vector3 cameraRight = cameraTransform.right;

        // カメラ基準での移動ベクトル
        Vector3 moveDir = (cameraForward * moveZ + cameraRight * moveX).normalized * moveSpeed;

        // XZ方向の速度を更新
        rb.linearVelocity = new Vector3(moveDir.x, rb.linearVelocity.y, moveDir.z);

        // 移動している時だけ向きを変える
        if (moveDir.magnitude > 0f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRot, rotSpeed * Time.deltaTime);
        }
    }

    // 地面との接地判定
    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    // ジャンプ処理
    private void Jump()
    {
        // 地上 + Spaceが押された瞬間
        if (IsGrounded() && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
